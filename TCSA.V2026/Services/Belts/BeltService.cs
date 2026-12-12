using Microsoft.EntityFrameworkCore;
using TCSA.V2026.Data;
using TCSA.V2026.Data.Enums;
using TCSA.V2026.Data.Models;
using TCSA.V2026.Data.Models.Responses;
using TCSA.V2026.Helpers;

namespace TCSA.V2026.Services.Belts;

public enum BeltChangeSource
{
    Automatic,
    Manual
}

public interface IBeltService
{
    Task<Result> EvaluateBelt(string userId, CancellationToken cancellationToken = default);
    Task<Result> Apply(string userId, Level targetLevel, BeltChangeSource source, CancellationToken cancellationToken = default);
}

public class BeltService(
    IDbContextFactory<ApplicationDbContext> _factory,
    IDiscordService _discordService,
    ICustomEmailSender _emailSender,
    IPeerReviewService _peerReviewService,
    ILogger<BeltService> _logger) : IBeltService
{
    public async Task<Result> EvaluateBelt(string userId, CancellationToken cancellationToken = default)
    {
        try
        {
            using var context = _factory.CreateDbContext();
            var user = await context.AspNetUsers
                .Include(u => u.DashboardProjects.Where(p => p.IsCompleted))
                .Include(u => u.Issues.Where(i => i.IsClosed))
                .AsSplitQuery()
                .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken: cancellationToken);

            if (user is null)
                return Result.Failure(new Error("Belt.UserNotFound", $"User {userId} not found."));

            var completedProjects = user.DashboardProjects.Select(x => x.ProjectId).ToList();
            var reviews = await _peerReviewService.GetCompletedReviewsCount(userId, cancellationToken);
            var issues = user.Issues.Count;
            var newBelt = RoadmapHelper.GetExpectedBelt(completedProjects, issues, reviews);

            if (newBelt <= user.Level)
                return Result.Success();

            return await Apply(userId, newBelt, BeltChangeSource.Automatic, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return Result.Failure(new Error("Belt.Unexpected", ex.Message));
        }
    }

    public async Task<Result> Apply(string userId, Level targetLevel, BeltChangeSource source, CancellationToken cancellationToken = default)
    {
        BeltNotification notification;

        try
        {
            using var context = _factory.CreateDbContext();
            var found = await context.AspNetUsers.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

            if (found is null)
                return Result.Failure(new Error("Belt.UserNotFound", $"User {userId} not found."));

            var user = found;

            var isChange = source == BeltChangeSource.Manual
                ? targetLevel != user.Level
                : targetLevel > user.Level;

            if (!isChange)
                return Result.Success();

            user.Level = targetLevel;
            user.HasPendingBeltNotification = true;

            await context.UserActivity.AddAsync(new AppUserActivity
            {
                AppUserId = userId,
                ProjectId = 0,
                ChallengeId = 0,
                DateSubmitted = DateTimeOffset.UtcNow,
                ActivityType = ActivityType.NewBelt,
                Level = targetLevel
            }, cancellationToken);

            try
            {
                await context.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                return Result.Success();
            }

            notification = new BeltNotification(
                user.Id,
                user.DiscordAlias,
                user.Email,
                user.FirstName,
                string.IsNullOrEmpty(user.FirstName) ? user.GithubUsername : user.FirstName);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return Result.Failure(new Error("Belt.Unexpected", ex.Message));
        }

        await RunSideEffects(notification, targetLevel);
        return Result.Success();
    }

    private async Task RunSideEffects(BeltNotification user, Level level)
    {
        if (user.DiscordAlias != null)
        {
            try
            {
                await _discordService.ChangeDiscordBelt(user.DiscordAlias, level);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Discord belt update failed for user {UserId}", user.UserId);
            }
        }

        try
        {
            var body = EmailHelper.GetNewBeltBody(user.FirstName, user.DisplayName ?? string.Empty, level);
            await _emailSender.SendEmailAsync(user.Email, "You achieved a new belt!", body);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Belt email failed for user {UserId}", user.UserId);
        }
    }
}
