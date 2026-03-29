using System.ComponentModel.DataAnnotations;
using MealPilot.Application.DTOs;

namespace MealPilot.Web.ViewModels;

public class ApprovalViewModel
{
    public IReadOnlyList<BillResponseDto> PendingBills { get; set; } = Array.Empty<BillResponseDto>();
    public int Page { get; set; } = 1;
    public int TotalPages { get; set; } = 1;
    public int TotalCount { get; set; }
    public bool HasPrevious => Page > 1;
    public bool HasNext => Page < TotalPages;
}

public class ApprovalActionViewModel
{
    [Required]
    public Guid BillId { get; set; }

    [StringLength(500, ErrorMessage = "Comment must not exceed 500 characters.")]
    public string? Comments { get; set; }
}
