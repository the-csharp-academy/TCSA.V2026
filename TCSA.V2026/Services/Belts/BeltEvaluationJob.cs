using Hangfire;

namespace TCSA.V2026.Services.Belts;

public class BeltEvaluationJob(IBeltService _beltService)
{
    [AutomaticRetry(Attempts = 3)]
    public async Task Run(string userId)
    {
        var result = await _beltService.EvaluateBelt(userId);

        if (result.IsFailure)
            throw new InvalidOperationException($"Belt evaluation failed for user {userId}: {result.Message}");
    }
}
