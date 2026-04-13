namespace Domain.Entities;

public class Job
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string SkillsRequired { get; set; } = string.Empty; // comma-separated
    public string Location { get; set; } = string.Empty;
    public DateTime PostedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public ICollection<JobMatch> JobMatches { get; set; } = new List<JobMatch>();
}