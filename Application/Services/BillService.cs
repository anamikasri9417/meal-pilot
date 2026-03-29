using MealPilot.Application.DTOs;
using MealPilot.Application.Extensions;
using MealPilot.Application.Interfaces;
using MealPilot.Application.Strategies;
using MealPilot.Domain.Interfaces;
using MealPilot.Domain.Utilities;
using Microsoft.Extensions.Logging;

namespace MealPilot.Application.Services;

public class BillService : IBillService
{
    private readonly IBillRepository _billRepository;
    private readonly IUserRepository _userRepository;
    private readonly IFileStorageService _fileStorage;
    private readonly IBillApprovalStrategy _approvalStrategy;
    private readonly IAppConfigurationService _config;
    private readonly ILogger<BillService> _logger;

    public BillService(
        IBillRepository billRepository,
        IUserRepository userRepository,
        IFileStorageService fileStorage,
        IBillApprovalStrategy approvalStrategy,
        IAppConfigurationService config,
        ILogger<BillService> logger)
    {
        _billRepository = billRepository;
        _userRepository = userRepository;
        _fileStorage = fileStorage;
        _approvalStrategy = approvalStrategy;
        _config = config;
        _logger = logger;
    }

    public async Task<OperationResult<BillResponseDto>> SubmitBillAsync(BillSubmissionDto dto)
    {
        _logger.LogInformation(
            "Bill submission — User {UserId}, Amount ₹{Amount}, Date {Date}",
            dto.EmployeeId, dto.Amount, dto.DateOfExpense);

        var user = await _userRepository.GetByIdAsync(dto.EmployeeId);
        if (user is null)
            return OperationResult<BillResponseDto>.Fail("User not found.");

        Domain.Entities.Bill bill;
        try
        {
            bill = Domain.Entities.Bill.Create(
                dto.EmployeeId, dto.DateOfExpense, dto.Amount, dto.VendorName, dto.Description);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning("Bill validation failed: {Message}", ex.Message);
            return OperationResult<BillResponseDto>.Fail(ex.Message);
        }

        if (dto.ReceiptStream is null or { Length: 0 } || string.IsNullOrEmpty(dto.ReceiptFileName))
        {
            _logger.LogWarning("Bill submission rejected — missing receipt for User {Id}", dto.EmployeeId);
            return OperationResult<BillResponseDto>.Fail("A receipt image or PDF must be attached as proof.");
        }

        try
        {
            var (storagePath, originalName) = await _fileStorage.SaveAsync(dto.ReceiptStream, dto.ReceiptFileName);
            bill.AttachReceipt(storagePath, originalName);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Receipt rejected for User {Id}: {Reason}", dto.EmployeeId, ex.Message);
            return OperationResult<BillResponseDto>.Fail(ex.Message);
        }

        var dailyTotal    = await _billRepository.GetDailyTotalAsync(dto.EmployeeId, dto.DateOfExpense);
        var needsApproval = await _approvalStrategy.RequiresApprovalAsync(bill, dailyTotal);

        if (needsApproval)
            bill.MarkForApproval();
        else
            bill.AutoApprove();

        await _billRepository.AddAsync(bill);

        _logger.LogInformation("Bill {BillId} created with status {Status}", bill.Id, bill.Status);

        var limit    = _config.GetDailyLimit();
        var newTotal = Money.Add(dailyTotal, bill.Amount);
        var message = needsApproval
            ? $"Bill exceeds the daily limit of ₹{limit:N0} (today's total: ₹{newTotal:N0}). Sent for manager approval."
            : $"Bill auto-approved. Today's total: ₹{newTotal:N0} (limit: ₹{limit:N0}).";

        var saved = await _billRepository.GetByIdAsync(bill.Id);
        return OperationResult<BillResponseDto>.Ok(saved!.ToResponseDto(_fileStorage), message);
    }

    public async Task<PagedResult<BillResponseDto>> GetEmployeeBillsAsync(
        Guid employeeId, Domain.Enums.BillStatus? statusFilter = null, int page = 1, int pageSize = 10)
    {
        var (bills, totalCount) = await _billRepository.GetByEmployeeIdPagedAsync(employeeId, statusFilter, page, pageSize);
        return new PagedResult<BillResponseDto>(bills.ToResponseDtos(_fileStorage), totalCount, page, pageSize);
    }

    public async Task<DailyStatsDto> GetDailyStatsAsync(Guid employeeId, DateTime forDate)
    {
        var total = await _billRepository.GetDailyTotalAsync(employeeId, forDate);
        return new DailyStatsDto
        {
            Date       = forDate,
            TotalSpent = total,
            DailyLimit = _config.GetDailyLimit()
        };
    }
}
