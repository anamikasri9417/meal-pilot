namespace MealPilot.Infrastructure.Services;

/// <summary>Shared validation for receipt uploads (matches <see cref="LocalFileStorageService"/>).</summary>
public static class ReceiptUploadRules
{
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp", ".gif", ".pdf"
    };

    private const long MaxFileSizeBytes = 5 * 1024 * 1024;

    public static bool TryValidate(IFormFile? file, out string? errorMessage)
    {
        errorMessage = null;
        if (file is null || file.Length == 0)
        {
            errorMessage = "A receipt file is required.";
            return false;
        }

        if (file.Length > MaxFileSizeBytes)
        {
            errorMessage = $"Receipt file must not exceed {MaxFileSizeBytes / (1024 * 1024)} MB.";
            return false;
        }

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(ext))
        {
            errorMessage = "Only JPG, PNG, WEBP, GIF, or PDF files are accepted.";
            return false;
        }

        return true;
    }
}
