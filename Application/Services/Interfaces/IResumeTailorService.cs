using Application.Services;

namespace Application.Services.Interfaces;

public interface IResumeTailorService
{
    Task<ResumeTailorDto> TailorResumeAsync(int resumeId, int jobId);
}