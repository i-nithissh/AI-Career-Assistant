using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ResumeRepository : IResumeRepository
{
    private readonly AppDbContext _db;
    public ResumeRepository(AppDbContext db) => _db = db;

    public async Task<Resume?> GetByIdAsync(int id)
        => await _db.Resumes.FindAsync(id);

    public async Task<IEnumerable<Resume>> GetByUserIdAsync(int userId)
        => await _db.Resumes.Where(r => r.UserId == userId).ToListAsync();

    public async Task<Resume> AddAsync(Resume resume)
    {
        _db.Resumes.Add(resume);
        await _db.SaveChangesAsync();
        return resume;
    }

    public async Task UpdateAsync(Resume resume)
    {
        _db.Resumes.Update(resume);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var resume = await _db.Resumes.FindAsync(id);
        if (resume != null)
        {
            _db.Resumes.Remove(resume);
            await _db.SaveChangesAsync();
        }
    }
}