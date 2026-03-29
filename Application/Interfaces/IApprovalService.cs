using MealPilot.Application.DTOs;

namespace MealPilot.Application.Interfaces;

public interface IApprovalService
{
    Task<PagedResult<BillResponseDto>> GetPendingBillsAsync(int page = 1, int pageSize = 10);
    Task<OperationResult<BillResponseDto>> ApproveBillAsync(Guid billId, Guid managerId, string? comments);
    Task<OperationResult<BillResponseDto>> RejectBillAsync(Guid billId, Guid managerId, string comments);
}
