using MealPilot.Web.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MealPilot.Web.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() =>
        User.IsInRole(Roles.Manager)
            ? RedirectToAction("Index", "Approval")
            : RedirectToAction("Submit", "Bill");

    /// <summary>User-friendly page for unhandled exceptions (see <see cref="Middleware.GlobalExceptionHandlerMiddleware"/>).</summary>
    [AllowAnonymous]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult Error(int? code = null)
    {
        var status = code is >= 400 and <= 599 ? code.Value : 500;
        ViewBag.StatusCode   = status;
        ViewBag.ErrorSummary = status switch
        {
            400 => "This request could not be processed.",
            401 or 403 => "You do not have access to that resource.",
            404 => "That page or resource was not found.",
            _   => "Something went wrong on our side."
        };
        ViewData["Title"] = "Error";
        return View();
    }
}
