namespace Domain.Entities;

public class JobMatch
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int JobId { get; set; }
    public int ResumeId { get; set; }
    public double MatchScore { get; set; }         // 0–100
    public string MatchedSkills { get; set; } = string.Empty;   // comma-separated
    public string MissingSkills { get; set; } = string.Empty;   // comma-separated
    public DateTime MatchedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public User User { get; set; } = null!;
    public Job Job { get; set; } = null!;
}