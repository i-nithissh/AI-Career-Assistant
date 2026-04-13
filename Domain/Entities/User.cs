namespace Domain.Entities;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public ICollection<Resume> Resumes { get; set; } = new List<Resume>();
    public ICollection<JobMatch> JobMatches { get; set; } = new List<JobMatch>();
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}