using Application.DTOs;
using Application.Services.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class JobMatchingService : IMatchingService
{
    private readonly IResumeRepository _resumeRepo;
    private readonly IJobRepository _jobRepo;
    private readonly IJobMatchRepository _matchRepo;
    private readonly INotificationRepository _notifRepo;

    public JobMatchingService(
        IResumeRepository resumeRepo,
        IJobRepository jobRepo,
        IJobMatchRepository matchRepo,
        INotificationRepository notifRepo)
    {
        _resumeRepo = resumeRepo;
        _jobRepo = jobRepo;
        _matchRepo = matchRepo;
        _notifRepo = notifRepo;
    }

    public async Task<IEnumerable<JobMatchDto>> MatchJobsForResumeAsync(int userId, int resumeId)
    {
        var resume = await _resumeRepo.GetByIdAsync(resumeId)
            ?? throw new Exception("Resume not found");

        var userSkills = resume.ExtractedSkills
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(s => s.Trim().ToLower())
            .ToHashSet();

        var jobs = await _jobRepo.GetAllAsync();
        var results = new List<JobMatchDto>();

        foreach (var job in jobs)
        {
            var requiredSkills = job.SkillsRequired
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim().ToLower())
                .ToList();

            if (!requiredSkills.Any()) continue;

            var matched = requiredSkills.Where(s => userSkills.Contains(s)).ToList();
            var missing = requiredSkills.Where(s => !userSkills.Contains(s)).ToList();

            // Match Score = matched / total * 100
            double score = Math.Round((double)matched.Count / requiredSkills.Count * 100, 1);

            // Only include jobs with at least 20% match
            if (score < 20) continue;

            // Save match to DB
            await _matchRepo.AddAsync(new JobMatch
            {
                UserId = userId,
                JobId = job.Id,
                ResumeId = resumeId,
                MatchScore = score,
                MatchedSkills = string.Join(",", matched),
                MissingSkills = string.Join(",", missing)
            });

            // Create notification for good matches
            if (score >= 60)
            {
                await _notifRepo.AddAsync(new Notification
                {
                    UserId = userId,
                    Message = $"New job match! '{job.Title}' at {job.Company} — {score}% match."
                });
            }

            results.Add(new JobMatchDto
            {
                JobId = job.Id,
                JobTitle = job.Title,
                Company = job.Company,
                MatchScore = score,
                MatchedSkills = matched,
                MissingSkills = missing,
                Suggestions = GenerateSuggestions(missing)
            });
        }

        return results.OrderByDescending(r => r.MatchScore);
    }

    private static List<string> GenerateSuggestions(List<string> missingSkills)
    {
        return missingSkills.Select(s =>
            $"Consider learning '{s}' — it's required for this role.").ToList();
    }
}