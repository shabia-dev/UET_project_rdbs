
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantOperations.Data;
using RestaurantOperations.Models;
using RestaurantOperations.ViewModels;

namespace RestaurantOperations.Controllers;

[Authorize]
public class OrdersController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index() =>
        View(await db.Orders
            .Include(x => x.Items)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync());

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadMenu();
        return View(new CreateOrderViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateOrderViewModel model)
    {
        var allowedTypes = new[] { "Dine-in", "Takeaway", "Delivery" };

        if (!allowedTypes.Contains(model.OrderType))
        {
            ModelState.AddModelError(nameof(model.OrderType), "Choose a valid order type.");
        }

        if (model.Items == null || model.Items.Count == 0)
        {
            ModelState.AddModelError(nameof(model.Items), "Add at least one menu item.");
        }
        else
        {
            var requestedIds = model.Items
                .Select(x => x.MenuItemId)
                .Distinct()
                .ToList();

            var menuItems = await db.MenuItems
                .Where(x => requestedIds.Contains(x.Id) && x.IsAvailable)
                .ToListAsync();

            if (menuItems.Count != requestedIds.Count)
            {
                ModelState.AddModelError(nameof(model.Items), "One or more selected dishes are unavailable.");
            }

            var quantities = model.Items
                .GroupBy(x => x.MenuItemId)
                .Select(g => new
                {
                    MenuItemId = g.Key,
                    Quantity = g.Sum(x => x.Quantity)
                })
                .ToList();

            if (quantities.Any(x => x.Quantity > 50))
            {
                ModelState.AddModelError(nameof(model.Items), "The maximum quantity for one dish is 50.");
            }

            if (ModelState.IsValid)
            {
                var order = new Order
                {
                    CustomerName = model.CustomerName.Trim(),
                    OrderType = model.OrderType,
                    Status = "Pending",
                    CreatedAt = DateTime.UtcNow
                };

                foreach (var line in quantities)
                {
                    var menuItem = menuItems.First(x => x.Id == line.MenuItemId);

                    order.Items.Add(new OrderItem
                    {
                        MenuItemId = menuItem.Id,
                        Quantity = line.Quantity,
                        UnitPrice = menuItem.Price
                    });
                }

                order.Total = order.Items.Sum(x => x.UnitPrice * x.Quantity);

                db.Orders.Add(order);
                await db.SaveChangesAsync();

                TempData["Success"] = "Order created successfully.";
                return RedirectToAction(nameof(Index));
            }
        }
        model.Items ??= [new CreateOrderItemViewModel()];
        await LoadMenu();
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, string status)
    {
        var allowed = new[] { "Pending", "Preparing", "Ready", "Completed", "Cancelled" };

        if (!allowed.Contains(status))
            return BadRequest();

        var order = await db.Orders.FindAsync(id);

        if (order == null)
            return NotFound();

        order.Status = status;
        await db.SaveChangesAsync();

        TempData["Success"] = $"Order #{id} updated.";
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadMenu()
    {
        ViewBag.MenuItems = await db.MenuItems
            .Where(x => x.IsAvailable)
            .OrderBy(x => x.Name)
            .ToListAsync();
    }
}