using TCSA.V2026.Data.Models.Responses;
using TCSA.V2026.Helpers.Constants;

namespace TCSA.V2026.Helpers;

public static class FeedbackErrors
{
    public static readonly Error UserRequired = new(FeedbackErrorCodes.UserRequired, "You need to be signed in to send feedback.");

    public static readonly Error CategoryInvalid = new(FeedbackErrorCodes.CategoryInvalid, "Please choose a valid feedback category.");

    public static readonly Error DescriptionLength = new(FeedbackErrorCodes.DescriptionLength,
        $"Please write between {FeedbackLimits.DescriptionMinLength} and {FeedbackLimits.DescriptionMaxLength} characters.");

    public static readonly Error AreaRequired = new(FeedbackErrorCodes.AreaRequired, "Please choose the area the bug is in.");

    public static readonly Error PageRequired = new(FeedbackErrorCodes.PageRequired, "Please tell us which page the bug is on.");

    public static readonly Error PageTooLong = new(FeedbackErrorCodes.PageTooLong, $"The page can be at most {FeedbackLimits.PageMaxLength} characters.");

    public static readonly Error RateLimited = new(FeedbackErrorCodes.RateLimited, "You've sent a lot of feedback in a short time. Please try again in a few minutes.");

    public static readonly Error NotFound = new(FeedbackErrorCodes.NotFound, "That feedback item no longer exists.");

    public static readonly Error StateInvalid = new(FeedbackErrorCodes.StateInvalid, "That is not a valid review state.");

    public static readonly Error Conflict = new(FeedbackErrorCodes.Conflict, "This feedback changed while you were looking at it. The list has been refreshed, so please review it and try again.");

    public static Error Unexpected(string action) => new(FeedbackErrorCodes.Unexpected, $"Something went wrong while {action}.");
}
