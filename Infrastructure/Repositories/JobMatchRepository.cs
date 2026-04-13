using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class JobMatchRepository : IJobMatchRepository
{
    private readonly AppDbContext _db;
    public JobMatchRepository(AppDbContext db) => _db = db;

    public async Task<IEnumerable<JobMatch>> GetByUserIdAsync(int userId)
        => await _db.JobMatches.Include(m => m.Job)
            .Where(m => m.UserId == userId)
            .OrderByDescending(m => m.MatchScore)
            .ToListAsync();

    public async Task<JobMatch> AddAsync(JobMatch match)
    {
        _db.JobMatches.Add(match);
        await _db.SaveChangesAsync();
        return match;
    }

    public async Task DeleteByUserIdAsync(int userId)
    {
        var matches = _db.JobMatches.Where(m => m.UserId == userId);
        _db.JobMatches.RemoveRange(matches);
        await _db.SaveChangesAsync();
    }
}