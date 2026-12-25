
using Microsoft.EntityFrameworkCore;
using RestaurantOperations.Models;

namespace RestaurantOperations.Data;

public static class DemoDataSeeder
{
    private const string DemoPrefix = "DEMO - ";

    public static async Task SeedAsync(AppDbContext db)
    {
        var random = new Random(20261222);

        var menuItems = await db.MenuItems
            .Where(x => x.IsAvailable)
            .ToListAsync();

        if (menuItems.Count == 0)
        {
            throw new InvalidOperationException(
                "Add available menu items before generating demo orders.");
        }

        string[] names =
        {
            "Alex Morgan", "Nara Smith", "Sophia Bennett",
            "Emma Watson", "James Carter", "Isabella Brown",
            "Robert Pattison", "Mia Anderson", "Lucas Martin",
            "Robert Downy Jr", "Ethan White", "Charlotte Moore",
            "Henry Cavill", "Ava Jackson", "Daniel Harris",
            "Grace Lewis", "William Clark", "Emma Stone",
            "Brad Pitt", "Jennifer Lawrence", "Tom Cruise"
        };

        string[] orderTypes =
        {
            "Dine-in", "Takeaway"
        };

        string[] statuses =
        {
            "Completed", "Completed", "Completed",
            "Pending", "Preparing", "Ready", "Cancelled"
        };

        // Generate 20 historical orders.
        if (!await db.Orders.AnyAsync(
            x => x.CustomerName.StartsWith(DemoPrefix)))
        {
            var orders = new List<Order>();

            for (int i = 0; i < 20; i++)
            {
                var selectedItems = menuItems
                    .OrderBy(x => random.Next())
                    .Take(random.Next(1, Math.Min(3, menuItems.Count) + 1))
                    .ToList();

                var order = new Order
                {
                    CustomerName = DemoPrefix + names[i],
                    OrderType = orderTypes[random.Next(orderTypes.Length)],
                    Status = statuses[random.Next(statuses.Length)],
                    CreatedAt = new DateTime(
                        2026, 12, 14, 12, 0, 0)
                        .AddDays(random.Next(8))
                        .AddHours(random.Next(0, 10))
                        .AddMinutes(random.Next(60))
                };

                foreach (var menuItem in selectedItems)
                {
                    int quantity = random.Next(1, 4);

                    order.Items.Add(new OrderItem
                    {
                        MenuItemId = menuItem.Id,
                        Quantity = quantity,
                        UnitPrice = menuItem.Price
                    });

                    order.Total += menuItem.Price * quantity;
                }

                orders.Add(order);
            }

            db.Orders.AddRange(orders);
            Console.WriteLine("Created 20 demo orders.");
        }
        else
        {
            Console.WriteLine("Demo orders already exist. Skipping.");
        }

        // Generate 8 future reservations.
        if (!await db.Reservations.AnyAsync(
            x => x.CustomerName.StartsWith(DemoPrefix)))
        {
            var reservations = new List<Reservation>();

            for (int i = 0; i < 8; i++)
            {
                reservations.Add(new Reservation
                {
                    CustomerName = DemoPrefix + names[i + 8],
                    Phone = $"030012340{i:D2}",
                    ReservationAt = new DateTime(
                        2026, 12, 23, 17, 0, 0)
                        .AddDays(i)
                        .AddHours(random.Next(0, 5)),
                    GuestCount = random.Next(2, 9),
                    Status = i % 4 == 0 ? "Confirmed" : "Booked"
                });
            }

            db.Reservations.AddRange(reservations);
            Console.WriteLine("Created 8 demo reservations.");
        }
        else
        {
            Console.WriteLine("Demo reservations already exist. Skipping.");
        }

        await db.SaveChangesAsync();

        Console.WriteLine("Demo data generation finished.");
    }
}
