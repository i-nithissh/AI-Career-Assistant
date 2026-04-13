using Application.Interfaces;

namespace API.Services;

public class FileStorageService : IFileStorageService
{
    private readonly string _uploadPath;

    public FileStorageService(IWebHostEnvironment env)
    {
        // IWebHostEnvironment correctly stays in API layer
        _uploadPath = Path.Combine(env.ContentRootPath, "uploads");
        Directory.CreateDirectory(_uploadPath);
    }

    public async Task<string> SaveFileAsync(Stream fileStream, string fileName)
    {
        var uniqueName = $"{Guid.NewGuid()}_{fileName}";
        var fullPath = Path.Combine(_uploadPath, uniqueName);

        using var stream = new FileStream(fullPath, FileMode.Create);
        await fileStream.CopyToAsync(stream);

        return fullPath;
    }

    public string GetUploadPath() => _uploadPath;
}