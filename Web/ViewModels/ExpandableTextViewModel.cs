namespace MealPilot.Web.ViewModels;

/// <summary>
/// Renders truncated text with the shared text modal (<c>_ExpandableText.cshtml</c>).
/// </summary>
public class ExpandableTextViewModel
{
    public string? Text { get; init; }
    public string DialogTitle { get; init; } = "Full text";

    /// <summary>When true, render the expandable shell even if <see cref="Text"/> is empty (e.g. manager note filled later via polling).</summary>
    public bool RenderEmptyPlaceholder { get; init; }
}
