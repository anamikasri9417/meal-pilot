using MealPilot.Infrastructure.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Moq;

namespace MealPilot.Tests.Infrastructure.Services;

public class PendingReceiptStashTests : IDisposable
{
    private readonly string _webRoot;
    private readonly PendingReceiptStash _stash;
    private readonly Guid _userId = Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee");

    public PendingReceiptStashTests()
    {
        _webRoot = Path.Combine(Path.GetTempPath(), "mealpilot-pending-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_webRoot);
        var env = new Mock<IWebHostEnvironment>();
        env.Setup(e => e.WebRootPath).Returns(_webRoot);
        _stash = new PendingReceiptStash(env.Object);
    }

    public void Dispose()
    {
        if (Directory.Exists(_webRoot))
            Directory.Delete(_webRoot, recursive: true);
    }

    [Fact]
    public async Task StageAsync_EmptyFile_ReturnsNull()
    {
        var file = new FormFile(Stream.Null, 0, 0, "Receipt", "a.pdf");
        var token = await _stash.StageAsync(_userId, file);
        Assert.Null(token);
    }

    [Fact]
    public async Task Stage_TryOpenRead_Delete_RoundTrip()
    {
        await using var ms = new MemoryStream(new byte[] { 1, 2, 3, 4 });
        var formFile = new FormFile(ms, 0, 4, "Receipt", "receipt.PDF");

        var token = await _stash.StageAsync(_userId, formFile);
        Assert.NotNull(token);
        Assert.Equal(32, token.Length); // "N" format GUID

        Assert.True(_stash.TryOpenRead(_userId, token!, out var stream, out var name));
        try
        {
            Assert.Equal("receipt.PDF", name);
            Assert.Equal(4, stream.Length);
        }
        finally
        {
            stream.Dispose();
        }

        _stash.Delete(_userId, token!);
        Assert.False(_stash.TryOpenRead(_userId, token!, out _, out _));
    }

    [Fact]
    public void TryOpenRead_InvalidToken_ReturnsFalse()
    {
        Assert.False(_stash.TryOpenRead(_userId, "not-a-guid", out _, out _));
        Assert.False(_stash.TryOpenRead(_userId, "zzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzz", out _, out _));
    }

    [Fact]
    public void Delete_InvalidToken_DoesNotThrow()
    {
        _stash.Delete(_userId, "bad");
    }
}
