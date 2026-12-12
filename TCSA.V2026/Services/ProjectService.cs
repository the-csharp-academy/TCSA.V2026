using Microsoft.EntityFrameworkCore;
using TCSA.V2026.Data;
using TCSA.V2026.Data.Curriculum;
using TCSA.V2026.Data.Models;
using TCSA.V2026.Data.Models.Responses;
using TCSA.V2026.Helpers;
using TCSA.V2026.Services.Belts;

namespace TCSA.V2026.Services;

public interface IProjectService
{
    Task<Result> MarkAsCompleted(int projectId);
    Task<bool> IsProjectCompleted(string userId, int projectId, CancellationToken cancellationToken = default);
    Task<List<int>> GetCompletedProjectsById(string userId);
    Task<Result> CreateDashboardProject(int projectId, string userId, string url);
    Task<Result> UpdateDashboardProjectUrl(int projectId, string userId, string url);
    Task<Result> MarkArticleAsRead(int projectId, string userId, CancellationToken cancellation = default);
    Task<Result> DeleteProject(int dashboardProjectId, string userId);
    Task<Result> Archive(int dashboardProjectId);
    Task<Result> AcknowledgeNotifications(string userId);
    Task<int> GetCompletionCount(int projectId, bool isArticle, CancellationToken cancellationToken = default);
    Task<Result> ResetCourse(string userId, Course course);

}

public class ProjectService(
    IDbContextFactory<ApplicationDbContext> _factory,
    IBadgeService _badgeService,
    IBeltEvaluationScheduler _beltEvaluationScheduler) : IProjectService
{
    public async Task<Result> ResetCourse(string userId, Course course)
    {
        if (string.IsNullOrWhiteSpace(userId) || course?.Articles is null)
        {
            return Result.Failure(new Error("Course.InvalidRequest", "A user and course are required."));
        }

        try
        {
            await using var context = _factory.CreateDbContext();
            var user = await context.Users.FirstOrDefaultAsync(x => x.Id == userId);

            if (user is null)
            {
                return Result.Failure(new Error("Course.UserNotFound", "User not found."));
            }

            var chapterIds = course.Articles.Select(article => article.Id).ToHashSet();
            var dashboardProjects = await context.DashboardProjects
                .Where(project => project.AppUserId == userId && chapterIds.Contains(project.ProjectId))
                .ToListAsync();
            var activities = await context.UserActivity
                .Where(activity => activity.AppUserId == userId && chapterIds.Contains(activity.ProjectId))
                .ToListAsync();

            var completedChapterIds = dashboardProjects
                .Where(project => project.IsCompleted)
                .Select(project => project.ProjectId)
                .ToHashSet();
            var xpToRemove = course.Articles
                .Where(article => completedChapterIds.Contains(article.Id))
                .Sum(article => article.ExperiencePoints);

            context.UserActivity.RemoveRange(activities);
            context.DashboardProjects.RemoveRange(dashboardProjects);
            user.ExperiencePoints = Math.Max(0, user.ExperiencePoints - xpToRemove);

            await context.SaveChangesAsync();

            return Result.Success(new Success("Course.ProgressReset", "Course progress reset."));
        }
        catch (Exception ex)
        {
            return Result.Failure(new Error("Course.Unexpected", ex.Message));
        }
    }

    public async Task<Result> AcknowledgeNotifications(string userId)
    {
        try
        {
            using (var context = _factory.CreateDbContext())
            {
                var projects = await context.DashboardProjects
                    .Where(p => p.AppUserId == userId)
                    .Where(p => p.IsPendingNotification)
                    .ToListAsync();

                foreach (var p in projects)
                {
                    p.IsPendingNotification = false;
                }

                await context.SaveChangesAsync();

            }
            return Result.Success();
        }
        catch (Exception ex)
        {
            return Result.Failure(new Error("Project.Unexpected", ex.Message));
        }
    }

    public async Task<Result> DeleteProject(int dashboardProjectId, string userId)
    {
        try
        {
            using (var context = _factory.CreateDbContext())
            {
                var project = await context.DashboardProjects.FirstOrDefaultAsync(p => p.Id == dashboardProjectId);

                if (project == null)
                {
                    return Result.Failure(new Error("Project.NotFound", "Project Not Found"));
                }

                var activity = context.UserActivity.Where(a => a.AppUserId == userId && a.ProjectId == project.ProjectId);

                context.DashboardProjects.Remove(project);
                context.UserActivity.RemoveRange(activity);

                await context.SaveChangesAsync();
            }

            return Result.Success();
        }
        catch (Exception ex)
        {
            return Result.Failure(new Error("Project.Unexpected", ex.Message));
        }
    }

    public async Task<Result> Archive(int dashboardProjectId)
    {
        string reviewerId;

        try
        {
            using (var context = _factory.CreateDbContext())
            {
                var reviewProject = await context.UserReviews
                    .Include(r => r.DashboardProject)
                    .Include(r => r.User)
                        .ThenInclude(u => u.UserActivity)
                    .FirstOrDefaultAsync(x => x.DashboardProjectId == dashboardProjectId);

                if (reviewProject == null)
                {
                    return Result.Failure(new Error("Project.NotFound", "Project Not Found"));
                }

                var academyProject = ProjectHelper.GetProjects().FirstOrDefault(x => x.Id == reviewProject.DashboardProject.ProjectId);

                reviewProject.DashboardProject.IsArchived = true;
                reviewProject.DashboardProject.IsPendingReview = false;
                reviewProject.User.UserActivity.Add(new AppUserActivity
                {
                    ProjectId = reviewProject.DashboardProject.ProjectId,
                    AppUserId = reviewProject.AppUserId,
                    DateSubmitted = DateTime.UtcNow,
                    ActivityType = ActivityType.CodeReviewCompleted
                });
                reviewProject.User.ExperiencePoints = reviewProject.User.ExperiencePoints + academyProject.ExperiencePoints;

                await context.SaveChangesAsync();
                reviewerId = reviewProject.AppUserId;
            }
        }
        catch (Exception ex)
        {
            return Result.Failure(new Error("Project.Unexpected", ex.Message));
        }

        try
        {
            _beltEvaluationScheduler.ScheduleBeltEvaluation(reviewerId);
        }
        catch (Exception)
        {
        }

        return Result.Success();
    }

    public async Task<List<int>> GetCompletedProjectsById(string userId)
    {
        try
        {
            using (var context = _factory.CreateDbContext())
            {
                return await context.DashboardProjects
                    .Where(x => x.AppUserId == userId && x.IsCompleted)
                    .Select(x => x.ProjectId)
                    .ToListAsync();
            }
        }
        catch (Exception ex)
        {
            return null;
        }
    }

    public async Task<Result> CreateDashboardProject(int projectId, string userId, string url)
    {
        try
        {
            using var context = _factory.CreateDbContext();
            var hasActiveDashboardProject = await context.DashboardProjects
                .AnyAsync(dp => dp.ProjectId == projectId && dp.AppUserId == userId && !dp.IsArchived);

            if (!hasActiveDashboardProject)
            {
                var newProject = new DashboardProject
                {
                    ProjectId = projectId,
                    AppUserId = userId,
                    IsCompleted = false,
                    IsArchived = false,
                    IsPendingNotification = false,
                    IsPendingReview = true,
                    DateSubmitted = DateTime.UtcNow,
                    GithubUrl = url
                };

                await context.DashboardProjects.AddAsync(newProject);
                await AddUserActivity(context, userId, projectId, ActivityType.ProjectSubmitted);

                await context.SaveChangesAsync();
            }
        }
        catch (Exception ex)
        {
            return Result.Failure(new Error("Project.Unexpected", ex.Message));
        }

        return Result.Success();
    }

    public async Task<Result> UpdateDashboardProjectUrl(int projectId, string userId, string url)
    {
        try
        {
            using var context = _factory.CreateDbContext();
            var dashboardProject = await context.DashboardProjects
                .FirstOrDefaultAsync(dp => dp.ProjectId == projectId && dp.AppUserId == userId && !dp.IsArchived);

            dashboardProject!.GithubUrl = url;
            await context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            return Result.Failure(new Error("Project.Unexpected", ex.Message));
        }

        return Result.Success();
    }

    public async Task<Result> MarkArticleAsRead(int projectId, string userId, CancellationToken cancellationToken = default)
    {
        var shouldSchedule = false;
        var project = DashboardProjectsHelpers.GetProject(projectId);

        try
        {
            using var context = _factory.CreateDbContext();
            var user = await context.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

            var hasActiveDashboardProject = await context.DashboardProjects
                .AnyAsync(dp => dp.ProjectId == projectId && dp.AppUserId == userId && !dp.IsArchived, cancellationToken: cancellationToken);

            if (user != null && !hasActiveDashboardProject)
            {
                var newProject = new DashboardProject
                {
                    ProjectId = projectId,
                    AppUserId = userId,
                    IsCompleted = true,
                    IsArchived = false,
                    IsPendingNotification = false,
                    IsPendingReview = false,
                    DateSubmitted = DateTime.UtcNow,
                    GithubUrl = string.Empty
                };

                await context.DashboardProjects.AddAsync(newProject, cancellationToken);
                await AddUserActivity(context, userId, projectId, ActivityType.ArticleRead);

                user.ExperiencePoints = user.ExperiencePoints + project.ExperiencePoints;

                await context.SaveChangesAsync(cancellationToken);

                shouldSchedule = RoadmapHelper.IsArticleInRoadmap(projectId);
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return Result.Failure(new Error("Article.Unexpected", ex.Message));
        }

        if (shouldSchedule)
        {
            try
            {
                _beltEvaluationScheduler.ScheduleBeltEvaluation(userId);
            }
            catch (Exception)
            {
            }
        }

        return Result.Success();
    }

    private async Task AddUserActivity(ApplicationDbContext context, string userId, int projectId, ActivityType activityType)
    {
        await context.UserActivity.AddAsync(new AppUserActivity
        {
            ProjectId = projectId,
            AppUserId = userId,
            DateSubmitted = DateTime.UtcNow,
            ActivityType = activityType
        });
    }

    public async Task<bool> IsProjectCompleted(string userId, int projectId, CancellationToken cancellationToken = default)
    {
        try
        {
            using (var context = _factory.CreateDbContext())
            {
                return await context.DashboardProjects
                    .AnyAsync(
                        x => x.IsCompleted
                        && x.ProjectId == projectId
                        && x.AppUserId == userId,
                        cancellationToken
                    );
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return false;
        }
    }

    public async Task<Result> MarkAsCompleted(int projectId)
    {
        string appUserId;
        bool isCommunityIssue;

        try
        {
            using (var context = _factory.CreateDbContext())
            {
                var project = await context.DashboardProjects
                    .Include(dp => dp.AppUser)
                    .FirstOrDefaultAsync(p => p.Id == projectId);

                if (project == null)
                {
                    return Result.Failure(new Error("Project.NotFound", "Project Not Found"));
                }

                project.IsCompleted = true;
                project.IsPendingReview = false;
                project.DateCompleted = DateTime.UtcNow;
                project.IsPendingNotification = true;

                if (project.ProjectId == (int)ArticleName.FreestyleProject)
                {
                    project.IsArchived = true;
                }

                int experiencePoints;
                var dashboardProject = DashboardProjectsHelpers.GetProject(project.ProjectId);
                isCommunityIssue = dashboardProject == null;

                if (isCommunityIssue)
                {
                    var issue = await context.Issues.FirstOrDefaultAsync(x => x.ProjectId == project.ProjectId);
                    experiencePoints = issue.ExperiencePoints;
                    issue.IsClosed = true;
                }
                else
                {
                    experiencePoints = dashboardProject.ExperiencePoints;
                }

                context.UserActivity.Add(new AppUserActivity
                {
                    AppUserId = project.AppUser.Id,
                    ProjectId = project.ProjectId,
                    DateSubmitted = DateTime.UtcNow,
                    ActivityType = ActivityType.ProjectCompleted
                });

                context.Users.Attach(project.AppUser);
                project.AppUser.ExperiencePoints += experiencePoints;
                context.Entry(project.AppUser).Property(u => u.ExperiencePoints).IsModified = true;

                await context.SaveChangesAsync();

                appUserId = project.AppUser.Id;
            }
        }
        catch (Exception ex)
        {
            return Result.Failure(new Error("Project.Unexpected", ex.Message));
        }

        try
        {
            _beltEvaluationScheduler.ScheduleBeltEvaluation(appUserId);

            if (isCommunityIssue)
            {
                await _badgeService.AwardPlatformBuilderBadges(appUserId);
            }
        }
        catch (Exception)
        {
        }

        return Result.Success();
    }

    public async Task<int> GetCompletionCount(int projectId, bool isArticle, CancellationToken cancellationToken = default)
    {
        try
        {
            using (var context = _factory.CreateDbContext())
            {
                var activityType = isArticle ? ActivityType.ArticleRead : ActivityType.ProjectCompleted;
                return await context.UserActivity
                    .CountAsync(x => x.ProjectId == projectId && x.ActivityType == activityType, cancellationToken);
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return 0;
        }
    }
}

