
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantOperations.Data;
using RestaurantOperations.Models;

namespace RestaurantOperations.Controllers;

[Authorize]
public class DashboardController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);

        // Orders are stored in UTC, so convert local day boundaries to UTC.
        var utcStart = TimeZoneInfo.ConvertTimeToUtc(today, TimeZoneInfo.Local);
        var utcEnd = TimeZoneInfo.ConvertTimeToUtc(tomorrow, TimeZoneInfo.Local);

        // Today's revenue, excluding cancelled orders.
        ViewBag.TodayRevenue = await db.Orders
            .Where(x => x.CreatedAt >= utcStart &&
                        x.CreatedAt < utcEnd &&
                        x.Status != "Cancelled")
            .SumAsync(x => (decimal?)x.Total) ?? 0;

        // Today's total orders.
        ViewBag.TodayOrders = await db.Orders
            .CountAsync(x => x.CreatedAt >= utcStart &&
                             x.CreatedAt < utcEnd);

        // Orders currently being processed.
        ViewBag.PendingOrders = await db.Orders
            .CountAsync(x => x.Status == "Pending" ||
                             x.Status == "Preparing");

        // Available menu items.
        ViewBag.MenuCount = await db.MenuItems
            .CountAsync(x => x.IsAvailable);

        // Today's reservations, excluding cancellations from the expected count.
        var todayReservations = await db.Reservations
            .Where(x => x.ReservationAt >= today &&
                        x.ReservationAt < tomorrow)
            .OrderBy(x => x.ReservationAt)
            .ToListAsync();

        ViewBag.TodayReservations = todayReservations;

        ViewBag.ReservationCount = todayReservations
            .Count(x => x.Status != "Cancelled");

        ViewBag.ExpectedGuests = todayReservations
            .Where(x => x.Status != "Cancelled")
            .Sum(x => x.GuestCount);

        // Today's order breakdown by type.
        var todayOrders = await db.Orders
            .Where(x => x.CreatedAt >= utcStart &&
                        x.CreatedAt < utcEnd &&
                        x.Status != "Cancelled")
            .ToListAsync();

        ViewBag.DineInOrders = todayOrders
            .Count(x => x.OrderType == "Dine-in");

        ViewBag.TakeawayOrders = todayOrders
            .Count(x => x.OrderType == "Takeaway");

        ViewBag.DeliveryOrders = todayOrders
            .Count(x => x.OrderType == "Delivery");

        // Six most recent orders.
        ViewBag.RecentOrders = await db.Orders
            .OrderByDescending(x => x.CreatedAt)
            .Take(6)
            .ToListAsync();

        // Five most popular items, excluding cancelled orders.
        ViewBag.TopItems = await (
            from item in db.OrderItems
            join order in db.Orders on item.OrderId equals order.Id
            join menu in db.MenuItems on item.MenuItemId equals menu.Id
            where order.Status != "Cancelled"
            group item by menu.Name into grouped
            select new
            {
                Name = grouped.Key,
                Quantity = grouped.Sum(x => x.Quantity)
            }
        )
        .OrderByDescending(x => x.Quantity)
        .Take(5)
        .ToListAsync();

        // Revenue chart: last 30 days, including today.
        var days = Enumerable.Range(0, 30)
            .Select(i => today.AddDays(-29 + i))
            .ToList();

        ViewBag.ChartLabels = days
            .Select(d => d.ToString("dd MMM"))
            .ToArray();

        var chartStartUtc = TimeZoneInfo.ConvertTimeToUtc(days[0], TimeZoneInfo.Local);

        var chartOrders = await db.Orders
            .Where(o => o.CreatedAt >= chartStartUtc &&
                        o.CreatedAt < utcEnd &&
                        o.Status != "Cancelled")
            .Select(o => new
            {
                o.CreatedAt,
                o.Total
            })
            .ToListAsync();

        ViewBag.ChartValues = days
            .Select(day =>
            {
                var dayStartUtc = TimeZoneInfo.ConvertTimeToUtc(day, TimeZoneInfo.Local);
                var dayEndUtc = TimeZoneInfo.ConvertTimeToUtc(day.AddDays(1), TimeZoneInfo.Local);

                return chartOrders
                    .Where(o => o.CreatedAt >= dayStartUtc &&
                                o.CreatedAt < dayEndUtc)
                    .Sum(o => o.Total);
            })
            .ToArray();

        return View();
    }
}