using Application.DTOs;

namespace Application.Services.Interfaces;

public interface IMatchingService
{
    Task<IEnumerable<JobMatchDto>> MatchJobsForResumeAsync(int userId, int resumeId);
}