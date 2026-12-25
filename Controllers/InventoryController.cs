using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantOperations.Data;
using RestaurantOperations.Models;

namespace RestaurantOperations.Controllers;

[Authorize]
public class InventoryController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.Ingredients.OrderBy(x => x.Name).ToListAsync());

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Save(Ingredient model)
    {
        if (!ModelState.IsValid) return RedirectToAction(nameof(Index));
        if (model.Id == 0) db.Ingredients.Add(model); else db.Ingredients.Update(model);
        await db.SaveChangesAsync();
        TempData["Success"] = "Inventory item saved.";
        return RedirectToAction(nameof(Index));
    }
}
