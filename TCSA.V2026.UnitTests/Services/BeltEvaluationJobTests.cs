using Moq;
using TCSA.V2026.Data.Models.Responses;
using TCSA.V2026.Services.Belts;

namespace TCSA.V2026.UnitTests.Services;

[TestFixture]
public class BeltEvaluationJobTests
{
    [Test]
    public async Task Run_WhenEvaluationSucceeds_DoesNotThrow()
    {
        var beltService = new Mock<IBeltService>();
        beltService.Setup(x => x.EvaluateBelt("u1", It.IsAny<CancellationToken>())).ReturnsAsync(Result.Success());

        var job = new BeltEvaluationJob(beltService.Object);

        Assert.DoesNotThrowAsync(() => job.Run("u1"));
        beltService.Verify(x => x.EvaluateBelt("u1", It.IsAny<CancellationToken>()), Times.Once);
        await Task.CompletedTask;
    }

    [Test]
    public void Run_WhenEvaluationFails_Throws()
    {
        var beltService = new Mock<IBeltService>();
        beltService.Setup(x => x.EvaluateBelt("u1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure(new Error("Belt.Unexpected", "boom")));

        var job = new BeltEvaluationJob(beltService.Object);

        Assert.ThrowsAsync<InvalidOperationException>(() => job.Run("u1"));
    }
}
