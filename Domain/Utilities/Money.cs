namespace MealPilot.Domain.Utilities;

/// <summary>Centralises all monetary rounding — uses AwayFromZero (not banker's rounding) for financial correctness.</summary>
public static class Money
{
    public const int DecimalPlaces = 2;
    private const MidpointRounding Mode = MidpointRounding.AwayFromZero;

    public static decimal Round(decimal amount) =>
        Math.Round(amount, DecimalPlaces, Mode);

    public static decimal Add(decimal a, decimal b) =>
        Round(a + b);

    /// <summary>Subtract b from a, floored at zero.</summary>
    public static decimal Subtract(decimal a, decimal b) =>
        Round(Math.Max(0m, a - b));
}
