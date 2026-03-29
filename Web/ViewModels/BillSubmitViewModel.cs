using System.ComponentModel.DataAnnotations;
using MealPilot.Domain.Entities;
using MealPilot.Web.Validation;

namespace MealPilot.Web.ViewModels;

public class BillSubmitViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Date of expense is required.")]
    [DataType(DataType.Date)]
    [Display(Name = "Date of Expense")]
    public DateTime DateOfExpense { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Amount is required.")]
    [Range(0.01, 999999.99, ErrorMessage = "Amount must be between ₹0.01 and ₹9,99,999.99.")]
    [Display(Name = "Bill Amount (₹)")]
    public decimal Amount { get; set; }

    [Required(ErrorMessage = "Vendor name is required.")]
    [StringLength(300, ErrorMessage = "Vendor name is too long.")]
    [Display(Name = "Vendor / Restaurant")]
    public string VendorName { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Description must not exceed 500 characters.")]
    [Display(Name = "Description / Notes")]
    public string? Description { get; set; }

    // Receipt required enforced in Validate() (not [Required] — hidden file input + HTML5 required breaks browsers).
    [AllowedFileTypes(".jpg", ".jpeg", ".png", ".webp", ".gif", ".pdf",
        ErrorMessage = "Only JPG, PNG, WEBP, GIF, or PDF files are accepted.")]
    [MaxFileSize(5 * 1024 * 1024,
        ErrorMessage = "Receipt file must not exceed 5 MB.")]
    [Display(Name = "Receipt / Proof of Expense")]
    public IFormFile? Receipt { get; set; }

    /// <summary>Server-staged receipt from a prior POST (file inputs cannot be repopulated by the browser).</summary>
    public string? RetainedReceiptToken { get; set; }

    public string? RetainedReceiptFileName { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var hasNewUpload = Receipt is { Length: > 0 };
        var hasRetained  = !string.IsNullOrWhiteSpace(RetainedReceiptToken);
        if (!hasNewUpload && !hasRetained)
            yield return new ValidationResult(
                "A receipt image or PDF is required as proof of the expense.",
                new[] { nameof(Receipt) });

        if (DateOfExpense.Date > DateTime.Today)
            yield return new ValidationResult("Date of expense cannot be in the future.", new[] { nameof(DateOfExpense) });

        var earliest = DateTime.Today.AddDays(-Bill.MaxBackDateDays);
        if (DateOfExpense.Date < earliest)
            yield return new ValidationResult(
                $"Bills older than {Bill.MaxBackDateDays} days cannot be submitted. Earliest allowed: {earliest:dd MMM yyyy}.",
                new[] { nameof(DateOfExpense) });
    }
}
