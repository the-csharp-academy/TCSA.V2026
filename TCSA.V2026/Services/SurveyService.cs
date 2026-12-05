using Microsoft.EntityFrameworkCore;
using TCSA.V2026.Data;
using TCSA.V2026.Data.DTOs;
using TCSA.V2026.Data.Enums;
using TCSA.V2026.Data.Models;
using TCSA.V2026.Data.Models.Responses;
using TCSA.V2026.Helpers;
using TCSA.V2026.Helpers.Constants;
using TCSA.V2026.Helpers.SurveyQuestions;

namespace TCSA.V2026.Services;

public interface ISurveyService
{
    Task<List<AvailableSurveyDto>> GetAvailableSurveys(string userId);
    Task<int> GetAvailableCount(string userId);
    Task<Result> SubmitSurvey(string userId, SurveySubmissionDto submission);
    Task<Result> RefuseSurvey(string userId, int surveyId);
}

public class SurveyService(IDbContextFactory<ApplicationDbContext> _factory, ILogger<SurveyService> _logger) : ISurveyService
{
    public async Task<List<AvailableSurveyDto>> GetAvailableSurveys(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return [];
        }

        using var context = _factory.CreateDbContext();

        var surveys = await AvailableTo(context, userId)
            .AsNoTracking()
            .Include(s => s.Questions).ThenInclude(q => ((ChoiceQuestion)q).Options)
            .OrderByDescending(s => s.CreatedAt)
            .ThenByDescending(s => s.Id)
            .ToListAsync();

        return [.. surveys.Select(s => s.ToDto())];
    }

    public async Task<int> GetAvailableCount(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return 0;
        }

        using var context = _factory.CreateDbContext();

        return await AvailableTo(context, userId).CountAsync();
    }

    public async Task<Result> SubmitSurvey(string userId, SurveySubmissionDto submission)
    {
        if (submission is null || string.IsNullOrWhiteSpace(userId))
        {
            return Result.Failure(SurveyErrors.Unavailable);
        }

        try
        {
            using var context = _factory.CreateDbContext();

            var survey = await context.Surveys
                .AsNoTracking()
                .Include(s => s.Questions).ThenInclude(q => ((ChoiceQuestion)q).Options)
                .FirstOrDefaultAsync(s => s.Id == submission.SurveyId);

            if (survey is null || survey.Status != SurveyStatus.Active)
            {
                return Result.Failure(SurveyErrors.Unavailable);
            }

            var earlier = await FindEarlierDecision(context, userId, survey.Id);
            if (earlier is not null)
            {
                return Result.Failure(earlier);
            }

            var invalid = SurveySubmissionValidator.Validate(survey, submission);
            if (invalid is not null)
            {
                return Result.Failure(invalid);
            }

            context.SurveyResponses.Add(new SurveyResponse
            {
                SurveyId = survey.Id,
                AppUserId = userId,
                SubmittedAt = DateTimeOffset.UtcNow,
                Answers = BuildAnswers(survey, submission)
            });

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                context.ChangeTracker.Clear();
                if (await context.SurveyResponses.AnyAsync(r => r.SurveyId == survey.Id && r.AppUserId == userId))
                {
                    return Result.Failure(SurveyErrors.AlreadySubmitted);
                }

                throw;
            }

            return Result.Success(SurveySuccesses.Submitted);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to submit survey {SurveyId} for user {UserId}", submission.SurveyId, userId);
            return Result.Failure(SurveyErrors.Unexpected("sending your answers"));
        }
    }

    public async Task<Result> RefuseSurvey(string userId, int surveyId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Result.Failure(SurveyErrors.Unavailable);
        }

        try
        {
            using var context = _factory.CreateDbContext();

            var isActive = await context.Surveys.AnyAsync(s => s.Id == surveyId && s.Status == SurveyStatus.Active);
            if (!isActive)
            {
                return Result.Failure(SurveyErrors.Unavailable);
            }

            var earlier = await FindEarlierDecision(context, userId, surveyId);
            if (earlier is not null)
            {
                return Result.Failure(earlier);
            }

            context.SurveyRefusals.Add(new SurveyRefusal
            {
                SurveyId = surveyId,
                AppUserId = userId,
                RefusedAt = DateTimeOffset.UtcNow
            });

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                context.ChangeTracker.Clear();
                if (await context.SurveyRefusals.AnyAsync(r => r.SurveyId == surveyId && r.AppUserId == userId))
                {
                    return Result.Failure(SurveyErrors.AlreadyRefused);
                }

                throw;
            }

            return Result.Success(SurveySuccesses.Refused);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to refuse survey {SurveyId} for user {UserId}", surveyId, userId);
            return Result.Failure(SurveyErrors.Unexpected("hiding the survey"));
        }
    }

    private static IQueryable<Survey> AvailableTo(ApplicationDbContext context, string userId) =>
        context.Surveys.Where(s =>
            s.Status == SurveyStatus.Active &&
            !context.SurveyResponses.Any(r => r.SurveyId == s.Id && r.AppUserId == userId) &&
            !context.SurveyRefusals.Any(r => r.SurveyId == s.Id && r.AppUserId == userId));

    private static async Task<Error?> FindEarlierDecision(ApplicationDbContext context, string userId, int surveyId)
    {
        if (await context.SurveyResponses.AnyAsync(r => r.SurveyId == surveyId && r.AppUserId == userId))
        {
            return SurveyErrors.AlreadySubmitted;
        }

        if (await context.SurveyRefusals.AnyAsync(r => r.SurveyId == surveyId && r.AppUserId == userId))
        {
            return SurveyErrors.AlreadyRefused;
        }

        return null;
    }

    private static List<SurveyAnswer> BuildAnswers(Survey survey, SurveySubmissionDto submission)
    {
        var byQuestion = (submission.Answers ?? []).ToDictionary(a => a.QuestionId);
        var answers = new List<SurveyAnswer>();

        foreach (var question in survey.Questions.OrderBy(q => q.Order))
        {
            var answer = byQuestion.GetValueOrDefault(question.Id);

            if (SurveyQuestionRegistry.IsAnswered(question.Type, answer))
            {
                answers.Add(SurveyQuestionRegistry.Get(question.Type).CreateAnswer(question, answer));
            }
        }

        return answers;
    }
}
