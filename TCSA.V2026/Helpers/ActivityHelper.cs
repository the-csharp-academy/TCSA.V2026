using TCSA.V2026.Data.DTOs;
using TCSA.V2026.Data.Models;

namespace TCSA.V2026.Helpers;

public static class ActivityHelper
{
    public static ActivityDisplay ToDisplay(ActivityRow row) => new()
    {
        ActivityId = row.Id,
        ActivityType = row.ActivityType,
        Date = row.DateSubmitted,
        ExperiencePoints = row.Xp,
        CurrentExperiencePoints = row.RunningTotal,
        IsDuplicate = row.IsDuplicate,
        Description = GetDescription(row)
    };

    private static string GetDescription(ActivityRow row) => row.ActivityType switch
    {
        ActivityType.ArticleRead => $"You read the article <b>{row.Title}</b>",
        ActivityType.ProjectSubmitted => $"You submitted the project <b>{row.Title}</b> for review.",
        ActivityType.ProjectCompleted => row.IsIssue
            ? $"You completed the issue <b>{row.Title}</b>."
            : $"You completed the project <b>{row.Title}</b>.",
        ActivityType.IssueSubmitted => $"You submitted the issue <b>{row.Title}</b>.",
        ActivityType.ChallengeCompleted => $"You completed the challenge <b>{row.Title}</b>.",
        ActivityType.CodeReviewCompleted => $"You completed a <b>{row.Title} review.</b>",
        ActivityType.NewBelt => row.Level is null
            ? "You achieved a new belt!"
            : $"You achieved {row.Level} belt!",
        _ => string.Empty
    };
}
