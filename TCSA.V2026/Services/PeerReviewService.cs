using Microsoft.EntityFrameworkCore;
using System.Data;
using TCSA.V2026.Data;
using TCSA.V2026.Data.Curriculum;
using TCSA.V2026.Data.DTOs;
using TCSA.V2026.Data.Enums;
using TCSA.V2026.Data.Models;
using TCSA.V2026.Data.Models.Responses;
using TCSA.V2026.Helpers;
using TCSA.V2026.Services.Belts;

namespace TCSA.V2026.Services;

public interface IPeerReviewService
{
    Task<List<CodeReviewDetail>> GetCodeReviewDetails(string userId);
    Task<ApplicationUser> GetUserForPeerReview(string reviewerId);
    Task<List<PeerReviewDisplay>> GetProjectsForPeerReview(string userId);
    Task<Result> AssignUserToCodeReview(string userId, int id);
    Task<Result> ReleaseUserFromCodeReview(string userId, int id);
    Task<Result> MarkChangesRequested(string reviewerId, int dashboardProjectId);
    Task<Result> MarkCodeReviewAsCompleted(string reviewerId, int dashboardProjectId);
    Task<int> GetCompletedReviewsCount(string userId, CancellationToken cancellationToken = default);
}
public class PeerReviewService(
    IDbContextFactory<ApplicationDbContext> _factory,
    IBadgeService _badgeService,
    IBeltEvaluationScheduler _beltEvaluationScheduler) : IPeerReviewService
{
    public async Task<Result> AssignUserToCodeReview(string userId, int id)
    {
        try
        {
            using (var context = _factory.CreateDbContext())
            {
                await context.UserReviews.AddAsync(new UserReview
                {
                    AppUserId = userId,
                    DashboardProjectId = id
                });

                await context.SaveChangesAsync();
            }

            return Result.Success();
        }
        catch (Exception ex)
        {
            return Result.Failure(new Error("PeerReview.Unexpected", ex.Message));
        }
    }

    public async Task<Result> ReleaseUserFromCodeReview(string userId, int id)
    {
        try
        {
            using (var context = _factory.CreateDbContext())
            {
                var userReview = await context.UserReviews
                    .Include(x => x.DashboardProject)
                    .FirstOrDefaultAsync(x => x.AppUserId == userId && x.DashboardProjectId == id);

                if (userReview is null)
                {
                    return Result.Failure(new Error("PeerReview.UserReviewNotFound", "User is Null"));
                }

                if (userReview.DashboardProject.IsCompleted)
                {
                    return Result.Failure(new Error("PeerReview.ProjectAlreadyCompleted", "Project is already completed and cannot be released."));
                }

                context.UserReviews.Remove(userReview);
                await context.SaveChangesAsync();
            }

            return Result.Success();
        }
        catch (Exception ex)
        {
            return Result.Failure(new Error("PeerReview.Unexpected", ex.Message));
        }
    }

    public async Task<ApplicationUser> GetUserForPeerReview(string reviewerId)
    {
        try
        {
            using (var context = _factory.CreateDbContext())
            {
                return await context.AspNetUsers
                    .Include(x => x.CodeReviewProjects)
                    .FirstOrDefaultAsync(x => x.Id.Equals(reviewerId));
            }
        }
        catch (Exception ex)
        {
            return null;
        }
    }

    public async Task<List<PeerReviewDisplay>> GetProjectsForPeerReview(string userId)
    {
        var validUrls = new[]
        {
            "https://github.com/the-csharp-academy/CodeReviews",
            "https://github.com/TheCSharpAcademy/CodeReviews"
        };

        try
        {
            using (var context = _factory.CreateDbContext())
            {
                var user = await context.AspNetUsers
                    .AsNoTracking()
                    .Include(x => x.CodeReviewProjects)
                    .Include(x => x.DashboardProjects.Where(dp => dp.IsCompleted))
                    .FirstOrDefaultAsync(x => x.Id.Equals(userId));

                if (user.Level < Level.Yellow)
                {
                    return new List<PeerReviewDisplay> { };
                }

                List<int> eligibleProjectIds =
                    PeerReviewHelpers.DetermineReviewableProjectIds(user.Level, user.DashboardProjects.Select(dp => dp.ProjectId));

                var assignedProjectIds = context.UserReviews
                    .Where(x => x.AppUserId != user.Id)
                    .Select(x => x.DashboardProjectId);

                var projects = await context.DashboardProjects
                    .AsNoTracking()
                    .Include(x => x.AppUser)
                    .Where(x => x.IsPendingReview
                        && eligibleProjectIds.Contains(x.ProjectId)
                        && !assignedProjectIds.Contains(x.Id)
                        && (x.GithubUrl.StartsWith(validUrls[0]) || x.GithubUrl.StartsWith(validUrls[1])))
                    .OrderBy(x => x.DateSubmitted)
                    .ToListAsync();

                var reviewedIds = new HashSet<int>(user.CodeReviewProjects.Select(x => x.DashboardProjectId));
                return PeerReviewHelpers.MapPeerReviewDisplays(projects, reviewedIds);
            }
        }
        catch (Exception ex)
        {
            return null;
        }
    }

    public async Task<List<CodeReviewDetail>> GetCodeReviewDetails(string userId)
    {
        try
        {
            using (var context = _factory.CreateDbContext())
            {
                var result = await context.UserReviews
                    .Where(x => x.AppUserId == userId)
                    .Select(review => new
                    {
                        review.DashboardProject.ProjectId,
                        review.DashboardProject.IsCompleted,
                        review.DashboardProject.IsArchived,
                        review.DashboardProject.GithubUrl,
                        review.DashboardProject.Id,
                        UserName = review.DashboardProject.AppUser.FirstName + " " + review.DashboardProject.AppUser.LastName
                    })
                    .Where(project => project.ProjectId != null)
                    .Select(project => new CodeReviewDetail
                    {
                        ProjectId = project.ProjectId,
                        IsCompleted = project.IsCompleted || project.IsArchived,
                        IsArchived = project.IsArchived,
                        UserName = project.UserName,
                        GithubUrl = project.GithubUrl,
                        DashboardProjectId = project.Id
                    })
                    .ToListAsync();

                return result;
            }
        }
        catch (Exception ex)
        {
            return null;
        }
    }

    public async Task<int> GetCompletedReviewsCount(string userId, CancellationToken cancellationToken = default)
    {
        using var context = _factory.CreateDbContext();
        return await context.UserActivity
            .CountAsync(a => a.AppUserId == userId && a.ActivityType == ActivityType.CodeReviewCompleted, cancellationToken);
    }

    public async Task<Result> MarkChangesRequested(string reviewerId, int dashboardProjectId)
    {
        try
        {
            using var context = _factory.CreateDbContext();
            var requestedAt = DateTimeOffset.UtcNow;
            var updated = await context.DashboardProjects
                .Where(p => p.Id == dashboardProjectId && p.IsPendingReview && !p.IsCompleted && !p.IsArchived
                    && p.DateRequestedChange == default
                    && context.UserReviews.Any(r => r.DashboardProjectId == p.Id && r.AppUserId == reviewerId))
                .ExecuteUpdateAsync(s => s.SetProperty(p => p.DateRequestedChange, requestedAt));

            if (updated == 0)
            {
                return Result.Failure(new Error("PeerReview.Unavailable", "The review status or assignment has already changed."));
            }

            return Result.Success();
        }
        catch (Exception ex)
        {
            return Result.Failure(new Error("PeerReview.Unexpected", ex.Message));
        }
    }

    public async Task<Result> MarkCodeReviewAsCompleted(string reviewerId, int dashboardProjectId)
    {
        int reviewedProjectsCount;
        string studentId;

        try
        {
            using (var context = _factory.CreateDbContext())
            {
                var reviewer = await context.Users
                    .Include(x => x.UserActivity.Where(x => x.ActivityType == ActivityType.CodeReviewCompleted))
                    .FirstOrDefaultAsync(x => x.Id == reviewerId);

                if (reviewer is null)
                {
                    return Result.Failure(new Error("PeerReview.ReviewerNotFound", "Reviewer not found."));
                }

                var reviewedProjects = reviewer.UserActivity;

                var dashboardProject = await context.DashboardProjects
                    .Include(dp => dp.AppUser)
                    .FirstOrDefaultAsync(x => x.Id == dashboardProjectId);

                if (dashboardProject is null)
                {
                    return Result.Failure(new Error("PeerReview.DashboardProjectNotFound", "Dashboard project not found."));
                }

                if (dashboardProject.IsCompleted)
                {
                    return Result.Failure(new Error("PeerReview.ProjectAlreadyMarkedCompleted", "Project is already marked as completed."));
                }

                var academyProject = ProjectHelper.GetProjects().FirstOrDefault(x => x.Id == dashboardProject.ProjectId);

                dashboardProject.IsPendingReview = false;
                dashboardProject.IsPendingNotification = true;
                dashboardProject.IsCompleted = true;
                dashboardProject.DateCompleted = DateTime.UtcNow;

                if (dashboardProject.ProjectId == (int)ArticleName.FreestyleProject)
                {
                    dashboardProject.IsArchived = true;
                }

                studentId = dashboardProject.AppUserId;
                context.UserActivity.AddRange(
                    new AppUserActivity
                    {
                        ProjectId = dashboardProject.ProjectId,
                        AppUserId = studentId,
                        DateSubmitted = DateTime.UtcNow,
                        ActivityType = ActivityType.ProjectCompleted
                    },
                    new AppUserActivity
                    {
                        ProjectId = dashboardProject.ProjectId,
                        AppUserId = reviewerId,
                        DateSubmitted = DateTime.UtcNow,
                        ActivityType = ActivityType.CodeReviewCompleted
                    }
                );

                if (reviewer != null
                    && reviewedProjects != null
                    && reviewer.ReviewExperiencePoints == 0
                    && reviewedProjects.Count > 0)
                {
                    //This has to be retroactive, so if some user has reviews but no points, it will calculate them first.
                    //This is the same as the leaderboard calculation, but just in case the leaderboard calculation is never done and some user escapes the check, we make sure that the points are set here.
                    foreach (AppUserActivity review in reviewedProjects)
                    {
                        var reviewAcademyProject = ProjectHelper.GetProjects().FirstOrDefault(x => x.Id == review.ProjectId);

                        reviewer.ReviewExperiencePoints = reviewer.ReviewExperiencePoints + reviewAcademyProject.ExperiencePoints;
                    }
                    //If reviewer has no experience points set, that means the reviewedProjects column is also not set yet.
                    reviewer.ReviewedProjects = reviewedProjects.Count;
                }

                dashboardProject.AppUser.ExperiencePoints = dashboardProject.AppUser.ExperiencePoints + academyProject.ExperiencePoints;
                reviewer.ExperiencePoints = reviewer.ExperiencePoints + academyProject.ExperiencePoints;
                reviewer.ReviewedProjects = reviewer.ReviewedProjects + 1;

                await context.SaveChangesAsync();

                reviewedProjectsCount = reviewer.ReviewedProjects;
            }
        }
        catch (Exception ex)
        {
            return Result.Failure(new Error("PeerReview.Unexpected", ex.Message));
        }

        try
        {
            _beltEvaluationScheduler.ScheduleBeltEvaluation(reviewerId);
            _beltEvaluationScheduler.ScheduleBeltEvaluation(studentId);
            await _badgeService.AwardReviewBadges(reviewerId, reviewedProjectsCount);
        }
        catch (Exception)
        {
        }

        return Result.Success();
    }
}
