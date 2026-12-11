using Hangfire;

namespace TCSA.V2026.Services.Belts;

public interface IBeltEvaluationScheduler
{
    void ScheduleBeltEvaluation(string userId);
}

public class BeltEvaluationScheduler(IBackgroundJobClient _backgroundJobClient) : IBeltEvaluationScheduler
{
    public void ScheduleBeltEvaluation(string userId)
    {
        _backgroundJobClient.Enqueue<BeltEvaluationJob>(x => x.Run(userId));
    }
}
