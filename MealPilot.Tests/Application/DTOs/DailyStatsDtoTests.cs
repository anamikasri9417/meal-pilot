using MealPilot.Application.DTOs;

namespace MealPilot.Tests.Application.DTOs;

public class DailyStatsDtoTests
{
    [Fact]
    public void Remaining_CalculatesCorrectly()
    {
        var dto = new DailyStatsDto { DailyLimit = 500m, TotalSpent = 300m };
        Assert.Equal(200m, dto.Remaining);
    }

    [Fact]
    public void Remaining_NeverNegative()
    {
        var dto = new DailyStatsDto { DailyLimit = 500m, TotalSpent = 700m };
        Assert.Equal(0m, dto.Remaining);
    }

    [Fact]
    public void UsedPercentage_CalculatesCorrectly()
    {
        var dto = new DailyStatsDto { DailyLimit = 500m, TotalSpent = 250m };
        Assert.Equal(50, dto.UsedPercentage);
    }

    [Fact]
    public void UsedPercentage_CapsAt100()
    {
        var dto = new DailyStatsDto { DailyLimit = 500m, TotalSpent = 1000m };
        Assert.Equal(100, dto.UsedPercentage);
    }

    [Fact]
    public void UsedPercentage_ZeroLimit_ReturnsZero()
    {
        var dto = new DailyStatsDto { DailyLimit = 0m, TotalSpent = 100m };
        Assert.Equal(0, dto.UsedPercentage);
    }

    [Fact]
    public void UsedPercentage_PartialPercentage_Floors()
    {
        var dto = new DailyStatsDto { DailyLimit = 300m, TotalSpent = 100m };
        Assert.Equal(33, dto.UsedPercentage);
    }
}
