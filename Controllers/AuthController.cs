using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantOperations.Data;
using RestaurantOperations.Models;
using RestaurantOperations.Services;
using RestaurantOperations.ViewModels;

namespace RestaurantOperations.Controllers;

public class AuthController(
    AppDbContext db,
    IPasswordHasher<UserAccount> hasher,
    IOtpService otpService) : Controller
{
    [HttpGet]
    public IActionResult Login() => User.Identity?.IsAuthenticated == true
        ? RedirectToAction("Index", "Dashboard") : View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var user = await db.UserAccounts.SingleOrDefaultAsync(x => x.Email == model.Email);
        if (user == null || !user.IsActive ||
            hasher.VerifyHashedPassword(user, user.PasswordHash, model.Password) == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError("", "Email or password is incorrect.");
            return View(model);
        }

        try
        {
            await otpService.CreateOrResendAsync(user);
            HttpContext.Session.SetInt32("PendingUserId", user.Id);
            return RedirectToAction(nameof(Verify));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(model);
        }
    }

    [HttpGet]
    public IActionResult Verify()
    {
        if (HttpContext.Session.GetInt32("PendingUserId") == null) return RedirectToAction(nameof(Login));
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Verify(OtpViewModel model)
    {
        var userId = HttpContext.Session.GetInt32("PendingUserId");
        if (userId == null) return RedirectToAction(nameof(Login));
        if (!ModelState.IsValid) return View(model);

        var result = await otpService.VerifyAsync(userId.Value, model.Code);
        if (!result.Success)
        {
            ModelState.AddModelError("", result.Message);
            if (result.Message.Contains("sign in again") || result.Message.Contains("expired"))
                HttpContext.Session.Remove("PendingUserId");
            return View(model);
        }

        var user = await db.UserAccounts.FindAsync(userId.Value);
        if (user == null || !user.IsActive) return RedirectToAction(nameof(Login));

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));
        HttpContext.Session.Remove("PendingUserId");
        return RedirectToAction("Index", "Dashboard");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Resend()
    {
        var userId = HttpContext.Session.GetInt32("PendingUserId");
        if (userId == null) return RedirectToAction(nameof(Login));
        var user = await db.UserAccounts.FindAsync(userId.Value);
        if (user == null) return RedirectToAction(nameof(Login));
        try
        {
            await otpService.CreateOrResendAsync(user);
            TempData["Success"] = "A new code has been sent.";
        }
        catch (InvalidOperationException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Verify));
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    public IActionResult AccessDenied() => View();
}
