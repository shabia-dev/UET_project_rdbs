using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RestaurantOperations.Data;
using RestaurantOperations.Models;
using RestaurantOperations.ViewModels;

namespace RestaurantOperations.Controllers;

[Authorize]
public class OrdersController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index() =>
        View(await db.Orders.Include(x => x.Items).OrderByDescending(x => x.CreatedAt).ToListAsync());

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadMenu();
        return View(new CreateOrderViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateOrderViewModel model)
    {
        if (!ModelState.IsValid) { await LoadMenu(); return View(model); }
        var item = await db.MenuItems.FindAsync(model.MenuItemId);
        if (item == null || !item.IsAvailable)
        {
            ModelState.AddModelError(nameof(model.MenuItemId), "Choose an available menu item.");
            await LoadMenu(); return View(model);
        }

        var order = new Order
        {
            CustomerName = model.CustomerName,
            OrderType = model.OrderType,
            Status = "Pending",
            CreatedAt = DateTime.UtcNow,
            Total = item.Price * model.Quantity
        };
        order.Items.Add(new OrderItem { MenuItemId = item.Id, Quantity = model.Quantity, UnitPrice = item.Price });
        db.Orders.Add(order);
        await db.SaveChangesAsync();
        TempData["Success"] = "Order created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, string status)
    {
        var allowed = new[] { "Pending", "Preparing", "Ready", "Completed", "Cancelled" };
        if (!allowed.Contains(status)) return BadRequest();
        var order = await db.Orders.FindAsync(id);
        if (order == null) return NotFound();
        order.Status = status;
        await db.SaveChangesAsync();
        TempData["Success"] = $"Order #{id} updated.";
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadMenu() =>
        ViewBag.MenuItems = new SelectList(await db.MenuItems.Where(x => x.IsAvailable).OrderBy(x => x.Name).ToListAsync(), "Id", "Name");
}
