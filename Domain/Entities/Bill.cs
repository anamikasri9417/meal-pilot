using MealPilot.Domain.Enums;
using MealPilot.Domain.Utilities;
using static MealPilot.Domain.Utilities.InputSanitizer;

namespace MealPilot.Domain.Entities;

public class Bill : BaseEntity
{
    /// <summary>Expense date must be within this many days in the past (~1 month for the submit picker).</summary>
    public const int MaxBackDateDays = 30;
    public const int StalePendingDays = 30;

    public Guid EmployeeId { get; private set; }

    public DateTime DateOfExpense { get; private set; }
    public decimal Amount { get; private set; }

    public string VendorName { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public string? ReceiptFileName { get; private set; }
    public string? ReceiptStoragePath { get; private set; }
    public BillStatus Status { get; private set; } = BillStatus.Approved;
    public string? ManagerComments { get; private set; }

    public ActionType? ActionType { get; private set; }
    public Guid? ActionBy { get; private set; }

    public User Employee { get; private set; } = null!;
    public User? ActionPerformer { get; private set; }

    public bool IsActionable => Status == BillStatus.PendingApproval;

    private Bill() { }

    public static Bill Create(
        Guid employeeId,
        DateTime dateOfExpense,
        decimal amount,
        string vendorName,
        string? description = null)
    {
        if (employeeId == Guid.Empty)
            throw new ArgumentException("EmployeeId is required.");
        if (amount <= 0)
            throw new ArgumentException("Amount must be greater than zero.");
        if (string.IsNullOrWhiteSpace(vendorName))
            throw new ArgumentException("Vendor name is required.");
        if (dateOfExpense.Date > DateTime.Today)
            throw new ArgumentException("Date of expense cannot be in the future.");
        if (dateOfExpense.Date < DateTime.Today.AddDays(-MaxBackDateDays))
            throw new ArgumentException($"Bills older than {MaxBackDateDays} days cannot be submitted.");

        return new Bill
        {
            EmployeeId = employeeId,
            DateOfExpense = dateOfExpense.Date,
            Amount = Money.Round(amount),
            VendorName = Sanitize(vendorName),
            Description = SanitizeNullable(description)
        };
    }

    public void AttachReceipt(string storagePath, string originalFileName)
    {
        if (string.IsNullOrWhiteSpace(storagePath))
            throw new ArgumentException("Receipt storage path is required.", nameof(storagePath));
        if (string.IsNullOrWhiteSpace(originalFileName))
            throw new ArgumentException("Receipt file name is required.", nameof(originalFileName));

        ReceiptStoragePath = storagePath.Trim();
        ReceiptFileName = originalFileName.Trim();
        UpdatedAt = DateTime.UtcNow;
    }

    internal void AutoApprove()
    {
        Status = BillStatus.Approved;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Approve(Guid managerId, string? comments)
    {
        if (!IsActionable)
            throw new InvalidOperationException("Only PendingApproval bills can be approved.");
        if (managerId == Guid.Empty)
            throw new ArgumentException("Manager identity is required for approval.");

        Status = BillStatus.Approved;
        ActionType = Enums.ActionType.Manager;
        ActionBy = managerId;
        ManagerComments = SanitizeNullable(comments);
        UpdatedAt = DateTime.UtcNow;
    }

    public void Reject(Guid managerId, string comments)
    {
        if (!IsActionable)
            throw new InvalidOperationException("Only PendingApproval bills can be rejected.");
        if (managerId == Guid.Empty)
            throw new ArgumentException("Manager identity is required for rejection.");
        if (string.IsNullOrWhiteSpace(comments))
            throw new ArgumentException("A reason is required when rejecting a bill.");

        Status = BillStatus.Rejected;
        ActionType = Enums.ActionType.Manager;
        ActionBy = managerId;
        ManagerComments = Sanitize(comments);
        UpdatedAt = DateTime.UtcNow;
    }

    internal void SystemReject()
    {
        if (!IsActionable)
            throw new InvalidOperationException("Only PendingApproval bills can be auto-rejected.");

        Status = BillStatus.Rejected;
        ActionType = Enums.ActionType.System;
        ActionBy = null;
        ManagerComments = $"Auto-rejected: bill remained pending for more than {StalePendingDays} days without manager action.";
        UpdatedAt = DateTime.UtcNow;
    }

    internal void MarkForApproval()
    {
        Status = BillStatus.PendingApproval;
        UpdatedAt = DateTime.UtcNow;
    }
}
