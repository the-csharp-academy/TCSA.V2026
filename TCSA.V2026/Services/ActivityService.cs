using Microsoft.EntityFrameworkCore;
using TCSA.V2026.Data;
using TCSA.V2026.Data.DTOs;
using TCSA.V2026.Data.Models;
using TCSA.V2026.Data.Models.Responses;

namespace TCSA.V2026.Services;

public interface IActivityService
{
    Task DeleteDupe(int activityId);
    Task<PaginatedList<ActivityRow>> GetUserActivity(string userId, ActivityType? type, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
}
public class ActivityService(IDbContextFactory<ApplicationDbContext> _factory) : IActivityService
{
    public async Task DeleteDupe(int activityId)
    {
        try
        {
            using (var context = _factory.CreateDbContext())
            {
                var activity = await context.UserActivity.FirstOrDefaultAsync(u => u.Id == activityId);

                context.UserActivity.Remove(activity!);

                await context.SaveChangesAsync();

            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    public async Task<PaginatedList<ActivityRow>> GetUserActivity(string userId, ActivityType? type, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        await using var context = await _factory.CreateDbContextAsync(cancellationToken);

        int articleRead = (int)ActivityType.ArticleRead;
        int projectCompleted = (int)ActivityType.ProjectCompleted;
        int codeReviewCompleted = (int)ActivityType.CodeReviewCompleted;
        int issueSubmitted = (int)ActivityType.IssueSubmitted;
        int challengeCompleted = (int)ActivityType.ChallengeCompleted;

        IQueryable<ActivityRow> rows = context.Database.SqlQuery<ActivityRow>($"""
            SELECT r.Id, r.ActivityType, r.DateSubmitted, r.Level, r.Title, r.IsIssue, r.Xp,
                   r.Balance - COALESCE(SUM(r.Xp) OVER (
                       ORDER BY r.DateSubmitted DESC, r.Id DESC
                       ROWS BETWEEN UNBOUNDED PRECEDING AND 1 PRECEDING), 0) AS RunningTotal,
                   CAST(CASE WHEN ROW_NUMBER() OVER (
                       PARTITION BY r.ActivityType, r.ProjectId, r.ChallengeId, r.Level
                       ORDER BY r.DateSubmitted DESC, r.Id DESC) > 1 THEN 1 ELSE 0 END AS bit) AS IsDuplicate
            FROM (
                SELECT ua.Id, ua.ActivityType, ua.DateSubmitted, ua.Level, ua.ProjectId, ua.ChallengeId,
                       u.ExperiencePoints AS Balance,
                       COALESCE(c.Title, i.Title, ch.Name) AS Title,
                       CAST(CASE WHEN c.Id IS NULL AND i.Id IS NOT NULL THEN 1 ELSE 0 END AS bit) AS IsIssue,
                       CASE
                           WHEN ua.ActivityType IN ({articleRead}, {codeReviewCompleted}) THEN COALESCE(c.ExperiencePoints, 0)
                           WHEN ua.ActivityType = {projectCompleted} THEN COALESCE(c.ExperiencePoints, i.ExperiencePoints, 0)
                           WHEN ua.ActivityType = {challengeCompleted} THEN COALESCE(ch.ExperiencePoints, 0)
                           ELSE 0
                       END AS Xp
                FROM UserActivity ua
                JOIN AspNetUsers u ON u.Id = ua.AppUserId
                LEFT JOIN CurriculumReferences c ON c.Id = ua.ProjectId
                LEFT JOIN Issues i ON i.ProjectId = ua.ProjectId
                                  AND ua.ActivityType IN ({projectCompleted}, {issueSubmitted})
                LEFT JOIN Challenges ch ON ch.Id = ua.ChallengeId
                                       AND ua.ActivityType = {challengeCompleted}
                WHERE ua.AppUserId = {userId}
            ) AS r
            """);

        if (type is not null)
        {
            rows = rows.Where(r => r.ActivityType == type);
        }

        var totalItems = await rows.CountAsync(cancellationToken);

        var items = await rows
            .OrderByDescending(r => r.DateSubmitted)
            .ThenByDescending(r => r.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PaginatedList<ActivityRow>(items, totalItems, pageNumber, pageSize);
    }
}
