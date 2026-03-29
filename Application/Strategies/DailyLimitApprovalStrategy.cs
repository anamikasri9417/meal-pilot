using MealPilot.Application.Interfaces;
using MealPilot.Domain.Entities;
using MealPilot.Domain.Utilities;

namespace MealPilot.Application.Strategies;

public class DailyLimitApprovalStrategy : IBillApprovalStrategy
{
    private readonly IAppConfigurationService _config;

    public DailyLimitApprovalStrategy(IAppConfigurationService config)
    {
        _config = config;
    }

    public Task<bool> RequiresApprovalAsync(Bill bill, decimal currentDailyTotal)
    {
        var limit    = _config.GetDailyLimit();
        var newTotal = Money.Add(currentDailyTotal, bill.Amount);
        return Task.FromResult(newTotal > limit);
    }
}
