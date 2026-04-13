using Application.DTOs;
using Application.Services.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class JobService : IJobService
{
    private readonly IJobRepository _repo;

    public JobService(IJobRepository repo) => _repo = repo;

    public async Task<IEnumerable<JobDto>> GetAllJobsAsync()
    {
        var jobs = await _repo.GetAllAsync();
        return jobs.Select(Map);
    }

    public async Task<JobDto?> GetJobByIdAsync(int id)
    {
        var job = await _repo.GetByIdAsync(id);
        return job == null ? null : Map(job);
    }

    public async Task<JobDto> CreateJobAsync(CreateJobDto dto)
    {
        var job = await _repo.AddAsync(new Job
        {
            Title = dto.Title,
            Company = dto.Company,
            Description = dto.Description,
            SkillsRequired = dto.SkillsRequired,
            Location = dto.Location
        });

        return Map(job);
    }

    // ─── Private Helper ──────────────────────────────────────────────────────

    private static JobDto Map(Job j) => new()
    {
        Id = j.Id,
        Title = j.Title,
        Company = j.Company,
        Description = j.Description,
        SkillsRequired = j.SkillsRequired,
        Location = j.Location
    };
}