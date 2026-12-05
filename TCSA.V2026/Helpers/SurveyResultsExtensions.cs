using TCSA.V2026.Data.DTOs;
using TCSA.V2026.Data.Models;
using TCSA.V2026.Helpers.Constants;
using TCSA.V2026.Helpers.SurveyQuestions;

namespace TCSA.V2026.Helpers;

public record SurveyAnswerCounts(
    Dictionary<int, int> AnswersPerQuestion,
    Dictionary<int, Dictionary<int, int>> Ratings,
    Dictionary<int, Dictionary<bool, int>> YesNos,
    Dictionary<int, int> PickedOptions);

public static class SurveyResultsExtensions
{
    public static IQueryable<FreeTextResultDto> ToResultDto(this IQueryable<FreeTextAnswer> answers) =>
        answers.Select(a => new FreeTextResultDto
        {
            ResponseId = a.SurveyResponseId,
            UserId = a.Response.AppUserId,
            UserName = a.Response.AppUser.UserName ?? string.Empty,
            UserDisplayName = a.Response.AppUser.DisplayName,
            Text = a.Text,
            SubmittedAt = a.Response.SubmittedAt
        });

    public static IQueryable<SurveyRespondentDto> ToRespondentDto(this IQueryable<SurveyResponse> responses) =>
        responses.Select(r => new SurveyRespondentDto
        {
            ResponseId = r.Id,
            UserId = r.AppUserId,
            UserName = r.AppUser.UserName ?? string.Empty,
            UserDisplayName = r.AppUser.DisplayName,
            Email = r.AppUser.Email ?? string.Empty,
            SubmittedAt = r.SubmittedAt
        });

    public static SurveyRespondentDto ToRespondentDto(this SurveyResponse response) => new()
    {
        ResponseId = response.Id,
        UserId = response.AppUserId,
        UserName = response.AppUser.UserName ?? string.Empty,
        UserDisplayName = response.AppUser.DisplayName,
        Email = response.AppUser.Email ?? string.Empty,
        SubmittedAt = response.SubmittedAt
    };

    public static SurveyResultsDto ToResultsDto(this Survey survey, int responseCount, SurveyAnswerCounts counts) => new()
    {
        Id = survey.Id,
        Title = survey.Title,
        Description = survey.Description,
        Status = survey.Status,
        ResponseCount = responseCount,
        Questions = [.. survey.Questions.OrderBy(q => q.Order).Select(q => q.ToResultDto(counts))]
    };

    public static QuestionResultDto ToResultDto(this SurveyQuestion question, SurveyAnswerCounts counts)
    {
        var answerCount = counts.AnswersPerQuestion.GetValueOrDefault(question.Id);
        var result = new QuestionResultDto
        {
            QuestionId = question.Id,
            Text = question.Text,
            Type = question.Type,
            IsRequired = question.IsRequired,
            AnswerCount = answerCount
        };

        switch (question)
        {
            case RatingQuestion:
                var byRating = counts.Ratings.GetValueOrDefault(question.Id) ?? [];
                result.Buckets = [.. Enumerable.Range(SurveyLimits.MinRating, SurveyLimits.MaxRating - SurveyLimits.MinRating + 1)
                    .Select(rating => ToBucket(rating.ToString(), byRating.GetValueOrDefault(rating), answerCount))];
                result.Average = answerCount == 0 ? null : (double)byRating.Sum(r => r.Key * r.Value) / answerCount;
                break;

            case YesNoQuestion:
                var byAnswer = counts.YesNos.GetValueOrDefault(question.Id) ?? [];
                result.Buckets =
                [
                    ToBucket("Yes", byAnswer.GetValueOrDefault(true), answerCount),
                    ToBucket("No", byAnswer.GetValueOrDefault(false), answerCount)
                ];
                break;

            case ChoiceQuestion choice:
                result.Buckets = [.. choice.Options.OrderBy(o => o.Order)
                    .Select(o => ToBucket(o.Text, counts.PickedOptions.GetValueOrDefault(o.Id), answerCount))];
                break;
        }

        return result;
    }

    public static RespondentAnswersDto ToRespondentAnswersDto(this SurveyResponse response, Survey survey)
    {
        var byQuestion = response.Answers.ToDictionary(a => a.SurveyQuestionId);

        return new RespondentAnswersDto
        {
            Respondent = response.ToRespondentDto(),
            Answers = [.. survey.ToDto().Questions.Select(question => new RespondentAnswerDto
            {
                QuestionId = question.Id,
                QuestionText = question.Text,
                Type = question.Type,
                IsRequired = question.IsRequired,
                Answer = byQuestion.TryGetValue(question.Id, out var answer)
                    ? SurveyQuestionRegistry.Get(question.Type).DescribeAnswer(question, answer.ToDto())
                    : null
            })]
        };
    }

    private static ResultBucketDto ToBucket(string label, int count, int answerCount) => new()
    {
        Label = label,
        Count = count,
        Percentage = answerCount == 0 ? 0 : count * 100.0 / answerCount
    };
}
