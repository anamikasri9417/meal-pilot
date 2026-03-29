using System.Security.Claims;
using MealPilot.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace MealPilot.Web.Controllers;

public abstract class BaseController : Controller
{
    protected Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    protected string CurrentUserName =>
        User.FindFirstValue(ClaimTypes.Name) ?? string.Empty;

    protected IActionResult RedirectWithResult<T>(
        OperationResult<T> result,
        string successAction,
        string? successController = null)
    {
        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;
        return RedirectToAction(successAction, successController);
    }

    protected IActionResult ViewWithErrors<T>(OperationResult<T> result, object model)
    {
        if (!string.IsNullOrEmpty(result.Message))
            ModelState.AddModelError(string.Empty, result.Message);

        foreach (string err in result.Errors)
            ModelState.AddModelError(string.Empty, err);

        return View(model);
    }
}
