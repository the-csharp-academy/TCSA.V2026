using Microsoft.EntityFrameworkCore;
using TCSA.V2026.Data.Curriculum;
using TCSA.V2026.Data.Models;

namespace TCSA.V2026.Data;

public static class CurriculumReferenceSync
{
    public static async Task SyncAsync(ApplicationDbContext context, CancellationToken cancellationToken = default)
    {
        var catalog = ProjectHelper.GetProjects().Cast<Article>()
            .Concat(ArticleHelper.GetArticles())
            .Concat(CourseHelper.GetCourses().SelectMany(c => c.Articles))
            .ToDictionary(a => a.Id);

        var existing = await context.CurriculumReferences.ToDictionaryAsync(r => r.Id, cancellationToken);

        foreach (var item in catalog.Values)
        {
            if (existing.TryGetValue(item.Id, out var reference))
            {
                reference.Title = item.Title;
                reference.ExperiencePoints = item.ExperiencePoints;
            }
            else
            {
                context.CurriculumReferences.Add(new CurriculumReference
                {
                    Id = item.Id,
                    Title = item.Title,
                    ExperiencePoints = item.ExperiencePoints
                });
            }
        }

        await context.SaveChangesAsync(cancellationToken);
    }
}
