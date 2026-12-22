using Bunit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using MudBlazor;
using MudBlazor.Services;
using System.Security.Claims;
using TCSA.V2026.Components.Pages.Dashboard;
using TCSA.V2026.Data.DTOs;
using TCSA.V2026.Data.Enums;
using TCSA.V2026.Data.Helpers;
using TCSA.V2026.Data.Models;
using TCSA.V2026.Data.Models.Responses;
using TCSA.V2026.Services;

using Microsoft.Extensions.Options;
using TCSA.V2026.Data.Models.Options;

namespace TCSA.V2026.UnitTests.Components.Pages.Dashboard;

[TestFixture]
[FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
public class PeerReviewsTests : BunitContext
{
    private readonly Mock<IProjectService> _projectServiceMock = new();
    private readonly Mock<IUserService> _userServiceMock = new();
    private readonly Mock<IPeerReviewService> _peerReviewServiceMock = new();
    private readonly Mock<IPeerReviewPublisher> _peerReviewPublisherMock = new();
    private readonly Mock<IBadgeService> _badgeServiceMock = new();

    private const string TestUserId = "test-user-id";
    private const int TestDashboardProjectId = 42;

    private readonly ApplicationUser _yellowBeltUser = new()
    {
        Id = TestUserId,
        Level = Level.Yellow
    };

    private readonly PeerReviewDisplay _unassignedProject = new()
    {
        DashboardProjectId = TestDashboardProjectId,
        ProjectId = 1,
        IsAssigned = false,
        Title = "Test Project",
        Name = "Student Name",
        IconUrl = "test.png",
        GithubUrl = "https://github.com/test/pr",
        ProjectSlug = "test-project"
    };

    private readonly PeerReviewDisplay _assignedProject = new()
    {
        DashboardProjectId = TestDashboardProjectId,
        ProjectId = 1,
        IsAssigned = true,
        Title = "Test Project",
        Name = "Student Name",
        IconUrl = "test.png",
        GithubUrl = "https://github.com/test/pr",
        ProjectSlug = "test-project"
    };

    [SetUp]
    public void SetUp()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;

        ServiceProviderAccessor.ServiceProvider = new ServiceCollection()
            .AddSingleton<IOptions<LinksOptions>>(Options.Create(new LinksOptions { Discord = "https://discord.gg/test" }))
            .BuildServiceProvider();

        Services.AddSingleton(_badgeServiceMock.Object);
        Services.AddSingleton(_projectServiceMock.Object);
        Services.AddSingleton(_userServiceMock.Object);
        Services.AddSingleton(_peerReviewServiceMock.Object);
        Services.AddSingleton(_peerReviewPublisherMock.Object);
        Services.AddMudServices();
    }

    private void AuthorizeAs(string userId)
    {
        var authContext = AddAuthorization();
        authContext.SetAuthorized("TEST USER");
        authContext.SetClaims(new Claim(ClaimTypes.NameIdentifier, userId));
    }

    [TestCase(true)]
    [TestCase(false)]
    public void ReviewCardOnlyShowsChipAndBorderForRequestedChanges(bool requested)
    {
        AuthorizeAs(TestUserId);
        Render<MudPopoverProvider>();
        _unassignedProject.ChangesRequested = requested;
        _userServiceMock.Setup(s => s.GetUserById(TestUserId)).ReturnsAsync(_yellowBeltUser);
        _peerReviewServiceMock.Setup(s => s.GetProjectsForPeerReview(TestUserId)).ReturnsAsync([_unassignedProject]);

        var card = Render<PeerReviews>().Find(".peer-review-card");

        Assert.That(card.QuerySelector("button[aria-label='Changes requested']"), Is.Null);
        var style = card.GetAttribute("style") ?? string.Empty;

        if (requested)
        {
            Assert.That(style, Does.Contain("border: 2px solid var(--mud-palette-error)"));
            Assert.That(card.QuerySelector(".mud-chip")?.TextContent.Trim(), Is.EqualTo("Changes requested"));
        }
        else
        {
            Assert.That(style, Does.Not.Contain("border:"));
            Assert.That(card.QuerySelector(".mud-chip"), Is.Null);
        }
    }

    [Test]
    public async Task AssignYourselfButton_WhenClickedTwiceWhileProcessing_CallsAssignUserToCodeReviewOnce()
    {
        // Arrange
        var tcs = new TaskCompletionSource<Result>();

        AuthorizeAs(TestUserId);
        Render<MudPopoverProvider>();

        _userServiceMock
            .Setup(s => s.GetUserById(TestUserId))
            .ReturnsAsync(_yellowBeltUser);

        _peerReviewServiceMock
            .Setup(s => s.GetProjectsForPeerReview(TestUserId))
            .ReturnsAsync([_unassignedProject]);

        _peerReviewServiceMock
            .Setup(s => s.AssignUserToCodeReview(TestUserId, TestDashboardProjectId))
            .Returns(tcs.Task);

        var cut = Render<PeerReviews>();

        // Act
        cut.Find("button[aria-label='Assign yourself']").Click();
        cut.Find("button[aria-label='Assign yourself']").Click();

        tcs.SetResult(Result.Success());
        await cut.InvokeAsync(() => { });

        // Assert
        _peerReviewServiceMock.Verify(
            s => s.AssignUserToCodeReview(TestUserId, TestDashboardProjectId),
            Times.Once);
    }

    [Test]
    public void AssignYourselfButton_WhileProcessing_IsDisabled()
    {
        // Arrange
        var tcs = new TaskCompletionSource<Result>();

        AuthorizeAs(TestUserId);
        Render<MudPopoverProvider>();

        _userServiceMock
            .Setup(s => s.GetUserById(TestUserId))
            .ReturnsAsync(_yellowBeltUser);

        _peerReviewServiceMock
            .Setup(s => s.GetProjectsForPeerReview(TestUserId))
            .ReturnsAsync([_unassignedProject]);

        _peerReviewServiceMock
            .Setup(s => s.AssignUserToCodeReview(TestUserId, TestDashboardProjectId))
            .Returns(tcs.Task);

        var cut = Render<PeerReviews>();

        // Act
        cut.Find("button[aria-label='Assign yourself']").Click();

        // Assert
        var assignButton = cut.Find("button[aria-label='Assign yourself']");
        Assert.That(assignButton.HasAttribute("disabled"), Is.True);
    }

    [Test]
    public async Task DropButton_WhenClickedTwiceWhileProcessing_CallsReleaseUserFromCodeReviewOnce()
    {
        // Arrange
        var tcs = new TaskCompletionSource<Result>();

        AuthorizeAs(TestUserId);
        Render<MudPopoverProvider>();

        _userServiceMock
            .Setup(s => s.GetUserById(TestUserId))
            .ReturnsAsync(_yellowBeltUser);

        _peerReviewServiceMock
            .Setup(s => s.GetProjectsForPeerReview(TestUserId))
            .ReturnsAsync([_assignedProject]);

        _peerReviewServiceMock
            .Setup(s => s.ReleaseUserFromCodeReview(TestUserId, TestDashboardProjectId))
            .Returns(tcs.Task);

        var cut = Render<PeerReviews>();

        // Act
        cut.Find("button[aria-label='Drop']").Click();
        cut.Find("button[aria-label='Drop']").Click();

        tcs.SetResult(Result.Success());
        await cut.InvokeAsync(() => { });

        // Assert
        _peerReviewServiceMock.Verify(
            s => s.ReleaseUserFromCodeReview(TestUserId, TestDashboardProjectId),
            Times.Once);
    }

    [Test]
    public void DropButton_WhileProcessing_IsDisabled()
    {
        // Arrange
        var tcs = new TaskCompletionSource<Result>();

        AuthorizeAs(TestUserId);
        Render<MudPopoverProvider>();

        _userServiceMock
            .Setup(s => s.GetUserById(TestUserId))
            .ReturnsAsync(_yellowBeltUser);

        _peerReviewServiceMock
            .Setup(s => s.GetProjectsForPeerReview(TestUserId))
            .ReturnsAsync([_assignedProject]);

        _peerReviewServiceMock
            .Setup(s => s.ReleaseUserFromCodeReview(TestUserId, TestDashboardProjectId))
            .Returns(tcs.Task);

        var cut = Render<PeerReviews>();

        // Act
        cut.Find("button[aria-label='Drop']").Click();

        // Assert
        var dropButton = cut.Find("button[aria-label='Drop']");
        Assert.That(dropButton.HasAttribute("disabled"), Is.True);
    }

    [Test]
    public void ChangesRequestedRefreshesAssignedReviewWithoutApproving()
    {
        AuthorizeAs(TestUserId);
        Render<MudPopoverProvider>();
        _userServiceMock.Setup(s => s.GetUserById(TestUserId)).ReturnsAsync(_yellowBeltUser);
        var updated = new PeerReviewDisplay
        {
            DashboardProjectId = TestDashboardProjectId,
            IsAssigned = true,
            ChangesRequested = true,
            GithubUrl = _assignedProject.GithubUrl,
            Title = _assignedProject.Title
        };

        _peerReviewServiceMock.SetupSequence(s => s.GetProjectsForPeerReview(TestUserId))
            .ReturnsAsync(new List<PeerReviewDisplay> { _assignedProject })
            .ReturnsAsync(new List<PeerReviewDisplay> { updated });
        _peerReviewServiceMock.Setup(s => s.MarkChangesRequested(TestUserId, TestDashboardProjectId))
            .ReturnsAsync(Result.Success());

        var cut = Render<PeerReviews>();
        cut.Find("button[aria-label='Changes requested']").Click();

        Assert.That(cut.Find(".peer-review-card .mud-chip").TextContent.Trim(), Is.EqualTo("Changes requested"));
        Assert.That(cut.FindAll("button[aria-label='Changes requested']"), Is.Empty);
        Assert.That(cut.FindAll("button[aria-label='Approve']"), Has.Count.EqualTo(1));
        _peerReviewServiceMock.Verify(s => s.MarkChangesRequested(TestUserId, TestDashboardProjectId), Times.Once);
        _peerReviewServiceMock.Verify(s => s.MarkCodeReviewAsCompleted(TestUserId, TestDashboardProjectId), Times.Never);
    }

    [Test]
    public async Task ApproveButton_WhenClickedTwiceWhileProcessing_CallsMarkCodeReviewAsCompletedOnce()
    {
        // Arrange
        var tcs = new TaskCompletionSource<Result>();

        AuthorizeAs(TestUserId);
        Render<MudPopoverProvider>();

        _userServiceMock
            .Setup(s => s.GetUserById(TestUserId))
            .ReturnsAsync(_yellowBeltUser);

        _peerReviewServiceMock
            .Setup(s => s.GetProjectsForPeerReview(TestUserId))
            .ReturnsAsync([_assignedProject]);

        _peerReviewServiceMock
            .Setup(s => s.MarkCodeReviewAsCompleted(TestUserId, TestDashboardProjectId))
            .Returns(tcs.Task);

        var cut = Render<PeerReviews>();

        // Act
        cut.Find("button[aria-label='Approve']").Click();
        cut.Find("button[aria-label='Approve']").Click();

        tcs.SetResult(Result.Success());
        await cut.InvokeAsync(() => { });

        // Assert
        _peerReviewServiceMock.Verify(
            s => s.MarkCodeReviewAsCompleted(TestUserId, TestDashboardProjectId),
            Times.Once);
    }

    [Test]
    public void ApproveButton_WhileProcessing_IsDisabled()
    {
        // Arrange
        var tcs = new TaskCompletionSource<Result>();

        AuthorizeAs(TestUserId);
        Render<MudPopoverProvider>();

        _userServiceMock
            .Setup(s => s.GetUserById(TestUserId))
            .ReturnsAsync(_yellowBeltUser);

        _peerReviewServiceMock
            .Setup(s => s.GetProjectsForPeerReview(TestUserId))
            .ReturnsAsync([_assignedProject]);

        _peerReviewServiceMock
            .Setup(s => s.MarkCodeReviewAsCompleted(TestUserId, TestDashboardProjectId))
            .Returns(tcs.Task);

        var cut = Render<PeerReviews>();

        // Act
        cut.Find("button[aria-label='Approve']").Click();

        // Assert
        var approveButton = cut.Find("button[aria-label='Approve']");
        Assert.That(approveButton.HasAttribute("disabled"), Is.True);
    }
}
