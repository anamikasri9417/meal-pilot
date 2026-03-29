using MealPilot.Domain.Entities;
using MealPilot.Domain.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace MealPilot.Infrastructure.BackgroundJobs;

public sealed class StaleBillRejectService : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromHours(24);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<StaleBillRejectService> _logger;

    public StaleBillRejectService(
        IServiceScopeFactory scopeFactory,
        ILogger<StaleBillRejectService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            "StaleBillRejectService started — will auto-reject bills pending > {Days} days, checking every {Hours}h",
            Bill.StalePendingDays, Interval.TotalHours);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessStaleBillsAsync(stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "StaleBillRejectService encountered an error");
            }

            await Task.Delay(Interval, stoppingToken);
        }
    }

    private async Task ProcessStaleBillsAsync(CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var repo = scope.ServiceProvider.GetRequiredService<IBillRepository>();

        var cutoff = DateTime.UtcNow.AddDays(-Bill.StalePendingDays);
        var staleBills = await repo.GetStalePendingBillsAsync(cutoff);

        if (staleBills.Count == 0)
        {
            _logger.LogDebug("No stale pending bills found");
            return;
        }

        foreach (var bill in staleBills)
        {
            bill.SystemReject();
        }

        await repo.UpdateRangeAsync(staleBills);

        _logger.LogInformation(
            "Auto-rejected {Count} bill(s) that were pending for more than {Days} days",
            staleBills.Count, Bill.StalePendingDays);
    }
}
