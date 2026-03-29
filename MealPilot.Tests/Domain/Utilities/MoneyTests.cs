using MealPilot.Domain.Utilities;

namespace MealPilot.Tests.Domain.Utilities;

public class MoneyTests
{
    // ─── Round ───────────────────────────────────────────────────────────────

    [Fact]
    public void Round_TwoDecimalPlaces_NoChange()
    {
        Assert.Equal(100.50m, Money.Round(100.50m));
    }

    [Fact]
    public void Round_ThreeDecimalPlaces_RoundsDown()
    {
        Assert.Equal(100.12m, Money.Round(100.124m));
    }

    [Fact]
    public void Round_ThreeDecimalPlaces_RoundsUp()
    {
        Assert.Equal(100.13m, Money.Round(100.126m));
    }

    [Fact]
    public void Round_MidpointAwayFromZero()
    {
        // Banker's rounding: 0.005 → 0.00. AwayFromZero: 0.005 → 0.01
        Assert.Equal(0.01m, Money.Round(0.005m));
    }

    [Fact]
    public void Round_MidpointAwayFromZero_LargeValue()
    {
        Assert.Equal(100.01m, Money.Round(100.005m));
    }

    [Fact]
    public void Round_ExactValue_NoChange()
    {
        Assert.Equal(500.00m, Money.Round(500.00m));
    }

    [Fact]
    public void Round_Zero_ReturnsZero()
    {
        Assert.Equal(0.00m, Money.Round(0m));
    }

    // ─── Add ─────────────────────────────────────────────────────────────────

    [Fact]
    public void Add_TwoValues_RoundsResult()
    {
        Assert.Equal(200.01m, Money.Add(100.005m, 100.005m));
    }

    [Fact]
    public void Add_SimpleValues()
    {
        Assert.Equal(300.00m, Money.Add(100.00m, 200.00m));
    }

    // ─── Subtract ────────────────────────────────────────────────────────────

    [Fact]
    public void Subtract_PositiveResult()
    {
        Assert.Equal(300.00m, Money.Subtract(500.00m, 200.00m));
    }

    [Fact]
    public void Subtract_NegativeResult_FloorsAtZero()
    {
        Assert.Equal(0.00m, Money.Subtract(100.00m, 200.00m));
    }

    [Fact]
    public void Subtract_Equal_ReturnsZero()
    {
        Assert.Equal(0.00m, Money.Subtract(500.00m, 500.00m));
    }

    [Fact]
    public void Subtract_RoundsResult()
    {
        // 100.015 − 100 = 0.015 → Round(..., 2, AwayFromZero) = 0.02 (not 0.01).
        Assert.Equal(0.02m, Money.Subtract(100.015m, 100.00m));
    }

    // ─── DecimalPlaces constant ──────────────────────────────────────────────

    [Fact]
    public void DecimalPlaces_IsTwo()
    {
        Assert.Equal(2, Money.DecimalPlaces);
    }
}
