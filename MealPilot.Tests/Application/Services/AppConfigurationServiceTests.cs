using MealPilot.Application.Services;
using Microsoft.Extensions.Configuration;

namespace MealPilot.Tests.Application.Services;

public class AppConfigurationServiceTests
{
    private static IConfiguration BuildConfig(string? dailyLimit)
    {
        var inMemory = new Dictionary<string, string?>();
        if (dailyLimit is not null)
            inMemory["AppSettings:DailyMealLimit"] = dailyLimit;

        return new ConfigurationBuilder()
            .AddInMemoryCollection(inMemory)
            .Build();
    }

    [Fact]
    public void GetDailyLimit_ReturnsConfiguredValue()
    {
        var config = BuildConfig("750");
        var service = new AppConfigurationService(config);
        Assert.Equal(750m, service.GetDailyLimit());
    }

    [Fact]
    public void GetDailyLimit_DefaultFallback_Returns500()
    {
        var config = BuildConfig(null);
        var service = new AppConfigurationService(config);
        Assert.Equal(500m, service.GetDailyLimit());
    }

    [Fact]
    public void GetDailyLimit_RoundsValue()
    {
        var config = BuildConfig("500.123");
        var service = new AppConfigurationService(config);
        Assert.Equal(500.12m, service.GetDailyLimit());
    }
}
