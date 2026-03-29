using MealPilot.Domain.Enums;

namespace MealPilot.Application.DTOs;

public class BillResponseDto
{
    public Guid        Id               { get; set; }
    public Guid        EmployeeId       { get; set; }
    public string      EmployeeName     { get; set; } = string.Empty;
    public string      EmployeeCode     { get; set; } = string.Empty;
    public DateTime    DateOfExpense    { get; set; }
    public decimal     Amount           { get; set; }
    public string      VendorName       { get; set; } = string.Empty;
    public string?     Description      { get; set; }
    public string?     ReceiptFileName  { get; set; }
    public string?     ReceiptUrl       { get; set; }
    public BillStatus  Status           { get; set; }
    public ActionType? ActionType       { get; set; }
    public Guid?       ActionBy         { get; set; }
    public string?     ActionByName     { get; set; }
    public string?     ManagerComments  { get; set; }
    public DateTime    CreatedAt        { get; set; }
}
