using MealPilot.Domain.Utilities;

namespace MealPilot.Application.DTOs;

public class DailyStatsDto
{
    public DateTime Date { get; set; }
    public decimal TotalSpent { get; set; }
    public decimal DailyLimit { get; set; }

    public decimal Remaining => Money.Subtract(DailyLimit, TotalSpent);

    public int UsedPercentage => DailyLimit > 0
        ? (int)Math.Min(100, Math.Floor(TotalSpent / DailyLimit * 100))
        : 0;
}
