namespace Application.DTOs;

public class ResumeDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string ExtractedSkills { get; set; } = string.Empty;
    public DateTime UploadedAt { get; set; }
}