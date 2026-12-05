using TCSA.V2026.Data.Enums;
using TCSA.V2026.Data.Models.Responses;
using TCSA.V2026.Helpers.Constants;

namespace TCSA.V2026.Helpers;

public static class FeedbackSuccesses
{
    public static readonly Success Submitted = new(FeedbackSuccessCodes.Submitted, "Thanks for your feedback!");

    public static readonly Success ItemDeleted = new(FeedbackSuccessCodes.Deleted, "Feedback deleted.");

    public static Success ItemStateSet(FeedbackReviewState state) => new(FeedbackSuccessCodes.Updated, $"Marked as {state}.");

    public static Success ClusterStateSet(int count, FeedbackReviewState state) => new(FeedbackSuccessCodes.Updated, $"Marked {count} as {state}.");

    public static Success ClusterDeleted(int count) => new(FeedbackSuccessCodes.Deleted, $"Deleted {count} feedback items.");
}
