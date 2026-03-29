using MealPilot.Domain.Utilities;

namespace MealPilot.Tests.Domain.Utilities;

public class InputSanitizerTests
{
    // ─── Sanitize ────────────────────────────────────────────────────────────

    [Fact]
    public void Sanitize_NoTags_ReturnsUnchanged()
    {
        Assert.Equal("Hello World", InputSanitizer.Sanitize("Hello World"));
    }

    [Fact]
    public void Sanitize_RemovesHtmlTags()
    {
        Assert.Equal("Hello", InputSanitizer.Sanitize("<b>Hello</b>"));
    }

    [Fact]
    public void Sanitize_RemovesScriptTag()
    {
        Assert.Equal("alert(1)Content", InputSanitizer.Sanitize("<script>alert(1)</script>Content"));
    }

    [Fact]
    public void Sanitize_RemovesNestedTags()
    {
        Assert.Equal("Deep", InputSanitizer.Sanitize("<div><span><b>Deep</b></span></div>"));
    }

    [Fact]
    public void Sanitize_TrimsWhitespace()
    {
        Assert.Equal("Hello", InputSanitizer.Sanitize("  Hello  "));
    }

    [Fact]
    public void Sanitize_Null_ReturnsEmpty()
    {
        Assert.Equal(string.Empty, InputSanitizer.Sanitize(null!));
    }

    [Fact]
    public void Sanitize_Empty_ReturnsEmpty()
    {
        Assert.Equal(string.Empty, InputSanitizer.Sanitize(""));
    }

    [Fact]
    public void Sanitize_Whitespace_ReturnsEmpty()
    {
        Assert.Equal(string.Empty, InputSanitizer.Sanitize("   "));
    }

    [Fact]
    public void Sanitize_SelfClosingTag_RemovesTag_LeavesAdjacentSpaces()
    {
        // Regex strips `<br/>` only; spaces around the tag remain (double space in the middle).
        Assert.Equal("Before  After", InputSanitizer.Sanitize("Before <br/> After"));
    }

    // ─── SanitizeNullable ────────────────────────────────────────────────────

    [Fact]
    public void SanitizeNullable_Null_ReturnsNull()
    {
        Assert.Null(InputSanitizer.SanitizeNullable(null));
    }

    [Fact]
    public void SanitizeNullable_Empty_ReturnsNull()
    {
        Assert.Null(InputSanitizer.SanitizeNullable(""));
    }

    [Fact]
    public void SanitizeNullable_Whitespace_ReturnsNull()
    {
        Assert.Null(InputSanitizer.SanitizeNullable("   "));
    }

    [Fact]
    public void SanitizeNullable_ValidInput_Sanitizes()
    {
        Assert.Equal("Hello", InputSanitizer.SanitizeNullable("<i>Hello</i>"));
    }
}
