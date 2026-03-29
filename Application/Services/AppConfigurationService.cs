using MealPilot.Application.Interfaces;
using MealPilot.Domain.Utilities;
using Microsoft.Extensions.Configuration;

namespace MealPilot.Application.Services;

public class AppConfigurationService : IAppConfigurationService
{
    private readonly IConfiguration _configuration;

    public AppConfigurationService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public decimal GetDailyLimit() =>
        Money.Round(_configuration.GetValue<decimal>("AppSettings:DailyMealLimit", 500m));
}
