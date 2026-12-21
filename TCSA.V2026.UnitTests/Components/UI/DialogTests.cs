using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using MudBlazor;
using MudBlazor.Services;
using TCSA.V2026.Components.UI;
using TCSA.V2026.Data.DTOs;
using TCSA.V2026.Data.Enums;
using TCSA.V2026.Data.Helpers;
using TCSA.V2026.Data.Models;
using TCSA.V2026.Data.Models.Responses;
using TCSA.V2026.Services;

namespace TCSA.V2026.UnitTests.Components.UI;

[TestFixture]
[FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
public class DialogTests : BunitContext
{
    private readonly Mock<IProjectService> _projectServiceMock = new();
    private readonly Mock<ICommunityService> _communityServiceMock = new();
    private readonly Mock<IGalleryService> _galleryServiceMock = new();

    private const string TestUserId = "test-user-id";
    private const int TestProjectId = 1;

    private readonly ApplicationUser _testUser = new()
    {
        Id = TestUserId,
        DashboardProjects = [new DashboardProject
        {
            ProjectId = TestProjectId,
            GithubUrl = "https://github.com/TheCSharpAcademy/CodeReviews/pull/1"
        }]
    };

    [SetUp]
    public void SetUp()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;

        var mockConfig = new Mock<IConfiguration>();
        mockConfig.Setup(c => c["LinkProvider:DiscordLink"]).Returns("https://discord.gg/test");

        ServiceProviderAccessor.ServiceProvider = new ServiceCollection()
            .AddSingleton(mockConfig.Object)
            .BuildServiceProvider();

        Services.AddSingleton(_projectServiceMock.Object);
        Services.AddSingleton(_communityServiceMock.Object);
        Services.AddSingleton(_galleryServiceMock.Object);
        Services.AddMudServices();
    }

    private async Task<IRenderedComponent<MudDialogProvider>> ShowDialog<TDialog>(
        DialogParameters<TDialog> parameters) where TDialog : ComponentBase
    {
        var providerCut = Render<MudDialogProvider>();
        var dialogService = Services.GetRequiredService<IDialogService>();

        await providerCut.InvokeAsync(() =>
            dialogService.ShowAsync<TDialog>(string.Empty, parameters));

        return providerCut;
    }

    [Test]
    public async Task UnsubmittedDashboardTaskShowsSubmitIcon()
    {
        var task = new DashboardTaskDisplay
        {
            Id = TestProjectId + 1,
            Title = "Math Game",
            Area = Area.Console,
            Status = Data.DTOs.TaskStatus.NotCompleted
        };

        var dialog = await ShowDialog(new DialogParameters<TCSADashboardAreaDialog>
        {
            { x => x.Tasks, new[] { task } },
            { x => x.User, _testUser }
        });

        var submit = dialog.Find("button[aria-label='Submit']");
        Assert.That(submit.TextContent.Trim(), Is.Empty);
        Assert.That(submit.QuerySelector("svg"), Is.Not.Null);
        Assert.That(dialog.Find(".mud-card").TextContent, Does.Not.Contain("Pending"));
    }

    [TestCase(true, false, true)]
    [TestCase(false, false, false)]
    [TestCase(true, true, true)]
    public async Task DashboardTaskShowsCurrentReviewStatusAndPullRequest(bool requested, bool completed, bool hasPr)
    {
        var project = _testUser.DashboardProjects.Single();
        project.IsCompleted = completed;
        project.IsPendingReview = !completed;
        project.DateRequestedChange = requested ? DateTimeOffset.UtcNow : default;

        if (!hasPr)
        {
            project.GithubUrl = "https://github.com/example/repository";
        }

        var task = new DashboardTaskDisplay
        {
            Id = TestProjectId,
            Title = "Math Game",
            Area = Area.Console,
            Status = completed ? Data.DTOs.TaskStatus.Completed : Data.DTOs.TaskStatus.PendingReview
        };
        var dialog = await ShowDialog(new DialogParameters<TCSADashboardAreaDialog>
        {
            { x => x.Tasks, new[] { task } },
            { x => x.User, _testUser }
        });

        var card = dialog.Find(".mud-card");
        var showChanges = requested && !completed;
        var color = showChanges ? "var(--mud-palette-error)" : completed ? "green" : "orange";
        Assert.That(card.GetAttribute("style"), Does.Contain(color));
        Assert.That(card.TextContent.Contains("Changes requested"), Is.EqualTo(showChanges));
        Assert.That(card.TextContent.Contains("Pending"), Is.EqualTo(!requested && !completed));
        var iconActions = dialog.FindAll("button[aria-label], a[aria-label]");
        Assert.That(iconActions.Select(action => action.TextContent.Trim()), Is.All.Empty);
        Assert.That(dialog.Find("button[aria-label='Cancel']").TextContent.Trim(), Is.Empty);

        var pullRequest = card.QuerySelector("a[aria-label='Open pull request']");
        Assert.That(pullRequest?.GetAttribute("href"), Is.EqualTo(hasPr ? project.GithubUrl : null));
        Assert.That(card.QuerySelector("button[aria-label='View project']"), Is.Not.Null);
        Assert.That(card.QuerySelector("button[aria-label='Update']") != null, Is.EqualTo(!completed));

        if (showChanges)
        {
            Assert.That(card.InnerHtml.IndexOf("Changes requested", StringComparison.Ordinal),
                Is.LessThan(card.InnerHtml.IndexOf("aria-label=\"Update\"", StringComparison.Ordinal)));
        }
    }

    [Test]
    public async Task SubmitIssueDialog_SubmitButton_WhenClickedTwiceWhileProcessing_CallsCreateIssueOnce()
    {
        // Arrange
        var tcs = new TaskCompletionSource<Result>();

        _communityServiceMock
            .Setup(s => s.CreateIssue(It.IsAny<IssueType>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CommunityProject>()))
            .Returns(tcs.Task);

        var parameters = new DialogParameters<TCSASubmitIssueDialog>();
        var providerCut = await ShowDialog(parameters);

        // Act
        providerCut.FindAll("button").Single(b => b.TextContent.Contains("Submit")).Click();
        providerCut.FindAll("button").Single(b => b.TextContent.Contains("Submit")).Click();

        tcs.SetResult(Result.Success());
        await providerCut.InvokeAsync(() => { });

        // Assert
        _communityServiceMock.Verify(
            s => s.CreateIssue(It.IsAny<IssueType>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CommunityProject>()),
            Times.Once);
    }

    [Test]
    public async Task SubmitIssueDialog_SubmitButton_WhileProcessing_IsDisabled()
    {
        // Arrange
        var tcs = new TaskCompletionSource<Result>();

        _communityServiceMock
            .Setup(s => s.CreateIssue(It.IsAny<IssueType>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CommunityProject>()))
            .Returns(tcs.Task);

        var parameters = new DialogParameters<TCSASubmitIssueDialog>();
        var providerCut = await ShowDialog(parameters);

        // Act
        providerCut.FindAll("button").Single(b => b.TextContent.Contains("Submit")).Click();

        // Assert
        var submitButton = providerCut.FindAll("button").Single(b => b.TextContent.Contains("Submit"));
        Assert.That(submitButton.HasAttribute("disabled"), Is.True);
    }

    [Test]
    public async Task SubmitIssueToReviewDialog_SubmitButton_WhenClickedTwiceWhileProcessing_CallsSubmitIssueToReviewOnce()
    {
        // Arrange
        var tcs = new TaskCompletionSource<Result>();

        _communityServiceMock
            .Setup(s => s.SubmitIssueToReview(TestProjectId, It.IsAny<string>()))
            .Returns(tcs.Task);

        var parameters = new DialogParameters<TCSASubmitIssueToReviewDialog>();
        parameters.Add(x => x.ProjectId, TestProjectId);
        parameters.Add(x => x.CommunityProject, CommunityProject.TCSA);
        parameters.Add(x => x.CurrentGithubUrl, "https://github.com/the-csharp-academy/TCSA.V2026/pull/1");
        var providerCut = await ShowDialog(parameters);

        // Act
        providerCut.FindAll("button").Single(b => b.TextContent.Contains("Submit")).Click();
        providerCut.FindAll("button").Single(b => b.TextContent.Contains("Submit")).Click();

        tcs.SetResult(Result.Success());
        await providerCut.InvokeAsync(() => { });

        // Assert
        _communityServiceMock.Verify(
            s => s.SubmitIssueToReview(TestProjectId, It.IsAny<string>()),
            Times.Once);
    }

    [Test]
    public async Task SubmitIssueToReviewDialog_SubmitButton_WhileProcessing_IsDisabled()
    {
        // Arrange
        var tcs = new TaskCompletionSource<Result>();

        _communityServiceMock
            .Setup(s => s.SubmitIssueToReview(TestProjectId, It.IsAny<string>()))
            .Returns(tcs.Task);

        var parameters = new DialogParameters<TCSASubmitIssueToReviewDialog>();
        parameters.Add(x => x.ProjectId, TestProjectId);
        parameters.Add(x => x.CommunityProject, CommunityProject.TCSA);
        parameters.Add(x => x.CurrentGithubUrl, "https://github.com/the-csharp-academy/TCSA.V2026/pull/1");
        var providerCut = await ShowDialog(parameters);

        // Act
        providerCut.FindAll("button").Single(b => b.TextContent.Contains("Submit")).Click();

        // Assert
        var submitButton = providerCut.FindAll("button").Single(b => b.TextContent.Contains("Submit"));
        Assert.That(submitButton.HasAttribute("disabled"), Is.True);
    }

    [Test]
    public async Task SubmitIssueDialog_ProjectDropdown_ExcludesAcademyV2AndPointOfSale()
    {
        // Arrange
        var providerCut = await ShowDialog(new DialogParameters<TCSASubmitIssueDialog>());

        // Act
        var options = providerCut.FindComponents<MudSelectItem<CommunityProject>>()
            .Select(item => item.Instance.Value)
            .ToList();

        // Assert
        Assert.That(options, Does.Contain(CommunityProject.TCSA));
        Assert.That(options, Does.Contain(CommunityProject.KnowTheCity));
        Assert.That(options, Does.Not.Contain(CommunityProject.AcademyV2));
        Assert.That(options, Does.Not.Contain(CommunityProject.PointOfSale));
    }

    private async Task<IRenderedComponent<MudDialogProvider>> ShowShowcaseDialog()
    {
        var testProjects = new List<ShowcaseProjectInfo>
        {
            new() { Id = TestProjectId, Title = "Test Project" }
        };

        var parameters = new DialogParameters<TCSASubmitShowcaseProjectDialog>();
        parameters.Add(x => x.CurrentUser, _testUser);
        parameters.Add(x => x.Projects, testProjects);

        var providerCut = await ShowDialog(parameters);

        var mudSelect = providerCut.FindComponent<MudSelect<int>>();
        await providerCut.InvokeAsync(() => mudSelect.Instance.ValueChanged.InvokeAsync(TestProjectId));

        providerCut.FindAll("input").Last().Change("https://github.com/test/repo");

        return providerCut;
    }

    [Test]
    public async Task SubmitShowcaseProjectDialog_SubmitButton_WhenClickedTwiceWhileProcessing_CallsAddItemOnce()
    {
        // Arrange
        var tcs = new TaskCompletionSource<Result>();

        _galleryServiceMock
            .Setup(s => s.AddItem(It.IsAny<ShowcaseItemDTO>()))
            .Returns(tcs.Task);

        var providerCut = await ShowShowcaseDialog();

        // Act
        providerCut.FindAll("button").Single(b => b.TextContent.Contains("Submit")).Click();
        providerCut.FindAll("button").Single(b => b.TextContent.Contains("Submit")).Click();

        tcs.SetResult(Result.Success());
        await providerCut.InvokeAsync(() => { });

        // Assert
        _galleryServiceMock.Verify(s => s.AddItem(It.IsAny<ShowcaseItemDTO>()), Times.Once);
    }

    [Test]
    public async Task SubmitShowcaseProjectDialog_SubmitButton_WhileProcessing_IsDisabled()
    {
        // Arrange
        var tcs = new TaskCompletionSource<Result>();

        _galleryServiceMock
            .Setup(s => s.AddItem(It.IsAny<ShowcaseItemDTO>()))
            .Returns(tcs.Task);

        var providerCut = await ShowShowcaseDialog();

        // Act
        providerCut.FindAll("button").Single(b => b.TextContent.Contains("Submit")).Click();

        // Assert
        var submitButton = providerCut.FindAll("button").Single(b => b.TextContent.Contains("Submit"));
        Assert.That(submitButton.HasAttribute("disabled"), Is.True);
    }

    private async Task<IRenderedComponent<MudDialogProvider>> ShowSubmitProjectDialog(bool isUpdate)
    {
        var parameters = new DialogParameters<TCSASubmitProjectDialog>();
        parameters.Add(x => x.ProjectId, (int)ArticleName.Portfolio);
        parameters.Add(x => x.IsUpdate, isUpdate);
        parameters.Add(x => x.User, _testUser);

        return await ShowDialog(parameters);
    }

    [Test]
    public async Task SubmitProjectDialog_SubmitButton_WhenClickedTwiceWhileProcessing_CallsCreateDashboardProjectOnce()
    {
        // Arrange
        var tcs = new TaskCompletionSource<Result>();

        _projectServiceMock
            .Setup(s => s.CreateDashboardProject(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>()))
            .Returns(tcs.Task);

        var providerCut = await ShowSubmitProjectDialog(isUpdate: false);

        // Act
        providerCut.FindAll("button").Single(b => b.TextContent.Contains("Submit")).Click();
        providerCut.FindAll("button").Single(b => b.TextContent.Contains("Submit")).Click();

        tcs.SetResult(Result.Success());
        await providerCut.InvokeAsync(() => { });

        // Assert
        _projectServiceMock.Verify(
            s => s.CreateDashboardProject(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>()),
            Times.Once);
    }

    [Test]
    public async Task SubmitProjectDialog_SubmitButton_WhileProcessing_IsDisabled()
    {
        // Arrange
        var tcs = new TaskCompletionSource<Result>();

        _projectServiceMock
            .Setup(s => s.CreateDashboardProject(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>()))
            .Returns(tcs.Task);

        var providerCut = await ShowSubmitProjectDialog(isUpdate: false);

        // Act
        providerCut.FindAll("button").Single(b => b.TextContent.Contains("Submit")).Click();

        // Assert
        var submitButton = providerCut.FindAll("button").Single(b => b.TextContent.Contains("Submit"));
        Assert.That(submitButton.HasAttribute("disabled"), Is.True);
    }

    [Test]
    public async Task SubmitProjectDialog_WhenIsUpdateTrue_CallsUpdateDashboardProjectUrlNotCreate()
    {
        // Arrange
        var tcs = new TaskCompletionSource<Result>();

        _projectServiceMock
            .Setup(s => s.UpdateDashboardProjectUrl(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>()))
            .Returns(tcs.Task);

        var providerCut = await ShowSubmitProjectDialog(isUpdate: true);

        // Act
        providerCut.FindAll("button").Single(b => b.TextContent.Contains("Submit")).Click();

        tcs.SetResult(Result.Success());
        await providerCut.InvokeAsync(() => { });

        // Assert
        _projectServiceMock.Verify(
            s => s.UpdateDashboardProjectUrl(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>()),
            Times.Once);
        _projectServiceMock.Verify(
            s => s.CreateDashboardProject(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>()),
            Times.Never);
    }

    [Test]
    public async Task SubmitProjectDialog_FreestyleProject_FreshSubmit_StartsWithBlankUrl_EvenWithArchivedRow()
    {
        // Arrange
        var freestyleUser = new ApplicationUser
        {
            Id = TestUserId,
            DashboardProjects = [new DashboardProject
            {
                ProjectId = (int)ArticleName.FreestyleProject,
                IsCompleted = true,
                IsArchived = true,
                GithubUrl = "https://github.com/TheCSharpAcademy/CodeReviews/OldFreestyle"
            }]
        };

        var parameters = new DialogParameters<TCSASubmitProjectDialog>();
        parameters.Add(x => x.ProjectId, (int)ArticleName.FreestyleProject);
        parameters.Add(x => x.IsUpdate, false);
        parameters.Add(x => x.User, freestyleUser);

        var providerCut = await ShowDialog(parameters);

        // Assert
        var input = providerCut.Find("input");
        Assert.That(input.GetAttribute("value"), Is.Empty);
    }

    [Test]
    public async Task SubmitProjectDialog_FreestyleProject_Update_PrefillsFromActiveRowNotArchivedRow()
    {
        // Arrange
        var freestyleUser = new ApplicationUser
        {
            Id = TestUserId,
            DashboardProjects =
            [
                new DashboardProject
                {
                    ProjectId = (int)ArticleName.FreestyleProject,
                    IsCompleted = true,
                    IsArchived = true,
                    GithubUrl = "https://github.com/TheCSharpAcademy/CodeReviews/OldFreestyle"
                },
                new DashboardProject
                {
                    ProjectId = (int)ArticleName.FreestyleProject,
                    IsPendingReview = true,
                    IsArchived = false,
                    GithubUrl = "https://github.com/TheCSharpAcademy/CodeReviews/CurrentFreestyle"
                }
            ]
        };

        var parameters = new DialogParameters<TCSASubmitProjectDialog>();
        parameters.Add(x => x.ProjectId, (int)ArticleName.FreestyleProject);
        parameters.Add(x => x.IsUpdate, true);
        parameters.Add(x => x.User, freestyleUser);

        var providerCut = await ShowDialog(parameters);

        // Assert
        var input = providerCut.Find("input");
        Assert.That(input.GetAttribute("value"), Is.EqualTo("https://github.com/TheCSharpAcademy/CodeReviews/CurrentFreestyle"));
    }
}
