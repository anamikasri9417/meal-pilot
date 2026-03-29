using System.Text.RegularExpressions;

namespace MealPilot.Domain.Utilities;

public static partial class InputSanitizer
{
    [GeneratedRegex(@"<[^>]*>", RegexOptions.Compiled)]
    private static partial Regex HtmlTagRegex();

    public static string Sanitize(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return string.Empty;

        var stripped = HtmlTagRegex().Replace(input, string.Empty);
        return stripped.Trim();
    }

    public static string? SanitizeNullable(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return null;

        return Sanitize(input);
    }
}
