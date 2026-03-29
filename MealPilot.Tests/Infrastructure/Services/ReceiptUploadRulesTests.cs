using MealPilot.Infrastructure.Services;
using Microsoft.AspNetCore.Http;

namespace MealPilot.Tests.Infrastructure.Services;

public class ReceiptUploadRulesTests
{
    [Fact]
    public void TryValidate_NullFile_Fails()
    {
        var ok = ReceiptUploadRules.TryValidate(null, out var err);
        Assert.False(ok);
        Assert.Equal("A receipt file is required.", err);
    }

    [Fact]
    public void TryValidate_EmptyLength_Fails()
    {
        var file = new FormFile(Stream.Null, 0, 0, "Receipt", "x.pdf");
        var ok = ReceiptUploadRules.TryValidate(file, out var err);
        Assert.False(ok);
        Assert.Equal("A receipt file is required.", err);
    }

    [Fact]
    public void TryValidate_ExceedsMaxSize_Fails()
    {
        const long over = 5 * 1024 * 1024 + 1;
        var file = new FormFile(Stream.Null, 0, over, "Receipt", "big.pdf");
        var ok = ReceiptUploadRules.TryValidate(file, out var err);
        Assert.False(ok);
        Assert.Contains("5 MB", err, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("virus.exe")]
    [InlineData("doc.txt")]
    [InlineData("noext")]
    public void TryValidate_DisallowedExtension_Fails(string name)
    {
        var file = new FormFile(Stream.Null, 0, 100, "Receipt", name);
        var ok = ReceiptUploadRules.TryValidate(file, out var err);
        Assert.False(ok);
        Assert.Contains("JPG", err, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData("a.PDF")]
    [InlineData("b.JpG")]
    [InlineData("c.png")]
    public void TryValidate_AllowedExtension_Succeeds(string name)
    {
        var file = new FormFile(Stream.Null, 0, 10, "Receipt", name);
        var ok = ReceiptUploadRules.TryValidate(file, out var err);
        Assert.True(ok);
        Assert.Null(err);
    }
}
