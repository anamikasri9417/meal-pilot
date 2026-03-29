namespace MealPilot.Infrastructure.Services;

public sealed class PendingReceiptStash : IPendingReceiptStash
{
    private readonly IWebHostEnvironment _env;

    public PendingReceiptStash(IWebHostEnvironment env) => _env = env;

    private string UserDir(Guid userId) =>
        Path.Combine(_env.WebRootPath, "uploads", "pending", userId.ToString("N"));

    public async Task<string?> StageAsync(Guid userId, IFormFile file, CancellationToken cancellationToken = default)
    {
        if (file.Length == 0) return null;
        Directory.CreateDirectory(UserDir(userId));
        var token = Guid.NewGuid().ToString("N");
        var basePath = Path.Combine(UserDir(userId), token);
        await using (var fs = new FileStream(basePath + ".upload", FileMode.Create, FileAccess.Write))
            await file.CopyToAsync(fs, cancellationToken);
        await File.WriteAllTextAsync(
            basePath + ".name", Path.GetFileName(file.FileName), cancellationToken);
        return token;
    }

    public bool TryOpenRead(Guid userId, string token, out Stream stream, out string originalFileName)
    {
        stream = Stream.Null;
        originalFileName = string.Empty;
        if (!Guid.TryParseExact(token, "N", out _))
            return false;

        var basePath = Path.Combine(UserDir(userId), token);
        var upload   = basePath + ".upload";
        var nameFile = basePath + ".name";
        if (!File.Exists(upload) || !File.Exists(nameFile))
            return false;

        originalFileName = File.ReadAllText(nameFile).Trim();
        if (string.IsNullOrEmpty(originalFileName))
            originalFileName = "receipt";

        stream = new FileStream(upload, FileMode.Open, FileAccess.Read, FileShare.Read);
        return true;
    }

    public void Delete(Guid userId, string token)
    {
        if (!Guid.TryParseExact(token, "N", out _))
            return;
        var basePath = Path.Combine(UserDir(userId), token);
        TryDelete(basePath + ".upload");
        TryDelete(basePath + ".name");
    }

    private static void TryDelete(string path)
    {
        if (File.Exists(path))
            File.Delete(path);
    }
}
