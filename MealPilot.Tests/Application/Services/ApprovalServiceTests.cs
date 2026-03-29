using MealPilot.Application.DTOs;
using MealPilot.Application.Services;
using MealPilot.Domain.Entities;
using MealPilot.Domain.Enums;
using MealPilot.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;

namespace MealPilot.Tests.Application.Services;

public class ApprovalServiceTests
{
    private readonly Mock<IBillRepository> _billRepoMock = new();
    private readonly Mock<IFileStorageService> _fileStorageMock = new();
    private readonly Mock<ILogger<ApprovalService>> _loggerMock = new();

    private ApprovalService CreateService() => new(
        _billRepoMock.Object,
        _fileStorageMock.Object,
        _loggerMock.Object);

    private static Bill CreatePendingBill()
    {
        var bill = Bill.Create(Guid.NewGuid(), DateTime.Today, 600m, "Zomato");
        bill.MarkForApproval();
        return bill;
    }

    [Fact]
    public async Task GetPendingBills_ReturnsPaged()
    {
        var bills = new List<Bill>().AsReadOnly();
        _billRepoMock.Setup(r => r.GetPendingBillsPagedAsync(1, 10))
            .ReturnsAsync((bills as IReadOnlyList<Bill>, 0));
        var service = CreateService();

        var result = await service.GetPendingBillsAsync(1, 10);

        Assert.NotNull(result);
        Assert.Empty(result.Items);
    }

    [Fact]
    public async Task ApproveBill_ValidBill_Succeeds()
    {
        var bill = CreatePendingBill();
        var managerId = Guid.NewGuid();
        _billRepoMock.Setup(r => r.GetByIdAsync(bill.Id)).ReturnsAsync(bill);
        var service = CreateService();

        var result = await service.ApproveBillAsync(bill.Id, managerId, "Approved");

        Assert.True(result.Success);
        Assert.Equal(BillStatus.Approved, bill.Status);
        Assert.Equal(ActionType.Manager, bill.ActionType);
        _billRepoMock.Verify(r => r.UpdateAsync(bill), Times.Once);
    }

    [Fact]
    public async Task ApproveBill_NotFound_Fails()
    {
        _billRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Bill?)null);
        var service = CreateService();

        var result = await service.ApproveBillAsync(Guid.NewGuid(), Guid.NewGuid(), null);

        Assert.False(result.Success);
        Assert.Contains("not found", result.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task ApproveBill_AlreadyProcessed_Fails()
    {
        var bill = Bill.Create(Guid.NewGuid(), DateTime.Today, 100m, "Subway");
        _billRepoMock.Setup(r => r.GetByIdAsync(bill.Id)).ReturnsAsync(bill);
        var service = CreateService();

        var result = await service.ApproveBillAsync(bill.Id, Guid.NewGuid(), null);

        Assert.False(result.Success);
        Assert.Contains("PendingApproval", result.Message);
    }

    [Fact]
    public async Task RejectBill_ValidBill_Succeeds()
    {
        var bill = CreatePendingBill();
        var managerId = Guid.NewGuid();
        _billRepoMock.Setup(r => r.GetByIdAsync(bill.Id)).ReturnsAsync(bill);
        var service = CreateService();

        var result = await service.RejectBillAsync(bill.Id, managerId, "Not a valid expense");

        Assert.True(result.Success);
        Assert.Equal(BillStatus.Rejected, bill.Status);
        Assert.Equal("Not a valid expense", bill.ManagerComments);
        _billRepoMock.Verify(r => r.UpdateAsync(bill), Times.Once);
    }

    [Fact]
    public async Task RejectBill_NotFound_Fails()
    {
        _billRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Bill?)null);
        var service = CreateService();

        var result = await service.RejectBillAsync(Guid.NewGuid(), Guid.NewGuid(), "Reason");

        Assert.False(result.Success);
        Assert.Contains("not found", result.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task RejectBill_EmptyComments_Fails()
    {
        var bill = CreatePendingBill();
        _billRepoMock.Setup(r => r.GetByIdAsync(bill.Id)).ReturnsAsync(bill);
        var service = CreateService();

        var result = await service.RejectBillAsync(bill.Id, Guid.NewGuid(), "");

        Assert.False(result.Success);
        Assert.Contains("reason", result.Message, StringComparison.OrdinalIgnoreCase);
    }
}
