using Domain.Entities;

namespace Domain.Interfaces;

public interface IJobMatchRepository
{
    Task<IEnumerable<JobMatch>> GetByUserIdAsync(int userId);
    Task<JobMatch> AddAsync(JobMatch match);
    Task DeleteByUserIdAsync(int userId);
}