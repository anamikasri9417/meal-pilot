using MealPilot.Application.DTOs;
using MealPilot.Domain.Enums;

namespace MealPilot.Application.Interfaces;

public interface IBillService
{
    Task<OperationResult<BillResponseDto>> SubmitBillAsync(BillSubmissionDto dto);
    Task<PagedResult<BillResponseDto>> GetEmployeeBillsAsync(Guid employeeId, BillStatus? statusFilter = null, int page = 1, int pageSize = 10);
    Task<DailyStatsDto> GetDailyStatsAsync(Guid employeeId, DateTime forDate);
}
