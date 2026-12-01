using TCSA.V2026.Data.Enums;
using TCSA.V2026.Data.Models;

namespace TCSA.V2026.Data.DTOs;

public class ActivityRow
{
    public int Id { get; set; }
    public ActivityType ActivityType { get; set; }
    public DateTimeOffset DateSubmitted { get; set; }
    public Level? Level { get; set; }
    public string? Title { get; set; }
    public bool IsIssue { get; set; }
    public int Xp { get; set; }
    public int RunningTotal { get; set; }
    public bool IsDuplicate { get; set; }
}
