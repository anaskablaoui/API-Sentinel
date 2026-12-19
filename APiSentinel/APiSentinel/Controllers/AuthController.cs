
using APiSentinel.Services;
using APiSentinel.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace APiSentinel.Controllers;

[Authorize]
public class AuthController : Controller
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    // Display login page
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    // Process login
    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(
        LoginViewModel model,
        string? returnUrl = null)
    {
        if (!ModelState.IsValid)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View(model);
        }

        string? token = await _authService.LoginAsync(model);

        if (token == null)
        {
            ModelState.AddModelError(
                string.Empty,
                "Invalid email or password."
            );

            ViewData["ReturnUrl"] = returnUrl;
            return View(model);
        }

        Response.Cookies.Append("ApiSentinelAuth", token, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Lax,
            Expires = DateTimeOffset.UtcNow.AddMinutes(60),
            IsEssential = true
        });

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RedirectToAction("Index", "Dashboard");
    }

    // Display registration page
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    // Process registration
    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        bool registered = await _authService.RegisterAsync(model);

        if (!registered)
        {
            ModelState.AddModelError(
                nameof(model.Email),
                "This email is already registered."
            );

            return View(model);
        }

        TempData["SuccessMessage"] =
            "Your account has been created. You can now log in.";

        return RedirectToAction(nameof(Login));
    }

    // Logout
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        Response.Cookies.Delete("ApiSentinelAuth");

        return RedirectToAction(nameof(Login));
    }
}
