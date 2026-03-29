using MealPilot.Application.Interfaces;
using MealPilot.Application.Services;
using MealPilot.Application.Strategies;
using MealPilot.Domain.Interfaces;
using MealPilot.Infrastructure.BackgroundJobs;
using MealPilot.Infrastructure.Data;
using MealPilot.Infrastructure.Repositories;
using MealPilot.Infrastructure.Services;
using MealPilot.Web.Authorization;
using Microsoft.EntityFrameworkCore;

namespace MealPilot.Web.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDatabase(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(configuration.GetConnectionString("Default")));
        return services;
    }

    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IBillRepository, BillRepository>();
        services.AddScoped<IUserRepository, UserRepository>();

        services.AddScoped<IBillService, BillService>();
        services.AddScoped<IApprovalService, ApprovalService>();
        services.AddScoped<IAppConfigurationService, AppConfigurationService>();
        services.AddScoped<IBillApprovalStrategy, DailyLimitApprovalStrategy>();

        services.AddSingleton<IFileStorageService, LocalFileStorageService>();
        services.AddScoped<IPendingReceiptStash, PendingReceiptStash>();

        services.AddHostedService<StaleBillRejectService>();
        services.AddHostedService<PendingReceiptCleanupService>();

        return services;
    }

    public static IServiceCollection AddAuthorizationPolicies(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            options.AddPolicy(Policies.CanSubmitBills,  p => p.RequireRole(Roles.Employee, Roles.Manager));
            options.AddPolicy(Policies.CanViewOwnBills, p => p.RequireRole(Roles.Employee, Roles.Manager));
            options.AddPolicy(Policies.CanViewAllBills,  p => p.RequireRole(Roles.Manager));
            options.AddPolicy(Policies.CanApproveBills,  p => p.RequireRole(Roles.Manager));
        });

        return services;
    }
}
