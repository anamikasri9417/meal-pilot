using MealPilot.Application.DTOs;
using MealPilot.Domain.Enums;

namespace MealPilot.Web.ViewModels;

public class BillListViewModel
{
    public Guid EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public BillStatus? StatusFilter { get; set; }
    public IReadOnlyList<BillResponseDto> Bills { get; set; } = Array.Empty<BillResponseDto>();
    public int Page { get; set; } = 1;
    public int TotalPages { get; set; } = 1;
    public int TotalCount { get; set; }
    public bool HasPrevious => Page > 1;
    public bool HasNext => Page < TotalPages;
}
