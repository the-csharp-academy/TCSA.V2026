using TCSA.V2026.Data.DTOs;
using TCSA.V2026.Data.Enums;
using TCSA.V2026.Data.Models.Responses;
using TCSA.V2026.Helpers.Constants;

namespace TCSA.V2026.Helpers;

public static class FeedbackSubmissionValidator
{
    public static Error? Validate(string userId, FeedbackSubmissionDto submission)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return FeedbackErrors.UserRequired;
        }

        if (!Enum.IsDefined(submission.Category))
        {
            return FeedbackErrors.CategoryInvalid;
        }

        var descriptionLength = submission.Description?.Trim().Length ?? 0;
        if (descriptionLength < FeedbackLimits.DescriptionMinLength || descriptionLength > FeedbackLimits.DescriptionMaxLength)
        {
            return FeedbackErrors.DescriptionLength;
        }

        if (submission.Category != FeedbackCategory.Bug)
        {
            return null;
        }

        if (submission.Area is not { } area || !Enum.IsDefined(area))
        {
            return FeedbackErrors.AreaRequired;
        }

        if (string.IsNullOrWhiteSpace(submission.Page))
        {
            return FeedbackErrors.PageRequired;
        }

        if (FeedbackPageHelper.Normalize(submission.Page).Length > FeedbackLimits.PageMaxLength)
        {
            return FeedbackErrors.PageTooLong;
        }

        return null;
    }
}
