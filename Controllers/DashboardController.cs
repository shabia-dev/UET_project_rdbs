using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantOperations.Data;


namespace RestaurantOperations.Controllers;

[Authorize]
public class DashboardController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var today = DateTime.Today;

        ViewBag.TodayRevenue = await db.Orders
            .Where(x => x.CreatedAt >= today && x.Status != "Cancelled")
            .SumAsync(x => (decimal?)x.Total) ?? 0;

        ViewBag.TodayOrders = await db.Orders
            .CountAsync(x => x.CreatedAt >= today);

        ViewBag.PendingOrders = await db.Orders
            .CountAsync(x => x.Status == "Pending" || x.Status == "Preparing");

        ViewBag.MenuCount = await db.MenuItems
            .CountAsync(x => x.IsAvailable);

        ViewBag.RecentOrders = await db.Orders
            .OrderByDescending(x => x.CreatedAt)
            .Take(6)
            .ToListAsync();

        ViewBag.TopItems = await db.OrderItems
            .GroupBy(x => x.MenuItem!.Name)
            .Select(g => new
            {
                Name = g.Key,
                Quantity = g.Sum(x => x.Quantity)
            })
            .OrderByDescending(x => x.Quantity)
            .Take(5)
            .ToListAsync();

        var days = Enumerable.Range(0, 7)
            .Select(i => today.AddDays(-6 + i))
            .ToList();

        ViewBag.ChartLabels = days
            .Select(d => d.ToString("ddd"))
            .ToArray();

        var chartValues = new List<decimal>();

        foreach (var day in days)
        {
            var revenue = await db.Orders
                .Where(o => o.CreatedAt.Date == day.Date &&
                            o.Status != "Cancelled")
                .SumAsync(o => (decimal?)o.Total) ?? 0;

            chartValues.Add(revenue);
        }

        ViewBag.ChartValues = chartValues.ToArray();

        return View();
    }
}
