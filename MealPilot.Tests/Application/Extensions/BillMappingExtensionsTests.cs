using MealPilot.Application.Extensions;
using MealPilot.Domain.Entities;
using MealPilot.Domain.Enums;
using MealPilot.Domain.Interfaces;
using Moq;

namespace MealPilot.Tests.Application.Extensions;

public class BillMappingExtensionsTests
{
    private readonly Mock<IFileStorageService> _fileStorageMock = new();

    public BillMappingExtensionsTests()
    {
        _fileStorageMock.Setup(f => f.GetFileUrl(It.IsAny<string>()))
            .Returns<string>(path => $"/uploads/{path}");
    }

    private static Bill CreateBillWithEmployee()
    {
        var bill = Bill.Create(Guid.NewGuid(), DateTime.Today, 200m, "Dominos", "Test");
        bill.AttachReceipt("abc.jpg", "receipt.jpg");
        return bill;
    }

    [Fact]
    public void ToResponseDto_MapsBasicFields()
    {
        var bill = CreateBillWithEmployee();
        var dto = bill.ToResponseDto(_fileStorageMock.Object);

        Assert.Equal(bill.Id, dto.Id);
        Assert.Equal(bill.EmployeeId, dto.EmployeeId);
        Assert.Equal(bill.Amount, dto.Amount);
        Assert.Equal("Dominos", dto.VendorName);
        Assert.Equal("Test", dto.Description);
        Assert.Equal(BillStatus.Approved, dto.Status);
    }

    [Fact]
    public void ToResponseDto_MapsReceiptUrl()
    {
        var bill = CreateBillWithEmployee();
        var dto = bill.ToResponseDto(_fileStorageMock.Object);

        Assert.Equal("/uploads/abc.jpg", dto.ReceiptUrl);
        Assert.Equal("receipt.jpg", dto.ReceiptFileName);
    }

    [Fact]
    public void ToResponseDto_NoReceipt_NullUrl()
    {
        var bill = Bill.Create(Guid.NewGuid(), DateTime.Today, 100m, "Subway");
        var dto = bill.ToResponseDto(_fileStorageMock.Object);

        Assert.Null(dto.ReceiptUrl);
    }

    [Fact]
    public void ToResponseDto_AutoApproved_NullActionByName()
    {
        var bill = CreateBillWithEmployee();
        var dto = bill.ToResponseDto(_fileStorageMock.Object);

        Assert.Null(dto.ActionType);
        Assert.Null(dto.ActionByName);
    }

    [Fact]
    public void ToResponseDto_SystemRejected_ActionByNameIsSystem()
    {
        var bill = CreateBillWithEmployee();
        bill.MarkForApproval();
        bill.SystemReject();

        var dto = bill.ToResponseDto(_fileStorageMock.Object);

        Assert.Equal(ActionType.System, dto.ActionType);
        Assert.Equal("System", dto.ActionByName);
    }

    [Fact]
    public void ToResponseDtos_MapsList()
    {
        var bills = new List<Bill>
        {
            CreateBillWithEmployee(),
            CreateBillWithEmployee()
        }.AsReadOnly();

        var dtos = bills.ToResponseDtos(_fileStorageMock.Object);

        Assert.Equal(2, dtos.Count);
    }
}
