namespace TravelPlatform.Application.Interfaces;

public interface IFileStorageService
{
    Task<string> UploadAsync(Stream fileStream, string fileName, string folder);
    Task DeleteAsync(string fileUrl);
    string GetPublicUrl(string relativePath);
}
