using Application.DTOs;
using Microsoft.AspNetCore.Http;

namespace Application.Services.Interfaces;

public interface IResumeService
{
    Task<ResumeDto> UploadResumeAsync(int userId, IFormFile file);
    Task<ResumeDto?> GetResumeAsync(int resumeId);
    Task<IEnumerable<ResumeDto>> GetUserResumesAsync(int userId);
}