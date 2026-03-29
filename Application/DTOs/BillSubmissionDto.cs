namespace MealPilot.Application.DTOs;

public class BillSubmissionDto
{
    public Guid EmployeeId { get; set; }
    public DateTime DateOfExpense { get; set; }
    public decimal Amount { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Stream? ReceiptStream { get; set; }
    public string? ReceiptFileName { get; set; }
}
