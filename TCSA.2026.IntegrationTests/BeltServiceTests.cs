using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using TCSA.V2026.Data.Enums;
using TCSA.V2026.Data.Models;
using TCSA.V2026.Helpers;
using TCSA.V2026.Services;
using TCSA.V2026.Services.Belts;

namespace TCSA.V2026.IntegrationTests;

[TestFixture]
public class BeltServiceTests : IntegrationTestsBase
{
    private Mock<IDiscordService> _discord;
    private Mock<ICustomEmailSender> _email;
    private BeltService _service;

    [SetUp]
    public void Setup()
    {
        BaseSetup();
        _discord = new Mock<IDiscordService>();
        _email = new Mock<ICustomEmailSender>();
        using (var context = DbContextFactory.CreateDbContext())
        {
            context.AspNetUsers.First(u => u.Id == "user1").Level = Level.White;
            context.SaveChanges();
        }

        _service = new BeltService(DbContextFactory, _discord.Object, _email.Object,
            new PeerReviewService(DbContextFactory, Mock.Of<IBadgeService>(), Mock.Of<IBeltEvaluationScheduler>()),
            NullLogger<BeltService>.Instance);
    }

    [TearDown]
    public void TearDown() => BaseTearDown();

    private void SetDiscordAlias(string userId, string alias)
    {
        using var context = DbContextFactory.CreateDbContext();
        context.AspNetUsers.First(u => u.Id == userId).DiscordAlias = alias;
        context.SaveChanges();
    }

    private (Level Level, bool Pending, int BeltActivities) GetState(string userId)
    {
        using var context = DbContextFactory.CreateDbContext();
        var user = context.AspNetUsers.First(u => u.Id == userId);
        var activities = context.UserActivity.Count(a => a.AppUserId == userId && a.ActivityType == ActivityType.NewBelt);
        return (user.Level, user.HasPendingBeltNotification, activities);
    }

    private void VerifyEmailSent(Times times) =>
        _email.Verify(e => e.SendEmailAsync(It.IsAny<string>(), "You achieved a new belt!", It.IsAny<string>()), times);

    private void VerifyDiscordBeltChanged(Times times, string? alias = null, Level? level = null) =>
        _discord.Verify(d => d.ChangeDiscordBelt(
            It.Is<string>(a => alias == null || a == alias),
            It.Is<Level>(l => level == null || l == level)), times);

    [Test]
    public async Task Apply_Automatic_Higher_UpdatesLevel()
    {
        SetDiscordAlias("user1", "alias1");

        var result = await _service.Apply("user1", Level.Green, BeltChangeSource.Automatic);

        var state = GetState("user1");
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.IsSuccess, Is.True);
            Assert.That(state.Level, Is.EqualTo(Level.Green));
            Assert.That(state.Pending, Is.True);
            Assert.That(state.BeltActivities, Is.EqualTo(1));
        }
        VerifyDiscordBeltChanged(Times.Once(), "alias1", Level.Green);
        VerifyEmailSent(Times.Once());
    }

    [Test]
    public async Task Apply_Automatic_Lower_DoesNothing()
    {
        SetDiscordAlias("user2", "alias2");

        var result = await _service.Apply("user2", Level.Green, BeltChangeSource.Automatic);

        var state = GetState("user2");
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.IsSuccess, Is.True);
            Assert.That(state.Level, Is.EqualTo(Level.Yellow));
            Assert.That(state.BeltActivities, Is.Zero);
        }
        VerifyEmailSent(Times.Never());
        VerifyDiscordBeltChanged(Times.Never());
    }

    [Test]
    public async Task Apply_Manual_Lower_LowersBelt()
    {
        SetDiscordAlias("user2", "alias2");

        var result = await _service.Apply("user2", Level.Green, BeltChangeSource.Manual);

        var state = GetState("user2");
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.IsSuccess, Is.True);
            Assert.That(state.Level, Is.EqualTo(Level.Green));
            Assert.That(state.BeltActivities, Is.EqualTo(1));
        }
        VerifyEmailSent(Times.Once());
        VerifyDiscordBeltChanged(Times.Once(), "alias2", Level.Green);
    }

    [Test]
    public async Task Apply_SameTargetTwice_SecondCallIsNoOp()
    {
        SetDiscordAlias("user1", "alias1");

        await _service.Apply("user1", Level.Green, BeltChangeSource.Automatic);
        await _service.Apply("user1", Level.Green, BeltChangeSource.Automatic);

        Assert.That(GetState("user1").BeltActivities, Is.EqualTo(1));
        VerifyEmailSent(Times.Once());
        VerifyDiscordBeltChanged(Times.Once(), "alias1", Level.Green);
    }

    [Test]
    public async Task Apply_UnknownUser_ReturnsFailure()
    {
        int activitiesBefore;
        using (var context = DbContextFactory.CreateDbContext())
            activitiesBefore = context.UserActivity.Count();

        var result = await _service.Apply("nobody", Level.Green, BeltChangeSource.Automatic);

        using var assertContext = DbContextFactory.CreateDbContext();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.IsSuccess, Is.False);
            Assert.That(assertContext.AspNetUsers.Any(u => u.Id == "nobody"), Is.False);
            Assert.That(assertContext.UserActivity.Count(), Is.EqualTo(activitiesBefore));
        }
        VerifyDiscordBeltChanged(Times.Never());
        VerifyEmailSent(Times.Never());
    }

    [Test]
    public async Task Apply_DiscordAndEmailFail_PromotionStaysCommitted()
    {
        SetDiscordAlias("user1", "alias1");
        _discord.Setup(d => d.ChangeDiscordBelt(It.IsAny<string>(), It.IsAny<Level>())).ThrowsAsync(new Exception("discord down"));
        _email.Setup(e => e.SendEmailAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).ThrowsAsync(new Exception("smtp down"));

        var result = await _service.Apply("user1", Level.Green, BeltChangeSource.Automatic);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.IsSuccess, Is.True);
            Assert.That(GetState("user1").Level, Is.EqualTo(Level.Green));
        }
        VerifyDiscordBeltChanged(Times.Once(), "alias1", Level.Green);
        VerifyEmailSent(Times.Once());
    }

    [Test]
    public async Task EvaluateBelt_JumpsToHighestQualifiedBeltWithSingleEmail()
    {
        SetDiscordAlias("user1", "alias1");
        using (var context = DbContextFactory.CreateDbContext())
        {
            foreach (var id in RoadmapHelper.GreenRequirements.Concat(RoadmapHelper.OliveGreenRequirements))
                context.DashboardProjects.Add(new DashboardProject { AppUserId = "user1", ProjectId = id, IsCompleted = true, GithubUrl = "https://github.com/x" });
            context.SaveChanges();
        }

        var result = await _service.EvaluateBelt("user1");

        var state = GetState("user1");
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.IsSuccess, Is.True);
            Assert.That(state.Level, Is.EqualTo(Level.OliveGreen));
            Assert.That(state.BeltActivities, Is.EqualTo(1));
        }
        VerifyEmailSent(Times.Once());
        VerifyDiscordBeltChanged(Times.Once(), "alias1", Level.OliveGreen);
    }

    [Test]
    public async Task EvaluateBelt_CalledTwice_DoesNotRepeatSideEffects()
    {
        SetDiscordAlias("user1", "alias1");
        using (var context = DbContextFactory.CreateDbContext())
        {
            foreach (var id in RoadmapHelper.GreenRequirements)
                context.DashboardProjects.Add(new DashboardProject { AppUserId = "user1", ProjectId = id, IsCompleted = true, GithubUrl = "https://github.com/x" });
            context.SaveChanges();
        }

        await _service.EvaluateBelt("user1");
        await _service.EvaluateBelt("user1");

        Assert.That(GetState("user1").BeltActivities, Is.EqualTo(1));
        VerifyEmailSent(Times.Once());
        VerifyDiscordBeltChanged(Times.Once(), "alias1", Level.Green);
    }

    [Test]
    public async Task EvaluateBelt_NeverLowersHigherManualBelt()
    {
        SetDiscordAlias("user2", "alias2");

        await _service.EvaluateBelt("user2");

        Assert.That(GetState("user2").Level, Is.EqualTo(Level.Yellow));
        VerifyEmailSent(Times.Never());
        VerifyDiscordBeltChanged(Times.Never());
    }

    [Test]
    public async Task EvaluateBelt_CountsArchivedReviewActivityRows()
    {
        // all requirements through Red met; Red also needs 1 issue + 2 reviews; give reviews only -> stays Orange
        SetDiscordAlias("orangeuser", "orangealias");
        using (var context = DbContextFactory.CreateDbContext())
        {
            var existing = context.DashboardProjects.Where(x => x.AppUserId == "orangeuser").Select(x => x.ProjectId).ToHashSet();
            var allRequirements = RoadmapHelper.GreenRequirements
                .Concat(RoadmapHelper.OliveGreenRequirements)
                .Concat(RoadmapHelper.YellowRequirements)
                .Concat(RoadmapHelper.OrangeRequirements)
                .Concat(RoadmapHelper.RedRequirements)
                .Distinct()
                .Where(id => !existing.Contains(id));
            foreach (var id in allRequirements)
                context.DashboardProjects.Add(new DashboardProject { AppUserId = "orangeuser", ProjectId = id, IsCompleted = true, GithubUrl = "https://github.com/x" });
            for (var i = 0; i < 2; i++)
                context.UserActivity.Add(new AppUserActivity { AppUserId = "orangeuser", ActivityType = ActivityType.CodeReviewCompleted, DateSubmitted = DateTimeOffset.UtcNow });
            context.SaveChanges();
        }

        await _service.EvaluateBelt("orangeuser");

        Assert.That(GetState("orangeuser").Level, Is.EqualTo(Level.Orange), "no closed issue yet");
        VerifyDiscordBeltChanged(Times.Never());

        using (var context = DbContextFactory.CreateDbContext())
        {
            context.Issues.Add(new CommunityIssue { AppUserId = "orangeuser", IsClosed = true, Title = "t", IconUrl = "i", GithubUrl = "https://github.com/x/y/issues/1" });
            context.SaveChanges();
        }

        await _service.EvaluateBelt("orangeuser");

        Assert.That(GetState("orangeuser").Level, Is.EqualTo(Level.Red));
        VerifyDiscordBeltChanged(Times.Once(), "orangealias", Level.Red);
    }
}
