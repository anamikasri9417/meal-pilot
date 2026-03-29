using MealPilot.Application.DTOs;
using MealPilot.Application.Extensions;
using MealPilot.Application.Interfaces;
using MealPilot.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace MealPilot.Application.Services;

public class ApprovalService : IApprovalService
{
    private readonly IBillRepository _billRepository;
    private readonly IFileStorageService _fileStorage;
    private readonly ILogger<ApprovalService> _logger;

    public ApprovalService(
        IBillRepository billRepository,
        IFileStorageService fileStorage,
        ILogger<ApprovalService> logger)
    {
        _billRepository = billRepository;
        _fileStorage = fileStorage;
        _logger = logger;
    }

    public async Task<PagedResult<BillResponseDto>> GetPendingBillsAsync(int page = 1, int pageSize = 10)
    {
        var (bills, totalCount) = await _billRepository.GetPendingBillsPagedAsync(page, pageSize);
        return new PagedResult<BillResponseDto>(bills.ToResponseDtos(_fileStorage), totalCount, page, pageSize);
    }

    public async Task<OperationResult<BillResponseDto>> ApproveBillAsync(Guid billId, Guid managerId, string? comments)
    {
        var bill = await _billRepository.GetByIdAsync(billId);
        if (bill is null)
            return OperationResult<BillResponseDto>.Fail("Bill not found.");

        try
        {
            bill.Approve(managerId, comments);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Approve failed for Bill {BillId}: {Reason}", billId, ex.Message);
            return OperationResult<BillResponseDto>.Fail(ex.Message);
        }

        await _billRepository.UpdateAsync(bill);
        _logger.LogInformation("Bill {BillId} approved by manager {ManagerId}", billId, managerId);
        return OperationResult<BillResponseDto>.Ok(bill.ToResponseDto(_fileStorage), "Bill approved successfully.");
    }

    public async Task<OperationResult<BillResponseDto>> RejectBillAsync(Guid billId, Guid managerId, string comments)
    {
        var bill = await _billRepository.GetByIdAsync(billId);
        if (bill is null)
            return OperationResult<BillResponseDto>.Fail("Bill not found.");

        try
        {
            bill.Reject(managerId, comments);
        }
        catch (Exception ex) when (ex is InvalidOperationException or ArgumentException)
        {
            _logger.LogWarning("Reject failed for Bill {BillId}: {Reason}", billId, ex.Message);
            return OperationResult<BillResponseDto>.Fail(ex.Message);
        }

        await _billRepository.UpdateAsync(bill);
        _logger.LogInformation("Bill {BillId} rejected by manager {ManagerId}", billId, managerId);
        return OperationResult<BillResponseDto>.Ok(bill.ToResponseDto(_fileStorage), "Bill rejected.");
    }
}
