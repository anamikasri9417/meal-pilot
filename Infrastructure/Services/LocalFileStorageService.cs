using MealPilot.Domain.Interfaces;

namespace MealPilot.Infrastructure.Services;

public class LocalFileStorageService : IFileStorageService
{
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp", ".gif", ".pdf"
    };

    private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB

    private readonly string _uploadPath;

    public LocalFileStorageService(IWebHostEnvironment env)
    {
        _uploadPath = Path.Combine(env.WebRootPath, "uploads");
        Directory.CreateDirectory(_uploadPath);
    }

    public async Task<(string StoragePath, string OriginalName)> SaveAsync(
        Stream fileStream, string fileName)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();

        if (!AllowedExtensions.Contains(extension))
            throw new InvalidOperationException(
                $"File type '{extension}' is not allowed. Accepted: {string.Join(", ", AllowedExtensions)}");

        if (fileStream.Length > MaxFileSizeBytes)
            throw new InvalidOperationException(
                $"File size ({fileStream.Length / (1024 * 1024.0):F1} MB) exceeds the 5 MB limit.");

        var storageName = $"{Guid.NewGuid()}{extension}";
        var fullPath = Path.Combine(_uploadPath, storageName);

        using var output = new FileStream(fullPath, FileMode.Create);
        await fileStream.CopyToAsync(output);

        return (storageName, fileName);
    }

    public string GetFileUrl(string storagePath) => $"/uploads/{storagePath}";
}
