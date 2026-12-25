using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantOperations.Data;
using RestaurantOperations.Models;

namespace RestaurantOperations.Controllers;

[Authorize(Policy = "AdminOnly")]
public class StaffController(AppDbContext db, IPasswordHasher<UserAccount> hasher) : Controller
{
    public async Task<IActionResult> Index() => View(await db.UserAccounts.OrderBy(x => x.FullName).ToListAsync());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string fullName, string email, string password, string role)
    {
        if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password) || password.Length < 8 ||
            !new[] { "Admin", "Staff" }.Contains(role))
        {
            TempData["Error"] = "Enter a name, valid email, password of at least 8 characters and a valid role.";
            return RedirectToAction(nameof(Index));
        }
        if (await db.UserAccounts.AnyAsync(x => x.Email == email))
        {
            TempData["Error"] = "That email already has an account.";
            return RedirectToAction(nameof(Index));
        }
        var user = new UserAccount { FullName = fullName.Trim(), Email = email.Trim(), Role = role, IsActive = true };
        user.PasswordHash = hasher.HashPassword(user, password);
        db.UserAccounts.Add(user);
        await db.SaveChangesAsync();
        TempData["Success"] = "Staff account created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int id)
    {
        var user = await db.UserAccounts.FindAsync(id);
        if (user != null && user.Id.ToString() != User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value)
        {
            user.IsActive = !user.IsActive;
            await db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
