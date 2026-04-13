using Application.DTOs;
using Application.Services.Interfaces;
using Domain.Interfaces;

namespace Application.Services;

public class ResumeTailorDto
{
    public string JobTitle { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public List<string> MatchedSkills { get; set; } = new();
    public List<string> MissingSkills { get; set; } = new();
    public List<string> Suggestions { get; set; } = new();
    public string TailoredSummary { get; set; } = string.Empty;
    public List<string> KeywordsToAdd { get; set; } = new();
}

public class ResumeTailorService : IResumeTailorService
{
    private readonly IResumeRepository _resumeRepo;
    private readonly IJobRepository _jobRepo;

    public ResumeTailorService(IResumeRepository resumeRepo, IJobRepository jobRepo)
    {
        _resumeRepo = resumeRepo;
        _jobRepo = jobRepo;
    }

    public async Task<ResumeTailorDto> TailorResumeAsync(int resumeId, int jobId)
    {
        var resume = await _resumeRepo.GetByIdAsync(resumeId)
            ?? throw new Exception("Resume not found");

        var job = await _jobRepo.GetByIdAsync(jobId)
            ?? throw new Exception("Job not found");

        var userSkills = resume.ExtractedSkills
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(s => s.Trim().ToLower())
            .ToHashSet();

        var requiredSkills = job.SkillsRequired
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(s => s.Trim().ToLower())
            .ToList();

        var matched = requiredSkills.Where(s => userSkills.Contains(s)).ToList();
        var missing = requiredSkills.Where(s => !userSkills.Contains(s)).ToList();

        return new ResumeTailorDto
        {
            JobTitle = job.Title,
            Company = job.Company,
            MatchedSkills = matched,
            MissingSkills = missing,
            Suggestions = GenerateSuggestions(missing, job.Title),
            TailoredSummary = GenerateSummary(resume.ExtractedSkills, job.Title, matched),
            KeywordsToAdd = GenerateKeywords(missing, job.Description)
        };
    }

    // ─── Private Helpers ────────────────────────────────────────────────────

    private static List<string> GenerateSuggestions(List<string> missingSkills, string jobTitle)
    {
        var suggestions = new List<string>();

        foreach (var skill in missingSkills)
        {
            suggestions.Add($"Add '{skill}' to your resume — it is required for {jobTitle}.");
        }

        if (missingSkills.Count == 0)
            suggestions.Add("Your resume is a strong match! No major skills are missing.");

        if (missingSkills.Count > 3)
            suggestions.Add("Consider taking online courses to bridge the skill gap quickly.");

        return suggestions;
    }

    private static string GenerateSummary(string extractedSkills, string jobTitle, List<string> matched)
    {
        var topSkills = matched.Take(5).ToList();
        var skillStr = topSkills.Any()
            ? string.Join(", ", topSkills)
            : extractedSkills.Split(',').Take(3).Select(s => s.Trim()).Aggregate((a, b) => $"{a}, {b}");

        return $"Results-driven professional with hands-on experience in {skillStr}. " +
               $"Seeking a {jobTitle} role to apply technical expertise and deliver impactful solutions.";
    }

    private static List<string> GenerateKeywords(List<string> missingSkills, string jobDescription)
    {
        // Pull keywords from job description that are missing in resume
        var descWords = jobDescription
            .ToLower()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Where(w => w.Length > 4)
            .Distinct()
            .ToList();

        var keywords = missingSkills.ToList();

        // Add relevant words from job description not already in keywords
        foreach (var word in descWords)
        {
            if (!keywords.Contains(word) && keywords.Count < 10)
                keywords.Add(word);
        }

        return keywords;
    }
}