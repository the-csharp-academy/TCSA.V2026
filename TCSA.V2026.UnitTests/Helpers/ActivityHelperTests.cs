using TCSA.V2026.Data.DTOs;
using TCSA.V2026.Data.Enums;
using TCSA.V2026.Data.Models;
using TCSA.V2026.Helpers;

namespace TCSA.V2026.UnitTests.Helpers;

[TestFixture]
public class ActivityHelperTests
{
    [Test]
    public void ToDisplay_CopiesRowValues()
    {
        var date = new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero);
        var row = new ActivityRow
        {
            Id = 42,
            ActivityType = ActivityType.ArticleRead,
            DateSubmitted = date,
            Title = "Start Here",
            Xp = 5,
            RunningTotal = 126,
            IsDuplicate = true
        };

        var actual = ActivityHelper.ToDisplay(row);

        Assert.That(actual.ActivityId, Is.EqualTo(42));
        Assert.That(actual.ActivityType, Is.EqualTo(ActivityType.ArticleRead));
        Assert.That(actual.Date, Is.EqualTo(date));
        Assert.That(actual.ExperiencePoints, Is.EqualTo(5));
        Assert.That(actual.CurrentExperiencePoints, Is.EqualTo(126));
        Assert.That(actual.IsDuplicate, Is.True);
    }

    [TestCase(ActivityType.ArticleRead, false, "You read the article <b>T</b>")]
    [TestCase(ActivityType.ProjectSubmitted, false, "You submitted the project <b>T</b> for review.")]
    [TestCase(ActivityType.ProjectCompleted, false, "You completed the project <b>T</b>.")]
    [TestCase(ActivityType.ProjectCompleted, true, "You completed the issue <b>T</b>.")]
    [TestCase(ActivityType.IssueSubmitted, true, "You submitted the issue <b>T</b>.")]
    [TestCase(ActivityType.ChallengeCompleted, false, "You completed the challenge <b>T</b>.")]
    [TestCase(ActivityType.CodeReviewCompleted, false, "You completed a <b>T review.</b>")]
    public void ToDisplay_BuildsDescriptionForType(ActivityType type, bool isIssue, string expected)
    {
        var row = new ActivityRow { ActivityType = type, Title = "T", IsIssue = isIssue };

        Assert.That(ActivityHelper.ToDisplay(row).Description, Is.EqualTo(expected));
    }

    [Test]
    public void ToDisplay_NewBelt_UsesStoredLevel()
    {
        var row = new ActivityRow { ActivityType = ActivityType.NewBelt, Level = Level.Green };

        Assert.That(ActivityHelper.ToDisplay(row).Description, Is.EqualTo("You achieved Green belt!"));
    }

    [Test]
    public void ToDisplay_NewBeltWithoutLevel_UsesGenericText()
    {
        var row = new ActivityRow { ActivityType = ActivityType.NewBelt, Level = null };

        Assert.That(ActivityHelper.ToDisplay(row).Description, Is.EqualTo("You achieved a new belt!"));
    }
}
