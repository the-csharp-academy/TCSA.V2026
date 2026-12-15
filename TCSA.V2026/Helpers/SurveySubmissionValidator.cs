using TCSA.V2026.Data.DTOs;
using TCSA.V2026.Data.Models;
using TCSA.V2026.Data.Models.Responses;
using TCSA.V2026.Helpers.SurveyQuestions;

namespace TCSA.V2026.Helpers;

public static class SurveySubmissionValidator
{
    public static Error? Validate(Survey survey, SurveySubmissionDto submission)
    {
        var given = submission.Answers ?? [];
        var questionIds = survey.Questions.Select(q => q.Id).ToHashSet();

        if (given.Any(a => !questionIds.Contains(a.QuestionId)))
        {
            return SurveyErrors.UnknownQuestion;
        }

        if (given.GroupBy(a => a.QuestionId).Any(g => g.Count() > 1))
        {
            return SurveyErrors.DuplicateAnswer;
        }

        var byQuestion = given.ToDictionary(a => a.QuestionId);

        foreach (var question in survey.Questions.OrderBy(q => q.Order))
        {
            var answer = byQuestion.GetValueOrDefault(question.Id);

            if (!SurveyQuestionRegistry.IsAnswered(question.Type, answer))
            {
                if (question.IsRequired)
                {
                    return SurveyErrors.RequiredAnswerMissing(question.Text);
                }

                continue;
            }

            var invalid = SurveyQuestionRegistry.Get(question.Type).ValidateAnswer(question, answer);
            if (invalid is not null)
            {
                return invalid;
            }
        }

        return null;
    }
}
