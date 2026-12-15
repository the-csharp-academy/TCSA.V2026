using System.Reflection;
using TCSA.V2026.Data.DTOs;
using TCSA.V2026.Data.Models;
using TCSA.V2026.Helpers;
using TCSA.V2026.Helpers.Constants;

namespace TCSA.V2026.UnitTests.Helpers;

[TestFixture]
public class SurveySubmissionValidatorTests
{
    private static T WithId<T>(T question, int id) where T : SurveyQuestion
    {
        typeof(SurveyQuestion).GetProperty(nameof(SurveyQuestion.Id), BindingFlags.Public | BindingFlags.Instance)!
            .SetValue(question, id);
        return question;
    }

    private static T WithOptionIds<T>(T question, params int[] ids) where T : ChoiceQuestion
    {
        for (var i = 0; i < ids.Length; i++)
        {
            typeof(SurveyOption).GetProperty(nameof(SurveyOption.Id), BindingFlags.Public | BindingFlags.Instance)!
                .SetValue(question.Options[i], ids[i]);
        }

        return question;
    }

    private static Survey SurveyWith(params SurveyQuestion[] questions) => new() { Id = 1, Questions = [.. questions] };

    private static SurveySubmissionDto Submit(params SurveyAnswerDto[] answers) => new() { SurveyId = 1, Answers = [.. answers] };

    private static SurveyAnswerDto Rating(int questionId, int value) => new() { QuestionId = questionId, NumericValue = value };

    private static SurveyQuestion RatingQ(int id, bool required = true, int order = 0) =>
        WithId(RatingQuestion.Create($"Rating {id}", required, order), id);

    private static SurveyQuestion SingleChoiceQ(int id, bool required = true, int order = 0) =>
        WithOptionIds(WithId(SingleChoiceQuestion.Create($"Choice {id}", required, order, ["A", "B"]), id), id * 10 + 1, id * 10 + 2);

    [Test]
    public void Validate_AllRequiredQuestionsAnswered_ReturnsNull()
    {
        var survey = SurveyWith(RatingQ(1));

        Assert.That(SurveySubmissionValidator.Validate(survey, Submit(Rating(1, 4))), Is.Null);
    }

    [Test]
    public void Validate_AnswerForQuestionOutsideTheSurvey_ReturnsUnknownQuestion()
    {
        var survey = SurveyWith(RatingQ(1));

        var result = SurveySubmissionValidator.Validate(survey, Submit(Rating(1, 4), Rating(99, 3)));

        Assert.That(result, Is.SameAs(SurveyErrors.UnknownQuestion));
    }

    [Test]
    public void Validate_TwoAnswersForTheSameQuestion_ReturnsDuplicateAnswer()
    {
        var survey = SurveyWith(RatingQ(1));

        var result = SurveySubmissionValidator.Validate(survey, Submit(Rating(1, 4), Rating(1, 5)));

        Assert.That(result, Is.SameAs(SurveyErrors.DuplicateAnswer));
    }

    [Test]
    public void Validate_MissingRequiredAnswer_ReturnsRequiredAnswerMissingForThatQuestion()
    {
        var survey = SurveyWith(RatingQ(1));

        var result = SurveySubmissionValidator.Validate(survey, Submit());

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result!.Code, Is.EqualTo(SurveyErrorCodes.RequiredAnswerMissing));
            Assert.That(result.Description, Does.Contain("Rating 1"));
        }
    }

    [Test]
    public void Validate_BlankRequiredAnswer_CountsAsMissing()
    {
        var survey = SurveyWith(RatingQ(1));
        var blank = new SurveyAnswerDto { QuestionId = 1, NumericValue = null };

        var result = SurveySubmissionValidator.Validate(survey, Submit(blank));

        Assert.That(result!.Code, Is.EqualTo(SurveyErrorCodes.RequiredAnswerMissing));
    }

    [Test]
    public void Validate_MissingOptionalAnswer_ReturnsNull()
    {
        var survey = SurveyWith(RatingQ(1, required: false));

        Assert.That(SurveySubmissionValidator.Validate(survey, Submit()), Is.Null);
    }

    [TestCase(0)]
    [TestCase(SurveyLimits.MaxRating + 1)]
    public void Validate_RatingOutOfRange_ReturnsInvalidRating(int value)
    {
        var survey = SurveyWith(RatingQ(1));

        var result = SurveySubmissionValidator.Validate(survey, Submit(Rating(1, value)));

        Assert.That(result, Is.SameAs(SurveyErrors.InvalidRating));
    }

    [Test]
    public void Validate_SingleChoiceWithOwnOption_ReturnsNull()
    {
        var survey = SurveyWith(SingleChoiceQ(1));
        var answer = new SurveyAnswerDto { QuestionId = 1, OptionIds = [11] };

        Assert.That(SurveySubmissionValidator.Validate(survey, Submit(answer)), Is.Null);
    }

    [Test]
    public void Validate_SingleChoiceWithSeveralOptions_ReturnsInvalidChoiceCount()
    {
        var survey = SurveyWith(SingleChoiceQ(1));
        var answer = new SurveyAnswerDto { QuestionId = 1, OptionIds = [11, 12] };

        var result = SurveySubmissionValidator.Validate(survey, Submit(answer));

        Assert.That(result!.Code, Is.EqualTo(SurveyErrorCodes.InvalidChoiceCount));
    }

    [Test]
    public void Validate_OptionFromAnotherQuestion_ReturnsOptionNotInQuestion()
    {
        var survey = SurveyWith(SingleChoiceQ(1, order: 0), SingleChoiceQ(2, order: 1));
        var answers = new[]
        {
            new SurveyAnswerDto { QuestionId = 1, OptionIds = [21] },
            new SurveyAnswerDto { QuestionId = 2, OptionIds = [21] }
        };

        var result = SurveySubmissionValidator.Validate(survey, Submit(answers));

        Assert.That(result!.Code, Is.EqualTo(SurveyErrorCodes.OptionNotInQuestion));
    }

    [Test]
    public void Validate_ChecksQuestionsInDisplayOrder()
    {
        var survey = SurveyWith(RatingQ(1, order: 1), RatingQ(2, order: 0));

        var result = SurveySubmissionValidator.Validate(survey, Submit());

        Assert.That(result!.Description, Does.Contain("Rating 2"));
    }

    [Test]
    public void Validate_NullAnswers_TreatedAsNoAnswers()
    {
        var survey = SurveyWith(RatingQ(1, required: false));
        var submission = new SurveySubmissionDto { SurveyId = 1, Answers = null! };

        Assert.That(SurveySubmissionValidator.Validate(survey, submission), Is.Null);
    }
}
