using APiSentinel.Data;
using APiSentinel.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APiSentinel.Controllers;

public sealed class AccountController(ApiMonitoringContext context) : Controller
{
    [HttpGet] public IActionResult Index() => View();

    [AllowAnonymous]
    [HttpGet] public IActionResult Login() => View();

    [AllowAnonymous]
    [HttpGet] public IActionResult Register() => View();

    [AllowAnonymous]
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Login(AccountLoginInputModel input)
    {
        if (!ModelState.IsValid) return View(input);
        return StatusCode(StatusCodes.Status501NotImplemented, "Authentication is not configured. Register ASP.NET Core authentication and a password verification service before enabling login.");
    }

    [AllowAnonymous]
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Register(AccountRegistrationInputModel input)
    {
        if (!ModelState.IsValid) return View(input);
        return StatusCode(StatusCodes.Status501NotImplemented, "Authentication is not configured. Register an account service and password hashing implementation before enabling registration.");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Logout() => StatusCode(StatusCodes.Status501NotImplemented, "Authentication is not configured; no sign-in session can be terminated.");
}
