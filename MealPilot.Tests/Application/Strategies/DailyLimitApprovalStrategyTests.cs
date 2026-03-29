using MealPilot.Application.Interfaces;
using MealPilot.Application.Strategies;
using MealPilot.Domain.Entities;
using Moq;

namespace MealPilot.Tests.Application.Strategies;

public class DailyLimitApprovalStrategyTests
{
    private readonly Mock<IAppConfigurationService> _configMock = new();

    private DailyLimitApprovalStrategy CreateStrategy(decimal limit)
    {
        _configMock.Setup(c => c.GetDailyLimit()).Returns(limit);
        return new DailyLimitApprovalStrategy(_configMock.Object);
    }

    private static Bill CreateBill(decimal amount)
        => Bill.Create(Guid.NewGuid(), DateTime.Today, amount, "TestVendor");

    [Fact]
    public async Task RequiresApproval_AboveLimit_ReturnsTrue()
    {
        var strategy = CreateStrategy(500m);
        var bill = CreateBill(600m);

        Assert.True(await strategy.RequiresApprovalAsync(bill, 0m));
    }

    [Fact]
    public async Task RequiresApproval_BelowLimit_ReturnsFalse()
    {
        var strategy = CreateStrategy(500m);
        var bill = CreateBill(200m);

        Assert.False(await strategy.RequiresApprovalAsync(bill, 0m));
    }

    [Fact]
    public async Task RequiresApproval_AtExactLimit_ReturnsFalse()
    {
        var strategy = CreateStrategy(500m);
        var bill = CreateBill(200m);

        Assert.False(await strategy.RequiresApprovalAsync(bill, 300m));
    }

    [Fact]
    public async Task RequiresApproval_OnePennyOver_ReturnsTrue()
    {
        var strategy = CreateStrategy(500m);
        var bill = CreateBill(200.01m);

        Assert.True(await strategy.RequiresApprovalAsync(bill, 300m));
    }

    [Fact]
    public async Task RequiresApproval_FirstBill_BelowLimit_ReturnsFalse()
    {
        var strategy = CreateStrategy(500m);
        var bill = CreateBill(499.99m);

        Assert.False(await strategy.RequiresApprovalAsync(bill, 0m));
    }

    [Fact]
    public async Task RequiresApproval_CumulativeExceedsLimit_ReturnsTrue()
    {
        var strategy = CreateStrategy(500m);
        var bill = CreateBill(100m);

        Assert.True(await strategy.RequiresApprovalAsync(bill, 450m));
    }
}
