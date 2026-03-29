namespace MealPilot.Infrastructure.Services;

/// <summary>Temporarily stores an uploaded receipt on disk so it survives form re-renders (file inputs cannot round-trip in HTML).</summary>
public interface IPendingReceiptStash
{
    Task<string?> StageAsync(Guid userId, IFormFile file, CancellationToken cancellationToken = default);

    /// <summary>Opens staged bytes; caller must dispose the stream.</summary>
    bool TryOpenRead(Guid userId, string token, out Stream stream, out string originalFileName);

    void Delete(Guid userId, string token);
}
