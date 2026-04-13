using Application.DTOs;
using Application.Interfaces;         // ← your own interface
using Application.Services.Interfaces;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using UglyToad.PdfPig;

namespace Application.Services;

public class ResumeParserService : IResumeService
{
    private readonly IResumeRepository _resumeRepo;
    private readonly IFileStorageService _fileStorage; // ← clean interface

    private static readonly List<string> KnownSkills = new()
    {
        "c#", ".net", "angular", "react", "vue", "typescript", "javascript",
        "python", "java", "sql", "entity framework", "rest api", "html", "css",
        "git", "azure", "aws", "docker", "kubernetes", "mongodb", "postgresql",
        "mysql", "redis", "microservices", "clean architecture", "oops",
        "linq", "asp.net", "node.js", "spring boot", "flutter", "kotlin"
    };

    public ResumeParserService(
        IResumeRepository resumeRepo,
        IFileStorageService fileStorage) // ← no IWebHostEnvironment here
    {
        _resumeRepo = resumeRepo;
        _fileStorage = fileStorage;
    }

    public async Task<ResumeDto> UploadResumeAsync(int userId, IFormFile file)
    {
        // 1. Save file via the interface (API layer handles the actual path)
        var filePath = await _fileStorage.SaveFileAsync(file.OpenReadStream(), file.FileName);

        // 2. Extract text using PdfPig
        var extractedText = ExtractTextFromPdf(filePath);

        // 3. Extract skills using keyword matching
        var extractedSkills = ExtractSkills(extractedText);

        // 4. Save to database
        var resume = new Resume
        {
            UserId = userId,
            FileName = file.FileName,
            FilePath = filePath,
            ExtractedText = extractedText,
            ExtractedSkills = string.Join(",", extractedSkills)
        };

        var saved = await _resumeRepo.AddAsync(resume);
        return MapToDto(saved);
    }

    public async Task<ResumeDto?> GetResumeAsync(int resumeId)
    {
        var resume = await _resumeRepo.GetByIdAsync(resumeId);
        return resume == null ? null : MapToDto(resume);
    }

    public async Task<IEnumerable<ResumeDto>> GetUserResumesAsync(int userId)
    {
        var resumes = await _resumeRepo.GetByUserIdAsync(userId);
        return resumes.Select(MapToDto);
    }

    // ─── Private Helpers ────────────────────────────────────────────────────

    private static string ExtractTextFromPdf(string filePath)
    {
        var text = new System.Text.StringBuilder();
        using var document = PdfDocument.Open(filePath);
        foreach (var page in document.GetPages())
            text.AppendLine(page.Text);
        return text.ToString().ToLower();
    }

    private static List<string> ExtractSkills(string text)
    {
        return KnownSkills
            .Where(skill => text.Contains(skill, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    private static ResumeDto MapToDto(Resume r) => new()
    {
        Id = r.Id,
        UserId = r.UserId,
        FileName = r.FileName,
        ExtractedSkills = r.ExtractedSkills,
        UploadedAt = r.UploadedAt
    };
}