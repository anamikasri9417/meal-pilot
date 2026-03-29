using MealPilot.Domain.Entities;

namespace MealPilot.Application.Strategies;

public interface IBillApprovalStrategy
{
    Task<bool> RequiresApprovalAsync(Bill bill, decimal currentDailyTotal);
}
