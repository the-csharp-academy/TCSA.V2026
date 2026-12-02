using Microsoft.EntityFrameworkCore;
using TCSA.V2026.Data;
using TCSA.V2026.Data.DTOs;
using TCSA.V2026.Data.Enums;
using TCSA.V2026.Data.Models;
using TCSA.V2026.Data.Models.Responses;
using TCSA.V2026.Helpers;
using TCSA.V2026.Helpers.Constants;

namespace TCSA.V2026.Services;

public interface IFeedbackService
{
    Task<Result> Submit(string userId, FeedbackSubmissionDto submission);
}

public class FeedbackService(IDbContextFactory<ApplicationDbContext> _factory, ILogger<FeedbackService> _logger) : IFeedbackService
{
    public async Task<Result> Submit(string userId, FeedbackSubmissionDto submission)
    {
        var invalid = FeedbackSubmissionValidator.Validate(userId, submission);
        if (invalid is not null)
        {
            return Result.Failure(invalid);
        }

        try
        {
            using var context = _factory.CreateDbContext();

            var now = DateTimeOffset.UtcNow;
            var windowStart = now - FeedbackLimits.RateLimitWindow;
            var recentCount = await context.FeedbackItems
                .CountAsync(f => f.AppUserId == userId && f.CreatedAt >= windowStart);

            if (recentCount >= FeedbackLimits.RateLimitMaxSubmissions)
            {
                return Result.Failure(FeedbackErrors.RateLimited);
            }

            var isBug = submission.Category == FeedbackCategory.Bug;

            var item = new FeedbackItem
            {
                AppUserId = userId,
                Category = submission.Category,
                Body = submission.Description!.Trim(),
                OriginUrl = Truncate(FeedbackPageHelper.Normalize(submission.OriginUrl), FeedbackLimits.OriginUrlMaxLength),
                Area = isBug ? submission.Area : null,
                ReportedPage = isBug ? FeedbackPageHelper.Normalize(submission.Page) : null,
                ReviewState = FeedbackReviewState.New,
                CreatedAt = now
            };

            context.FeedbackItems.Add(item);
            await context.SaveChangesAsync();

            return Result.Success(FeedbackSuccesses.Submitted);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to save feedback for user {UserId}", userId);
            return Result.Failure(FeedbackErrors.Unexpected("sending your feedback"));
        }
    }

    private static string Truncate(string value, int maxLength) =>
        value.Length <= maxLength ? value : value[..maxLength];
}
