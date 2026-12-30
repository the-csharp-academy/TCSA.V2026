using TCSA.V2026.Data.Curriculum;

namespace TCSA.V2026.UnitTests.Services;

public class CourseAccessTests
{
    [Test]
    public void PublicCatalogIncludesAllScalabilityChaptersInOrder()
    {
        var course = CourseHelper.GetCourses().Single(c => c.Id == 12);

        Assert.That(course.Title, Is.EqualTo("Introduction to Scalability"));
        Assert.That(course.Articles.Select(a => a.CourseDisplayId), Is.EqualTo(Enumerable.Range(1, 15)));
        Assert.That(course.Articles.Select(a => a.CourseId), Is.All.EqualTo(course.Id));
    }

    [Test]
    public void ScalabilityChapterIdsAreUniqueAcrossPublicCourses()
    {
        var courses = CourseHelper.GetCourses();
        var ids = courses.Single(c => c.Id == 12).Articles.Select(a => a.Id).ToList();
        var otherIds = courses.Where(c => c.Id != 12).SelectMany(c => c.Articles).Select(a => a.Id);

        Assert.That(ids, Is.Unique);
        Assert.That(ids.Intersect(otherIds), Is.Empty);
    }
}
