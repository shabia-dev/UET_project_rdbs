using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantOperations.Data;
using RestaurantOperations.Models;
using RestaurantOperations.ViewModels;

namespace RestaurantOperations.Controllers;

[AllowAnonymous]
public class HomeController(AppDbContext db) : Controller
{
    // Public homepage
    public async Task<IActionResult> Index()
    {
        var featuredItems = await db.MenuItems
            .Where(x => x.IsAvailable)
            .OrderBy(x => x.Category)
            .Take(6)
            .ToListAsync();

        return View(featuredItems);
    }

    // Full public menu
    public async Task<IActionResult> Menu()
    {
        var items = await db.MenuItems
            .Where(x => x.IsAvailable)
            .OrderBy(x => x.Category)
            .ThenBy(x => x.Name)
            .ToListAsync();

        return View(items);
    }

    // Reservation form
    [HttpGet]
    public IActionResult Reservations()
    {
    return View(new Reservation
    {
        ReservationAt = DateTime.Now.AddDays(1),
        GuestCount = 2
    });
    }

    // Save a public reservation
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BookReservation(Reservation model)
    {
        if (model.ReservationAt <= DateTime.Now ||
            model.GuestCount < 1 ||
            model.GuestCount > 30)
        {
            ModelState.AddModelError(
                "",
                "Choose a future date and a guest count between 1 and 30.");
        }

        if (!ModelState.IsValid)
        {
            return View("Reservations", model);
        }

        model.Status = "Booked";

        db.Reservations.Add(model);
        await db.SaveChangesAsync();

        TempData["ReservationSuccess"] =
            "Your reservation request has been recorded.";

        return RedirectToAction(nameof(Reservations));
    }

    // Cart page
    [HttpGet]
    public IActionResult Cart()
    {
        return View();
    }

    // Customer checkout page
    [HttpGet]
    public IActionResult Checkout()
    {
        return View(new PublicCheckoutViewModel());
    }

    // Save a customer order
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PlaceOrder(
        PublicCheckoutViewModel model)
    {
        var validOrderTypes = new[] { "Dine-in", "Takeaway", "Delivery" };

        if (!validOrderTypes.Contains(model.OrderType))
        {
            ModelState.AddModelError(
                nameof(model.OrderType),
                "Choose a valid order type.");
        }

        if (model.OrderType == "Delivery" &&
            string.IsNullOrWhiteSpace(model.DeliveryAddress))
        {
            ModelState.AddModelError(
                nameof(model.DeliveryAddress),
                "A delivery address is required.");
        }


    if (model.Items == null || model.Items.Count == 0)
    {
    ModelState.AddModelError("", "Your cart is empty.");
    return View("Checkout", model);
    }

        if (!ModelState.IsValid)
        {
            return View("Checkout", model);
        }

        // Combine duplicate menu items.
        var requestedItems = model.Items
            .GroupBy(x => x.MenuItemId)
            .Select(group => new
            {
                MenuItemId = group.Key,
                Quantity = group.Sum(x => x.Quantity)
            })
            .ToList();

        if (requestedItems.Any(x => x.Quantity > 50))
        {
            ModelState.AddModelError(
                "",
                "The maximum quantity for an item is 50.");

            return View("Checkout", model);
        }

        // Retrieve current prices and availability from the database.
        var menuItems = await db.MenuItems
            .Where(x => x.IsAvailable &&
                        requestedItems.Select(i => i.MenuItemId)
                            .Contains(x.Id))
            .ToListAsync();

        if (menuItems.Count != requestedItems.Count)
        {
            ModelState.AddModelError(
                "",
                "One or more selected menu items are unavailable.");

            return View("Checkout", model);
        }

        var order = new Order
        {
            CustomerName = model.CustomerName.Trim(),
            CustomerPhone = model.CustomerPhone.Trim(),
            OrderType = model.OrderType,
            DeliveryAddress = model.OrderType == "Delivery"
                ? model.DeliveryAddress?.Trim()
                : null,
            Status = "Pending",
            CreatedAt = DateTime.UtcNow
        };

        foreach (var requested in requestedItems)
        {
            var menuItem = menuItems.First(
                x => x.Id == requested.MenuItemId);

            order.Items.Add(new OrderItem
            {
                MenuItemId = menuItem.Id,
                Quantity = requested.Quantity,
                UnitPrice = menuItem.Price
            });
        }

        order.Total = order.Items.Sum(
            x => x.Quantity * x.UnitPrice);

        db.Orders.Add(order);

        await db.SaveChangesAsync();

        return RedirectToAction(
            nameof(OrderConfirmation),
            new { id = order.Id });
    }

    // Customer order confirmation
    [HttpGet]
    public async Task<IActionResult> OrderConfirmation(int id)
    {
        var order = await db.Orders
            .Include(x => x.Items)
            .ThenInclude(x => x.MenuItem)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (order == null)
        {
            return NotFound();
        }

        return View(order);
    }
}