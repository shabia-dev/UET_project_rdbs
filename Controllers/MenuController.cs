using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantOperations.Data;
using RestaurantOperations.Models;

namespace RestaurantOperations.Controllers;

[Authorize]
public class MenuController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.MenuItems.OrderBy(x => x.Category).ThenBy(x => x.Name).ToListAsync());

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Save(MenuItem model)
    {
        if (!ModelState.IsValid) return RedirectToAction(nameof(Index));
        if (model.Id == 0) db.MenuItems.Add(model);
        else db.MenuItems.Update(model);
        await db.SaveChangesAsync();
        TempData["Success"] = "Menu item saved.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await db.MenuItems.FindAsync(id);
        if (item != null) { item.IsAvailable = false; await db.SaveChangesAsync(); }
        TempData["Success"] = "Menu item marked unavailable.";
        return RedirectToAction(nameof(Index));
    }
}
