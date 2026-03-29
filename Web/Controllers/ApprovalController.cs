using MealPilot.Application.Interfaces;
using MealPilot.Web.Authorization;
using MealPilot.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MealPilot.Web.Controllers;

public class ApprovalController : BaseController
{
    private const int PageSize = 25;

    private readonly IApprovalService _approvalService;

    public ApprovalController(IApprovalService approvalService)
    {
        _approvalService = approvalService;
    }

    [HttpGet]
    [Authorize(Policy = Policies.CanViewAllBills)]
    public async Task<IActionResult> Index(int page = 1)
    {
        page = Math.Max(1, page);
        var paged = await _approvalService.GetPendingBillsAsync(page, PageSize);

        return View(new ApprovalViewModel
        {
            PendingBills = paged.Items,
            Page         = paged.Page,
            TotalPages   = paged.TotalPages,
            TotalCount   = paged.TotalCount
        });
    }

    [HttpPost]
    [Authorize(Policy = Policies.CanApproveBills)]
    public async Task<IActionResult> Approve(ApprovalActionViewModel model)
    {
        var result = await _approvalService.ApproveBillAsync(model.BillId, CurrentUserId, model.Comments);
        return RedirectWithResult(result, nameof(Index));
    }

    [HttpPost]
    [Authorize(Policy = Policies.CanApproveBills)]
    public async Task<IActionResult> Reject(ApprovalActionViewModel model)
    {
        var result = await _approvalService.RejectBillAsync(
            model.BillId, CurrentUserId, model.Comments ?? string.Empty);
        return RedirectWithResult(result, nameof(Index));
    }
}
