using Humanizer;
using TCSA.V2026.Data.DTOs;
using TCSA.V2026.Data.Enums;
using TCSA.V2026.Helpers;

namespace TCSA.V2026.Components.PublicRoadmap;

public class BeltView
{
    public Level Level { get; init; }
    public string Name { get; init; } = "";
    public string Anchor { get; init; } = "";
    public string Css { get; init; } = "";
    public string Image { get; init; } = "";
    public List<RoadmapTask> Projects { get; init; } = new();
    public List<RoadmapTask> Extras { get; init; } = new();
    public int Reviews { get; init; }
    public int Issues { get; init; }
    public int TotalReviews { get; init; }
    public int TotalIssues { get; init; }
    public BeltCopy Copy { get; init; } = new("", [], "");

    public string RequirementSummary
    {
        get
        {
            var parts = new List<string>();
            if (Projects.Count > 0) parts.Add($"{"project".ToQuantity(Projects.Count)}");
            if (Reviews > 0) parts.Add($"{"code review".ToQuantity(Reviews)}");
            if (Issues > 0) parts.Add($"{"community issue".ToQuantity(Issues)}");
            return string.Join(" · ", parts);
        }
    }
}

public static class BeltCatalog
{
    private static readonly string[] Names =
        ["Green Belt", "Olive Green Belt", "Yellow Belt", "Orange Belt", "Red Belt", "Purple Belt", "Brown Belt", "Grey Belt", "Blue Belt", "Black Belt"];

    private static readonly string[] Tokens =
        ["green", "olivegreen", "yellow", "orange", "red", "purple", "brown", "grey", "blue", "black"];

    private static readonly string[] Css =
        ["custom-color-green", "custom-color-olivegreen", "custom-color-yellow", "custom-color-orange", "custom-color-red",
         "custom-color-purple", "custom-color-brown", "custom-color-gray", "custom-color-blue", "custom-color-black"];

    private static readonly Lazy<List<BeltView>> Belts = new(Build);
    public static IReadOnlyList<BeltView> All => Belts.Value;

    private static List<BeltView> Build()
    {
        var roadmap = RoadmapHelper.GetRoadmap(Level.White, new List<int>(), 0, 0);
        var result = new List<BeltView>();
        int cumReviews = 0, cumIssues = 0;

        for (int i = 0; i < roadmap.Stages.Count; i++)
        {
            var level = (Level)(i + 2);
            var tasks = roadmap.Stages[i].Tasks;
            int reviews = tasks.Count(t => t.Name.StartsWith("Code Review"));
            int issues = tasks.Count(t => t.Name.StartsWith("Community Project Issue"));
            cumReviews += reviews;
            cumIssues += issues;

            result.Add(new BeltView
            {
                Level = level,
                Name = Names[i],
                Anchor = $"belt-{Tokens[i]}",
                Css = Css[i],
                Image = $"/img/Belts/{Tokens[i]}-belt.png",
                Projects = [.. tasks.Where(t => t.IsProject || t.IsArticle)],
                Extras = [.. tasks.Where(t => !t.IsProject && !t.IsArticle
                                          && !t.Name.StartsWith("Code Review")
                                          && !t.Name.StartsWith("Community Project Issue"))],
                Reviews = reviews,
                Issues = issues,
                TotalReviews = cumReviews,
                TotalIssues = cumIssues,
                Copy = BeltCopyCatalog.For(level)
            });
        }

        return result;
    }

    public static string Link(RoadmapTask t)
    {
        var url = RoadmapHelper.GetUrl(t);
        return string.IsNullOrEmpty(url) ? "" : "/" + url;
    }
}
