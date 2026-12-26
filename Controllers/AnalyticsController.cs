using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantOperations.Data;

namespace RestaurantOperations.Controllers;

[Authorize]
public class AnalyticsController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        // Last 30 days, including today
        var start = DateTime.Today.AddDays(-29);
        var end = DateTime.Today.AddDays(1);

        // Retrieve all orders in the reporting period
        var periodOrders = await db.Orders
            .Where(x => x.CreatedAt >= start &&
                        x.CreatedAt < end)
            .ToListAsync();

        // Exclude cancelled orders from sales calculations
        var salesOrders = periodOrders
            .Where(x => x.Status != "Cancelled")
            .ToList();

        ViewBag.Revenue = salesOrders.Sum(x => x.Total);
        ViewBag.OrderCount = salesOrders.Count;

        ViewBag.AverageOrder = salesOrders.Count == 0
            ? 0m
            : salesOrders.Average(x => x.Total);

        // Order status statistics
        ViewBag.CompletedCount =
            periodOrders.Count(x => x.Status == "Completed");

        ViewBag.PendingCount =
            periodOrders.Count(x => x.Status == "Pending");

        ViewBag.PreparingCount =
            periodOrders.Count(x => x.Status == "Preparing");

        ViewBag.ReadyCount =
            periodOrders.Count(x => x.Status == "Ready");

        ViewBag.CancelledCount =
            periodOrders.Count(x => x.Status == "Cancelled");

        // Daily revenue chart
        ViewBag.DailyLabels = Enumerable.Range(0, 30)
            .Select(i => start.AddDays(i).ToString("dd MMM"))
            .ToArray();

        ViewBag.DailyValues = Enumerable.Range(0, 30)
            .Select(i =>
            {
                var day = start.AddDays(i).Date;

                return salesOrders
                    .Where(x => x.CreatedAt.Date == day)
                    .Sum(x => x.Total);
            })
            .ToArray();

        // Top-selling items across all non-cancelled orders
        var topItems =
            from item in db.OrderItems
            join order in db.Orders
                on item.OrderId equals order.Id
            join menu in db.MenuItems
                on item.MenuItemId equals menu.Id
            where order.Status != "Cancelled"
            group item by menu.Name into grouped
            select new
            {
                Name = grouped.Key,
                Quantity = grouped.Sum(x => x.Quantity),
                Revenue = grouped.Sum(x => x.Quantity * x.UnitPrice)
            };

        ViewBag.TopItems = await topItems
            .OrderByDescending(x => x.Quantity)
            .Take(8)
            .ToListAsync();

        return View();
    }
}