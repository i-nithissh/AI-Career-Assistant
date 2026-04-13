using Domain.Entities;

namespace Domain.Interfaces;

public interface IResumeRepository
{
    Task<Resume?> GetByIdAsync(int id);
    Task<IEnumerable<Resume>> GetByUserIdAsync(int userId);
    Task<Resume> AddAsync(Resume resume);
    Task UpdateAsync(Resume resume);
    Task DeleteAsync(int id);
}