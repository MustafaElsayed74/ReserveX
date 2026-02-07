using TravelPlatform.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace TravelPlatform.Infrastructure.Services;

/// <summary>
/// Local file storage for development. Replace with S3/Azure Blob in production.
/// </summary>
public class LocalFileStorageService : IFileStorageService
{
    private readonly string _basePath;
    private readonly ILogger<LocalFileStorageService> _logger;

    public LocalFileStorageService(ILogger<LocalFileStorageService> logger)
    {
        _logger = logger;
        _basePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
        Directory.CreateDirectory(_basePath);
    }

    public async Task<string> UploadAsync(Stream fileStream, string fileName, string folder)
    {
        var folderPath = Path.Combine(_basePath, folder);
        Directory.CreateDirectory(folderPath);

        var uniqueName = $"{Guid.NewGuid()}_{fileName}";
        var filePath = Path.Combine(folderPath, uniqueName);

        using var outputStream = new FileStream(filePath, FileMode.Create);
        await fileStream.CopyToAsync(outputStream);

        var relativePath = Path.Combine("uploads", folder, uniqueName).Replace("\\", "/");
        _logger.LogInformation("📁 File uploaded: {Path}", relativePath);
        return relativePath;
    }

    public Task DeleteAsync(string fileUrl)
    {
        var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", fileUrl.Replace("/", Path.DirectorySeparatorChar.ToString()));
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
            _logger.LogInformation("📁 File deleted: {Path}", fileUrl);
        }
        return Task.CompletedTask;
    }

    public string GetPublicUrl(string relativePath)
    {
        return $"/{relativePath}";
    }
}
