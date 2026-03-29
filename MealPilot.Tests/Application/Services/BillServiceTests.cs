using MealPilot.Application.DTOs;
using MealPilot.Application.Interfaces;
using MealPilot.Application.Services;
using MealPilot.Application.Strategies;
using MealPilot.Domain.Entities;
using MealPilot.Domain.Enums;
using MealPilot.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;

namespace MealPilot.Tests.Application.Services;

public class BillServiceTests
{
    private readonly Mock<IBillRepository> _billRepoMock = new();
    private readonly Mock<IUserRepository> _userRepoMock = new();
    private readonly Mock<IFileStorageService> _fileStorageMock = new();
    private readonly Mock<IBillApprovalStrategy> _strategyMock = new();
    private readonly Mock<IAppConfigurationService> _configMock = new();
    private readonly Mock<ILogger<BillService>> _loggerMock = new();

    private BillService CreateService() => new(
        _billRepoMock.Object,
        _userRepoMock.Object,
        _fileStorageMock.Object,
        _strategyMock.Object,
        _configMock.Object,
        _loggerMock.Object);

    private static User CreateTestUser()
    {
        var user = User.Create("EMP001", "Test User");
        user.Roles.Add(UserRole.Create(user.Id, "Employee"));
        return user;
    }

    private BillSubmissionDto CreateValidDto(Guid employeeId) => new()
    {
        EmployeeId = employeeId,
        DateOfExpense = DateTime.Today,
        Amount = 200m,
        VendorName = "Dominos",
        Description = "Team lunch",
        ReceiptStream = new MemoryStream(new byte[] { 1, 2, 3 }),
        ReceiptFileName = "receipt.jpg"
    };

    private void SetupHappyPath(User user, bool needsApproval)
    {
        _userRepoMock.Setup(r => r.GetByIdAsync(user.Id)).ReturnsAsync(user);
        _fileStorageMock.Setup(f => f.SaveAsync(It.IsAny<Stream>(), It.IsAny<string>()))
            .ReturnsAsync(("uploads/test.jpg", "receipt.jpg"));
        _billRepoMock.Setup(r => r.GetDailyTotalAsync(user.Id, DateTime.Today)).ReturnsAsync(0m);
        _strategyMock.Setup(s => s.RequiresApprovalAsync(It.IsAny<Bill>(), 0m)).ReturnsAsync(needsApproval);
        _configMock.Setup(c => c.GetDailyLimit()).Returns(500m);

        _billRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((Guid id) =>
            {
                var bill = Bill.Create(user.Id, DateTime.Today, 200m, "Dominos", "Team lunch");
                bill.AttachReceipt("uploads/test.jpg", "receipt.jpg");
                if (needsApproval) bill.MarkForApproval();
                return bill;
            });
    }

    [Fact]
    public async Task SubmitBill_BelowLimit_AutoApproved()
    {
        var user = CreateTestUser();
        SetupHappyPath(user, needsApproval: false);
        var service = CreateService();

        var result = await service.SubmitBillAsync(CreateValidDto(user.Id));

        Assert.True(result.Success);
        Assert.Contains("auto-approved", result.Message, StringComparison.OrdinalIgnoreCase);
        _billRepoMock.Verify(r => r.AddAsync(It.IsAny<Bill>()), Times.Once);
    }

    [Fact]
    public async Task SubmitBill_AboveLimit_PendingApproval()
    {
        var user = CreateTestUser();
        SetupHappyPath(user, needsApproval: true);
        var service = CreateService();

        var result = await service.SubmitBillAsync(CreateValidDto(user.Id));

        Assert.True(result.Success);
        Assert.Contains("manager approval", result.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task SubmitBill_UserNotFound_Fails()
    {
        _userRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((User?)null);
        var service = CreateService();

        var result = await service.SubmitBillAsync(CreateValidDto(Guid.NewGuid()));

        Assert.False(result.Success);
        Assert.Contains("not found", result.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task SubmitBill_NoReceipt_Fails()
    {
        var user = CreateTestUser();
        _userRepoMock.Setup(r => r.GetByIdAsync(user.Id)).ReturnsAsync(user);
        var service = CreateService();

        var dto = CreateValidDto(user.Id);
        dto.ReceiptStream = null;
        dto.ReceiptFileName = null;

        var result = await service.SubmitBillAsync(dto);

        Assert.False(result.Success);
        Assert.Contains("receipt", result.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task SubmitBill_InvalidAmount_Fails()
    {
        var user = CreateTestUser();
        _userRepoMock.Setup(r => r.GetByIdAsync(user.Id)).ReturnsAsync(user);
        var service = CreateService();

        var dto = CreateValidDto(user.Id);
        dto.Amount = -50m;

        var result = await service.SubmitBillAsync(dto);

        Assert.False(result.Success);
        Assert.Contains("greater than zero", result.Message);
    }

    [Fact]
    public async Task SubmitBill_FileStorageFailure_Fails()
    {
        var user = CreateTestUser();
        _userRepoMock.Setup(r => r.GetByIdAsync(user.Id)).ReturnsAsync(user);
        _fileStorageMock.Setup(f => f.SaveAsync(It.IsAny<Stream>(), It.IsAny<string>()))
            .ThrowsAsync(new InvalidOperationException("File type not allowed."));
        var service = CreateService();

        var result = await service.SubmitBillAsync(CreateValidDto(user.Id));

        Assert.False(result.Success);
        Assert.Contains("File type", result.Message);
    }

    [Fact]
    public async Task GetEmployeeBills_ReturnsPaged()
    {
        var userId = Guid.NewGuid();
        var bills = new List<Bill>().AsReadOnly();
        _billRepoMock.Setup(r => r.GetByEmployeeIdPagedAsync(userId, null, 1, 10))
            .ReturnsAsync((bills as IReadOnlyList<Bill>, 0));
        _fileStorageMock.Setup(f => f.GetFileUrl(It.IsAny<string>())).Returns("/uploads/test.jpg");
        var service = CreateService();

        var result = await service.GetEmployeeBillsAsync(userId, null, 1, 10);

        Assert.NotNull(result);
        Assert.Equal(0, result.TotalCount);
    }

    [Fact]
    public async Task GetDailyStats_ReturnsStats()
    {
        var userId = Guid.NewGuid();
        _billRepoMock.Setup(r => r.GetDailyTotalAsync(userId, DateTime.Today)).ReturnsAsync(300m);
        _configMock.Setup(c => c.GetDailyLimit()).Returns(500m);
        var service = CreateService();

        var stats = await service.GetDailyStatsAsync(userId, DateTime.Today);

        Assert.Equal(300m, stats.TotalSpent);
        Assert.Equal(500m, stats.DailyLimit);
        Assert.Equal(200m, stats.Remaining);
    }
}
