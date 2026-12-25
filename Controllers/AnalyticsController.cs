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
        var start = DateTime.Today.AddDays(-29);
        var orders = await db.Orders.Where(x => x.CreatedAt >= start && x.Status != "Cancelled").ToListAsync();
        ViewBag.Revenue = orders.Sum(x => x.Total);
        ViewBag.OrderCount = orders.Count;
        ViewBag.AverageOrder = orders.Count == 0 ? 0 : orders.Average(x => x.Total);
        ViewBag.DailyLabels = Enumerable.Range(0, 30).Select(i => start.AddDays(i).ToString("dd MMM")).ToArray();
        ViewBag.DailyValues = Enumerable.Range(0, 30).Select(i =>
        {
            var day = start.AddDays(i).Date;
            return orders.Where(x => x.CreatedAt.Date == day).Sum(x => x.Total);
        }).ToArray();
        ViewBag.TopItems = await db.OrderItems.GroupBy(x => x.MenuItem!.Name)
            .Select(g => new { Name = g.Key, Quantity = g.Sum(x => x.Quantity), Revenue = g.Sum(x => x.Quantity * x.UnitPrice) })
            .OrderByDescending(x => x.Quantity).Take(8).ToListAsync();
        return View();
    }
}
