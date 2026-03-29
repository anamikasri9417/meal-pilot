using MealPilot.Domain.Entities;
using MealPilot.Domain.Enums;
using MealPilot.Domain.Interfaces;
using MealPilot.Infrastructure.BackgroundJobs;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;

namespace MealPilot.Tests.Infrastructure.BackgroundJobs;

public class StaleBillRejectServiceTests
{
    private static Bill CreateStalePendingBill()
    {
        var bill = Bill.Create(Guid.NewGuid(), DateTime.Today, 600m, "OldVendor");
        bill.MarkForApproval();
        return bill;
    }

    private static (StaleBillRejectService Service, Mock<IBillRepository> RepoMock) CreateService()
    {
        var repoMock = new Mock<IBillRepository>();
        var loggerMock = new Mock<ILogger<StaleBillRejectService>>();

        var serviceCollection = new ServiceCollection();
        serviceCollection.AddScoped(_ => repoMock.Object);
        var serviceProvider = serviceCollection.BuildServiceProvider();
        var scopeFactory = serviceProvider.GetRequiredService<IServiceScopeFactory>();

        var service = new StaleBillRejectService(scopeFactory, loggerMock.Object);
        return (service, repoMock);
    }

    [Fact]
    public async Task ExecuteAsync_RejectsOldBills()
    {
        var (service, repoMock) = CreateService();
        var staleBills = new List<Bill> { CreateStalePendingBill(), CreateStalePendingBill() };

        repoMock.Setup(r => r.GetStalePendingBillsAsync(It.IsAny<DateTime>()))
            .ReturnsAsync(staleBills.AsReadOnly());

        using var cts = new CancellationTokenSource();
        cts.CancelAfter(TimeSpan.FromSeconds(5));

        await service.StartAsync(cts.Token);
        await Task.Delay(500);
        await service.StopAsync(CancellationToken.None);

        repoMock.Verify(r => r.UpdateRangeAsync(It.IsAny<IEnumerable<Bill>>()), Times.AtLeastOnce);
        Assert.All(staleBills, b => Assert.Equal(BillStatus.Rejected, b.Status));
    }

    [Fact]
    public async Task ExecuteAsync_NoBills_DoesNothing()
    {
        var (service, repoMock) = CreateService();

        repoMock.Setup(r => r.GetStalePendingBillsAsync(It.IsAny<DateTime>()))
            .ReturnsAsync(new List<Bill>().AsReadOnly());

        using var cts = new CancellationTokenSource();
        cts.CancelAfter(TimeSpan.FromSeconds(5));

        await service.StartAsync(cts.Token);
        await Task.Delay(500);
        await service.StopAsync(CancellationToken.None);

        repoMock.Verify(r => r.UpdateRangeAsync(It.IsAny<IEnumerable<Bill>>()), Times.Never);
    }
}
