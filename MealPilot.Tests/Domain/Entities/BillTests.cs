using MealPilot.Domain.Entities;
using MealPilot.Domain.Enums;

namespace MealPilot.Tests.Domain.Entities;

public class BillTests
{
    private static readonly Guid ValidEmployeeId = Guid.NewGuid();

    private static Bill CreateValidBill(decimal amount = 100m, string vendor = "Dominos")
        => Bill.Create(ValidEmployeeId, DateTime.Today, amount, vendor);

    // ─── Factory — happy path ────────────────────────────────────────────────

    [Fact]
    public void Create_ValidInput_ReturnsBill()
    {
        var bill = CreateValidBill(250.50m, "Starbucks");

        Assert.Equal(ValidEmployeeId, bill.EmployeeId);
        Assert.Equal(DateTime.Today, bill.DateOfExpense);
        Assert.Equal(250.50m, bill.Amount);
        Assert.Equal("Starbucks", bill.VendorName);
        Assert.Equal(BillStatus.Approved, bill.Status);
        Assert.Null(bill.Description);
        Assert.Null(bill.ActionType);
        Assert.Null(bill.ActionBy);
    }

    [Fact]
    public void Create_WithDescription_SetsDescription()
    {
        var bill = Bill.Create(ValidEmployeeId, DateTime.Today, 100m, "Zomato", "Team lunch");
        Assert.Equal("Team lunch", bill.Description);
    }

    [Fact]
    public void Create_RoundsAmount()
    {
        var bill = Bill.Create(ValidEmployeeId, DateTime.Today, 100.555m, "Subway");
        Assert.Equal(100.56m, bill.Amount);
    }

    [Fact]
    public void Create_SanitizesVendorName()
    {
        var bill = Bill.Create(ValidEmployeeId, DateTime.Today, 100m, "<b>Dominos</b>");
        Assert.Equal("Dominos", bill.VendorName);
    }

    [Fact]
    public void Create_SanitizesDescription()
    {
        var bill = Bill.Create(ValidEmployeeId, DateTime.Today, 100m, "Dominos", "<script>alert(1)</script>Lunch");
        Assert.Equal("alert(1)Lunch", bill.Description);
    }

    [Fact]
    public void Create_NullDescription_ReturnsNull()
    {
        var bill = CreateValidBill();
        Assert.Null(bill.Description);
    }

    [Fact]
    public void Create_StripsTimeComponent()
    {
        var dateWithTime = DateTime.Today.AddHours(14).AddMinutes(30);
        var bill = Bill.Create(ValidEmployeeId, dateWithTime, 100m, "Subway");
        Assert.Equal(dateWithTime.Date, bill.DateOfExpense);
        Assert.Equal(TimeSpan.Zero, bill.DateOfExpense.TimeOfDay);
    }

    [Fact]
    public void Create_DefaultStatusIsApproved()
    {
        var bill = CreateValidBill();
        Assert.Equal(BillStatus.Approved, bill.Status);
    }

    // ─── Factory — validation failures ───────────────────────────────────────

    [Fact]
    public void Create_EmptyEmployeeId_Throws()
    {
        var ex = Assert.Throws<ArgumentException>(
            () => Bill.Create(Guid.Empty, DateTime.Today, 100m, "Dominos"));
        Assert.Contains("EmployeeId", ex.Message);
    }

    [Fact]
    public void Create_ZeroAmount_Throws()
    {
        var ex = Assert.Throws<ArgumentException>(
            () => Bill.Create(ValidEmployeeId, DateTime.Today, 0m, "Dominos"));
        Assert.Contains("greater than zero", ex.Message);
    }

    [Fact]
    public void Create_NegativeAmount_Throws()
    {
        var ex = Assert.Throws<ArgumentException>(
            () => Bill.Create(ValidEmployeeId, DateTime.Today, -50m, "Dominos"));
        Assert.Contains("greater than zero", ex.Message);
    }

    [Fact]
    public void Create_FutureDate_Throws()
    {
        var ex = Assert.Throws<ArgumentException>(
            () => Bill.Create(ValidEmployeeId, DateTime.Today.AddDays(1), 100m, "Dominos"));
        Assert.Contains("future", ex.Message);
    }

    [Fact]
    public void Create_DateTooOld_Throws()
    {
        var tooOld = DateTime.Today.AddDays(-(Bill.MaxBackDateDays + 1));
        var ex = Assert.Throws<ArgumentException>(
            () => Bill.Create(ValidEmployeeId, tooOld, 100m, "Dominos"));
        Assert.Contains($"{Bill.MaxBackDateDays} days", ex.Message);
    }

    [Fact]
    public void Create_DateAtMaxBackDateBoundary_Succeeds()
    {
        var boundary = DateTime.Today.AddDays(-Bill.MaxBackDateDays);
        var bill = Bill.Create(ValidEmployeeId, boundary, 100m, "Dominos");
        Assert.Equal(boundary, bill.DateOfExpense);
    }

    [Fact]
    public void Create_EmptyVendor_Throws()
    {
        Assert.Throws<ArgumentException>(
            () => Bill.Create(ValidEmployeeId, DateTime.Today, 100m, ""));
    }

    [Fact]
    public void Create_WhitespaceVendor_Throws()
    {
        Assert.Throws<ArgumentException>(
            () => Bill.Create(ValidEmployeeId, DateTime.Today, 100m, "   "));
    }

    // ─── AttachReceipt ───────────────────────────────────────────────────────

    [Fact]
    public void AttachReceipt_SetsFields()
    {
        var bill = CreateValidBill();
        bill.AttachReceipt("uploads/abc.jpg", "receipt.jpg");

        Assert.Equal("uploads/abc.jpg", bill.ReceiptStoragePath);
        Assert.Equal("receipt.jpg", bill.ReceiptFileName);
    }

    [Fact]
    public void AttachReceipt_TrimsWhitespace()
    {
        var bill = CreateValidBill();
        bill.AttachReceipt("  uploads/x.png  ", "  r.png  ");

        Assert.Equal("uploads/x.png", bill.ReceiptStoragePath);
        Assert.Equal("r.png", bill.ReceiptFileName);
    }

    [Fact]
    public void AttachReceipt_NullStoragePath_Throws()
    {
        var bill = CreateValidBill();
        Assert.Throws<ArgumentException>(() => bill.AttachReceipt(null!, "a.pdf"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void AttachReceipt_EmptyStoragePath_Throws(string path)
    {
        var bill = CreateValidBill();
        Assert.Throws<ArgumentException>(() => bill.AttachReceipt(path, "a.pdf"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void AttachReceipt_InvalidFileName_Throws(string name)
    {
        var bill = CreateValidBill();
        Assert.Throws<ArgumentException>(() => bill.AttachReceipt("path.pdf", name));
    }

    // ─── State transitions — AutoApprove ─────────────────────────────────────

    [Fact]
    public void AutoApprove_SetsStatusApproved()
    {
        var bill = CreateValidBill();
        bill.MarkForApproval();
        bill.AutoApprove();

        Assert.Equal(BillStatus.Approved, bill.Status);
    }

    // ─── State transitions — MarkForApproval ─────────────────────────────────

    [Fact]
    public void MarkForApproval_SetsStatusPendingApproval()
    {
        var bill = CreateValidBill();
        bill.MarkForApproval();
        Assert.Equal(BillStatus.PendingApproval, bill.Status);
    }

    // ─── State transitions — Approve ─────────────────────────────────────────

    [Fact]
    public void Approve_PendingBill_SetsApproved()
    {
        var managerId = Guid.NewGuid();
        var bill = CreateValidBill();
        bill.MarkForApproval();

        bill.Approve(managerId, "Looks good");

        Assert.Equal(BillStatus.Approved, bill.Status);
        Assert.Equal(ActionType.Manager, bill.ActionType);
        Assert.Equal(managerId, bill.ActionBy);
        Assert.Equal("Looks good", bill.ManagerComments);
    }

    [Fact]
    public void Approve_NullComments_Allowed()
    {
        var bill = CreateValidBill();
        bill.MarkForApproval();
        bill.Approve(Guid.NewGuid(), null);

        Assert.Equal(BillStatus.Approved, bill.Status);
        Assert.Null(bill.ManagerComments);
    }

    [Fact]
    public void Approve_SanitizesComments()
    {
        var bill = CreateValidBill();
        bill.MarkForApproval();
        bill.Approve(Guid.NewGuid(), "<b>OK</b>");

        Assert.Equal("OK", bill.ManagerComments);
    }

    [Fact]
    public void Approve_NotPending_Throws()
    {
        var bill = CreateValidBill();
        Assert.Throws<InvalidOperationException>(
            () => bill.Approve(Guid.NewGuid(), "OK"));
    }

    [Fact]
    public void Approve_EmptyManagerId_Throws()
    {
        var bill = CreateValidBill();
        bill.MarkForApproval();
        Assert.Throws<ArgumentException>(
            () => bill.Approve(Guid.Empty, "OK"));
    }

    // ─── State transitions — Reject ──────────────────────────────────────────

    [Fact]
    public void Reject_PendingBill_SetsRejected()
    {
        var managerId = Guid.NewGuid();
        var bill = CreateValidBill();
        bill.MarkForApproval();

        bill.Reject(managerId, "Not valid");

        Assert.Equal(BillStatus.Rejected, bill.Status);
        Assert.Equal(ActionType.Manager, bill.ActionType);
        Assert.Equal(managerId, bill.ActionBy);
        Assert.Equal("Not valid", bill.ManagerComments);
    }

    [Fact]
    public void Reject_SanitizesComments()
    {
        var bill = CreateValidBill();
        bill.MarkForApproval();
        bill.Reject(Guid.NewGuid(), "<script>xss</script>Bad receipt");
        Assert.Equal("xssBad receipt", bill.ManagerComments);
    }

    [Fact]
    public void Reject_NotPending_Throws()
    {
        var bill = CreateValidBill();
        Assert.Throws<InvalidOperationException>(
            () => bill.Reject(Guid.NewGuid(), "Reason"));
    }

    [Fact]
    public void Reject_EmptyManagerId_Throws()
    {
        var bill = CreateValidBill();
        bill.MarkForApproval();
        Assert.Throws<ArgumentException>(
            () => bill.Reject(Guid.Empty, "Reason"));
    }

    [Fact]
    public void Reject_EmptyComments_Throws()
    {
        var bill = CreateValidBill();
        bill.MarkForApproval();
        Assert.Throws<ArgumentException>(
            () => bill.Reject(Guid.NewGuid(), ""));
    }

    [Fact]
    public void Reject_WhitespaceComments_Throws()
    {
        var bill = CreateValidBill();
        bill.MarkForApproval();
        Assert.Throws<ArgumentException>(
            () => bill.Reject(Guid.NewGuid(), "   "));
    }

    // ─── State transitions — SystemReject ────────────────────────────────────

    [Fact]
    public void SystemReject_PendingBill_SetsRejected()
    {
        var bill = CreateValidBill();
        bill.MarkForApproval();
        bill.SystemReject();

        Assert.Equal(BillStatus.Rejected, bill.Status);
        Assert.Equal(ActionType.System, bill.ActionType);
        Assert.Null(bill.ActionBy);
        Assert.Contains($"{Bill.StalePendingDays} days", bill.ManagerComments);
    }

    [Fact]
    public void SystemReject_NotPending_Throws()
    {
        var bill = CreateValidBill();
        Assert.Throws<InvalidOperationException>(() => bill.SystemReject());
    }

    // ─── IsActionable ────────────────────────────────────────────────────────

    [Fact]
    public void IsActionable_PendingApproval_ReturnsTrue()
    {
        var bill = CreateValidBill();
        bill.MarkForApproval();
        Assert.True(bill.IsActionable);
    }

    [Fact]
    public void IsActionable_Approved_ReturnsFalse()
    {
        var bill = CreateValidBill();
        Assert.False(bill.IsActionable);
    }

    [Fact]
    public void IsActionable_Rejected_ReturnsFalse()
    {
        var bill = CreateValidBill();
        bill.MarkForApproval();
        bill.Reject(Guid.NewGuid(), "No");
        Assert.False(bill.IsActionable);
    }

    // ─── Constants ───────────────────────────────────────────────────────────

    [Fact]
    public void MaxBackDateDays_Is30()
    {
        Assert.Equal(30, Bill.MaxBackDateDays);
    }

    [Fact]
    public void StalePendingDays_Is30()
    {
        Assert.Equal(30, Bill.StalePendingDays);
    }
}
