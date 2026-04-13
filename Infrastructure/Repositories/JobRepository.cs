using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class JobRepository : IJobRepository
{
    private readonly AppDbContext _db;
    public JobRepository(AppDbContext db) => _db = db;

    public async Task<Job?> GetByIdAsync(int id) => await _db.Jobs.FindAsync(id);
    public async Task<IEnumerable<Job>> GetAllAsync() => await _db.Jobs.ToListAsync();

    public async Task<Job> AddAsync(Job job)
    {
        _db.Jobs.Add(job);
        await _db.SaveChangesAsync();
        return job;
    }

    public async Task UpdateAsync(Job job)
    {
        _db.Jobs.Update(job);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var job = await _db.Jobs.FindAsync(id);
        if (job != null) { _db.Jobs.Remove(job); await _db.SaveChangesAsync(); }
    }
}