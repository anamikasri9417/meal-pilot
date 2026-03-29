using System.Security.Claims;
using MealPilot.Domain.Interfaces;
using MealPilot.Web.Authorization;
using MealPilot.Web.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace MealPilot.Web.Controllers;

public class AccountController : Controller
{
    private readonly IUserRepository _userRepository;
    private readonly IConfiguration _configuration;

    public AccountController(IUserRepository userRepository, IConfiguration configuration)
    {
        _userRepository = userRepository;
        _configuration  = configuration;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return Redirect(returnUrl ?? GetHomeForRole());

        ViewBag.ReturnUrl = returnUrl;
        return View(new LoginViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        if (!ModelState.IsValid)
            return View(model);

        var expectedPassword = _configuration["DemoLogin:Password"] ?? string.Empty;
        if (string.IsNullOrEmpty(expectedPassword) ||
            !string.Equals(expectedPassword, model.Password, StringComparison.Ordinal))
        {
            ModelState.AddModelError(string.Empty, "Invalid employee code or password.");
            return View(model);
        }

        var user = await _userRepository.GetByEmployeeCodeWithRolesAsync(model.EmployeeCode);
        if (user is null)
        {
            ModelState.AddModelError(string.Empty, "Invalid employee code or password.");
            return View(model);
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name,           user.Name),
            new("EmployeeCode",            user.EmployeeCode)
        };

        foreach (var role in user.Roles)
            claims.Add(new Claim(ClaimTypes.Role, role.Role));

        var identity  = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties
            {
                IsPersistent  = true,
                ExpiresUtc    = DateTimeOffset.UtcNow.AddHours(8)
            });

        var destination = !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? returnUrl
            : GetHomeForRole(user.Roles.Select(r => r.Role));

        return Redirect(destination);
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    private string GetHomeForRole() =>
        User.IsInRole(Roles.Manager) ? "/Approval" : "/Bill/Submit";

    private static string GetHomeForRole(IEnumerable<string> roles) =>
        roles.Contains(Roles.Manager) ? "/Approval" : "/Bill/Submit";
}
