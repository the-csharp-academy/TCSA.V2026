using TCSA.V2026.Data.DTOs;
using TCSA.V2026.Data.Enums;
using TCSA.V2026.Helpers;
using TCSA.V2026.Helpers.Constants;

namespace TCSA.V2026.UnitTests.Helpers;

[TestFixture]
public class FeedbackSubmissionValidatorTests
{
    private const string UserId = "user-1";

    private static FeedbackSubmissionDto ValidIdea() => new()
    {
        Category = FeedbackCategory.Idea,
        Description = "Please add dark mode."
    };

    private static FeedbackSubmissionDto ValidBug() => new()
    {
        Category = FeedbackCategory.Bug,
        Description = "The page crashes on load.",
        Area = FeedbackArea.Dashboard,
        Page = "/dashboard/profile"
    };

    [Test]
    public void Validate_ValidNonBug_ReturnsNull()
    {
        Assert.That(FeedbackSubmissionValidator.Validate(UserId, ValidIdea()), Is.Null);
    }

    [Test]
    public void Validate_ValidBug_ReturnsNull()
    {
        Assert.That(FeedbackSubmissionValidator.Validate(UserId, ValidBug()), Is.Null);
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public void Validate_MissingUser_ReturnsUserRequired(string? userId)
    {
        var result = FeedbackSubmissionValidator.Validate(userId!, ValidIdea());

        Assert.That(result, Is.SameAs(FeedbackErrors.UserRequired));
    }

    [Test]
    public void Validate_UndefinedCategory_ReturnsCategoryInvalid()
    {
        var submission = ValidIdea();
        submission.Category = (FeedbackCategory)999;

        Assert.That(FeedbackSubmissionValidator.Validate(UserId, submission), Is.SameAs(FeedbackErrors.CategoryInvalid));
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("    ")]
    [TestCase("  abcd  ")]
    public void Validate_DescriptionTooShort_ReturnsDescriptionLength(string? description)
    {
        var submission = ValidIdea();
        submission.Description = description;

        Assert.That(FeedbackSubmissionValidator.Validate(UserId, submission), Is.SameAs(FeedbackErrors.DescriptionLength));
    }

    [Test]
    public void Validate_DescriptionTooLong_ReturnsDescriptionLength()
    {
        var submission = ValidIdea();
        submission.Description = new string('a', FeedbackLimits.DescriptionMaxLength + 1);

        Assert.That(FeedbackSubmissionValidator.Validate(UserId, submission), Is.SameAs(FeedbackErrors.DescriptionLength));
    }

    [Test]
    public void Validate_DescriptionAtBounds_ReturnsNull()
    {
        var shortest = ValidIdea();
        shortest.Description = new string('a', FeedbackLimits.DescriptionMinLength);
        var longest = ValidIdea();
        longest.Description = new string('a', FeedbackLimits.DescriptionMaxLength);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(FeedbackSubmissionValidator.Validate(UserId, shortest), Is.Null);
            Assert.That(FeedbackSubmissionValidator.Validate(UserId, longest), Is.Null);
        }
    }

    [Test]
    public void Validate_NonBugIgnoresAreaAndPage()
    {
        var submission = ValidIdea();
        submission.Area = null;
        submission.Page = null;

        Assert.That(FeedbackSubmissionValidator.Validate(UserId, submission), Is.Null);
    }

    [Test]
    public void Validate_BugWithoutArea_ReturnsAreaRequired()
    {
        var submission = ValidBug();
        submission.Area = null;

        Assert.That(FeedbackSubmissionValidator.Validate(UserId, submission), Is.SameAs(FeedbackErrors.AreaRequired));
    }

    [Test]
    public void Validate_BugWithUndefinedArea_ReturnsAreaRequired()
    {
        var submission = ValidBug();
        submission.Area = (FeedbackArea)999;

        Assert.That(FeedbackSubmissionValidator.Validate(UserId, submission), Is.SameAs(FeedbackErrors.AreaRequired));
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public void Validate_BugWithoutPage_ReturnsPageRequired(string? page)
    {
        var submission = ValidBug();
        submission.Page = page;

        Assert.That(FeedbackSubmissionValidator.Validate(UserId, submission), Is.SameAs(FeedbackErrors.PageRequired));
    }

    [Test]
    public void Validate_BugWithTooLongPage_ReturnsPageTooLong()
    {
        var submission = ValidBug();
        submission.Page = "/" + new string('a', FeedbackLimits.PageMaxLength);

        Assert.That(FeedbackSubmissionValidator.Validate(UserId, submission), Is.SameAs(FeedbackErrors.PageTooLong));
    }

    [Test]
    public void Validate_BugPageIsMeasuredAfterNormalizing()
    {
        var submission = ValidBug();
        submission.Page = "/" + new string('a', FeedbackLimits.PageMaxLength - 1) + "?" + new string('b', 100);

        Assert.That(FeedbackSubmissionValidator.Validate(UserId, submission), Is.Null);
    }

    [Test]
    public void Validate_ReportsUserBeforeCategory()
    {
        var submission = ValidIdea();
        submission.Category = (FeedbackCategory)999;

        using (Assert.EnterMultipleScope())
        {
            Assert.That(FeedbackSubmissionValidator.Validate("", submission), Is.SameAs(FeedbackErrors.UserRequired));
            Assert.That(FeedbackSubmissionValidator.Validate(UserId, submission), Is.SameAs(FeedbackErrors.CategoryInvalid));
        }
    }
}
