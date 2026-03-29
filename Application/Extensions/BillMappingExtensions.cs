using MealPilot.Application.DTOs;
using MealPilot.Domain.Entities;
using MealPilot.Domain.Enums;
using MealPilot.Domain.Interfaces;

namespace MealPilot.Application.Extensions;

public static class BillMappingExtensions
{
    public static BillResponseDto ToResponseDto(this Bill bill, IFileStorageService fileStorage) =>
        new()
        {
            Id               = bill.Id,
            EmployeeId       = bill.EmployeeId,
            EmployeeName     = bill.Employee?.Name         ?? "Unknown",
            EmployeeCode     = bill.Employee?.EmployeeCode ?? string.Empty,
            DateOfExpense    = bill.DateOfExpense,
            Amount           = bill.Amount,
            VendorName       = bill.VendorName,
            Description      = bill.Description,
            ReceiptFileName  = bill.ReceiptFileName,
            ReceiptUrl       = bill.ReceiptStoragePath is not null
                ? fileStorage.GetFileUrl(bill.ReceiptStoragePath)
                : null,
            Status           = bill.Status,
            ActionType       = bill.ActionType,
            ActionBy         = bill.ActionBy,
            ActionByName     = ResolveActionByName(bill),
            ManagerComments  = bill.ManagerComments,
            CreatedAt        = bill.CreatedAt
        };

    public static IReadOnlyList<BillResponseDto> ToResponseDtos(
        this IReadOnlyList<Bill> bills, IFileStorageService fileStorage) =>
        bills.Select(b => b.ToResponseDto(fileStorage)).ToList();

    private static string? ResolveActionByName(Bill bill)
    {
        if (bill.ActionType is null) return null;
        if (bill.ActionType == ActionType.System) return "System";
        return bill.ActionPerformer?.Name ?? "Manager";
    }
}
