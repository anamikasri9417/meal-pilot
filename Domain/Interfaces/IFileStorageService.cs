namespace MealPilot.Domain.Interfaces;

public interface IFileStorageService
{
    Task<(string StoragePath, string OriginalName)> SaveAsync(Stream fileStream, string fileName);
    string GetFileUrl(string storagePath);
}
