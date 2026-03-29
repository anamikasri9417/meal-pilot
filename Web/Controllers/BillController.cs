using MealPilot.Application.DTOs;
using MealPilot.Application.Interfaces;
using MealPilot.Domain.Enums;
using MealPilot.Infrastructure.Services;
using MealPilot.Web.Authorization;
using MealPilot.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MealPilot.Web.Controllers;

public class BillController : BaseController
{
    private const int PageSize = 25;

    private readonly IBillService _billService;
    private readonly IPendingReceiptStash _pendingReceipts;

    public BillController(IBillService billService, IPendingReceiptStash pendingReceipts)
    {
        _billService       = billService;
        _pendingReceipts = pendingReceipts;
    }

    [HttpGet]
    [Authorize(Policy = Policies.CanSubmitBills)]
    public IActionResult Submit() =>
        View(new BillSubmitViewModel { DateOfExpense = DateTime.Today });

    [HttpPost]
    [Authorize(Policy = Policies.CanSubmitBills)]
    public async Task<IActionResult> Submit(BillSubmitViewModel model)
    {
        var userId = CurrentUserId;

        if (!ModelState.IsValid)
        {
            await TryStageReceiptAfterNonReceiptErrorsAsync(model, userId);
            return View(model);
        }

        Stream? receiptStream = null;
        try
        {
            if (model.Receipt is { Length: > 0 })
            {
                if (!string.IsNullOrEmpty(model.RetainedReceiptToken))
                    _pendingReceipts.Delete(userId, model.RetainedReceiptToken);

                var token = await _pendingReceipts.StageAsync(userId, model.Receipt);
                if (token is null)
                {
                    ModelState.AddModelError(nameof(model.Receipt), "Could not read the receipt file. Try again.");
                    await TryStageReceiptAfterNonReceiptErrorsAsync(model, userId);
                    return View(model);
                }

                model.RetainedReceiptToken    = token;
                model.RetainedReceiptFileName = Path.GetFileName(model.Receipt.FileName);
            }

            if (string.IsNullOrEmpty(model.RetainedReceiptToken) ||
                !_pendingReceipts.TryOpenRead(userId, model.RetainedReceiptToken, out receiptStream, out var receiptFileName))
            {
                ModelState.AddModelError(
                    nameof(model.Receipt),
                    "Your receipt could not be loaded. Please attach it again.");
                model.RetainedReceiptToken    = null;
                model.RetainedReceiptFileName = null;
                return View(model);
            }

            var dto = new BillSubmissionDto
            {
                EmployeeId      = userId,
                DateOfExpense   = model.DateOfExpense,
                Amount          = model.Amount,
                VendorName      = model.VendorName,
                Description     = model.Description,
                ReceiptStream   = receiptStream,
                ReceiptFileName = receiptFileName
            };

            var result = await _billService.SubmitBillAsync(dto);

            if (!result.Success)
                return ViewWithErrors(result, model);

            _pendingReceipts.Delete(userId, model.RetainedReceiptToken!);
            TempData["SuccessMessage"] = result.Message;
            return RedirectToAction(nameof(MyBills));
        }
        finally
        {
            receiptStream?.Dispose();
        }
    }

    private bool ReceiptFieldHasErrors(string key) =>
        ModelState.TryGetValue(key, out var entry) && entry.Errors.Count > 0;

    private async Task TryStageReceiptAfterNonReceiptErrorsAsync(BillSubmitViewModel model, Guid userId)
    {
        if (ReceiptFieldHasErrors(nameof(model.Receipt)))
            return;
        if (model.Receipt is not { Length: > 0 })
            return;
        if (!string.IsNullOrEmpty(model.RetainedReceiptToken))
            _pendingReceipts.Delete(userId, model.RetainedReceiptToken);

        var token = await _pendingReceipts.StageAsync(userId, model.Receipt);
        if (token is null)
            return;

        model.RetainedReceiptToken    = token;
        model.RetainedReceiptFileName = Path.GetFileName(model.Receipt.FileName);
    }

    /// <summary>Instant temp save when the user picks a file (interview-friendly: receipt survives other field errors; TTL cleanup if they never submit).</summary>
    [HttpPost]
    [Authorize(Policy = Policies.CanSubmitBills)]
    [RequestSizeLimit(10 * 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = 10 * 1024 * 1024)]
    public async Task<IActionResult> StageReceipt(IFormFile? Receipt, [FromForm] string? replaceToken)
    {
        var userId = CurrentUserId;

        if (!ReceiptUploadRules.TryValidate(Receipt, out var validationError))
            return BadRequest(new { error = validationError });

        if (!string.IsNullOrEmpty(replaceToken))
            _pendingReceipts.Delete(userId, replaceToken);

        var token = await _pendingReceipts.StageAsync(userId, Receipt!);
        if (token is null)
            return BadRequest(new { error = "Could not store the receipt. Try again." });

        return Json(new
        {
            token,
            fileName = Path.GetFileName(Receipt!.FileName)
        });
    }

    [HttpGet]
    [Authorize(Policy = Policies.CanViewOwnBills)]
    public async Task<IActionResult> MyBills(BillStatus? status, int page = 1)
    {
        page = Math.Max(1, page);
        var paged = await _billService.GetEmployeeBillsAsync(CurrentUserId, status, page, PageSize);

        return View(new BillListViewModel
        {
            EmployeeId   = CurrentUserId,
            EmployeeName = CurrentUserName,
            StatusFilter = status,
            Bills        = paged.Items,
            Page         = paged.Page,
            TotalPages   = paged.TotalPages,
            TotalCount   = paged.TotalCount
        });
    }

    [HttpGet]
    [Authorize(Policy = Policies.CanViewOwnBills)]
    public async Task<IActionResult> MyBillsJson(BillStatus? status, int page = 1)
    {
        page = Math.Max(1, page);
        var paged = await _billService.GetEmployeeBillsAsync(CurrentUserId, status, page, PageSize);

        return Json(new
        {
            items = paged.Items.Select(b => new
            {
                b.Id,
                status            = b.Status.ToString(),
                actionType        = b.ActionType?.ToString(),
                actionByName      = b.ActionByName,
                managerComments   = b.ManagerComments
            }),
            paged.Page,
            paged.TotalPages,
            paged.TotalCount
        });
    }

    [HttpGet]
    [Authorize(Policy = Policies.CanViewOwnBills)]
    public async Task<IActionResult> Stats(DateTime? date)
    {
        var stats = await _billService.GetDailyStatsAsync(CurrentUserId, date ?? DateTime.Today);
        return Json(stats);
    }
}
