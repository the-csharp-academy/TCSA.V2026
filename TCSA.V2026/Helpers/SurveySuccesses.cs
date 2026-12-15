using TCSA.V2026.Data.Models.Responses;
using TCSA.V2026.Helpers.Constants;

namespace TCSA.V2026.Helpers;

public static class SurveySuccesses
{
    public static readonly Success DraftSaved = new(SurveySuccessCodes.Created, "Survey saved as a draft.");

    public static readonly Success Activated = new(SurveySuccessCodes.Activated, "Survey activated. It is now available to every user.");

    public static readonly Success Deactivated = new(SurveySuccessCodes.Deactivated, "Survey deactivated. Its responses are kept.");

    public static readonly Success Deleted = new(SurveySuccessCodes.Deleted, "Survey deleted.");

    public static readonly Success Submitted = new(SurveySuccessCodes.Submitted, "Thanks for your feedback!");

    public static readonly Success Refused = new(SurveySuccessCodes.Refused, "You won't see this survey again.");
}
