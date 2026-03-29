using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace MealPilot.Infrastructure.BackgroundJobs;

/// <summary>Removes abandoned staged receipts (instant upload with no successful bill submit) after a TTL.</summary>
public sealed class PendingReceiptCleanupService : BackgroundService
{
    /// <summary>How often to scan the pending folder.</summary>
    private static readonly TimeSpan ScanInterval = TimeSpan.FromMinutes(15);

    /// <summary>Delete pending uploads older than this (user never completed submit).</summary>
    private static readonly TimeSpan MaxPendingAge = TimeSpan.FromHours(1);

    private readonly IWebHostEnvironment _env;
    private readonly ILogger<PendingReceiptCleanupService> _logger;

    public PendingReceiptCleanupService(IWebHostEnvironment env, ILogger<PendingReceiptCleanupService> logger)
    {
        _env   = env;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            "PendingReceiptCleanupService started — removing abandoned staged receipts older than {Hours}h, every {Minutes}m",
            MaxPendingAge.TotalHours, ScanInterval.TotalMinutes);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var removed = CleanupExpired();
                if (removed > 0)
                    _logger.LogInformation("Removed {Count} abandoned pending receipt(s)", removed);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogWarning(ex, "PendingReceiptCleanupService scan failed");
            }

            try
            {
                await Task.Delay(ScanInterval, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    private int CleanupExpired()
    {
        var root = Path.Combine(_env.WebRootPath, "uploads", "pending");
        if (!Directory.Exists(root))
            return 0;

        var cutoff = DateTime.UtcNow - MaxPendingAge;
        var removed = 0;

        foreach (var userDir in Directory.EnumerateDirectories(root))
        {
            foreach (var uploadPath in Directory.EnumerateFiles(userDir, "*.upload"))
            {
                DateTime lastWrite;
                try
                {
                    lastWrite = File.GetLastWriteTimeUtc(uploadPath);
                }
                catch
                {
                    continue;
                }

                if (lastWrite > cutoff)
                    continue;

                var baseName = uploadPath[..^".upload".Length];
                if (TryDelete(uploadPath))
                    removed++;
                TryDelete(baseName + ".name");
            }

            TryRemoveEmptyDir(userDir);
        }

        return removed;
    }

    private static bool TryDelete(string path)
    {
        try
        {
            if (File.Exists(path))
            {
                File.Delete(path);
                return true;
            }
        }
        catch (IOException)
        {
            /* in use or race */
        }
        catch (UnauthorizedAccessException)
        {
        }

        return false;
    }

    private static void TryRemoveEmptyDir(string path)
    {
        try
        {
            if (Directory.Exists(path) && !Directory.EnumerateFileSystemEntries(path).Any())
                Directory.Delete(path);
        }
        catch
        {
            /* ignore */
        }
    }
}
