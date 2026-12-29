
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RestaurantOperations.Models;

namespace RestaurantOperations.Data;

public static class DemoDataSeeder
{
    private const string DemoPrefix = "DEMO - ";

    public static async Task SeedAsync(
        AppDbContext db,
        IPasswordHasher<UserAccount> hasher,
        string? staffPassword)
    {
        var random = new Random(20261226);

        // 1. DEMO STAFF ACCOUNTS
        var staffMembers = new[]
        {
            new { Name = "Olivia Bennett", Email = "olivia.bennett@restaurant.test" },
            new { Name = "Daniel Carter", Email = "daniel.carter@restaurant.test" },
            new { Name = "Sophia Mitchell", Email = "sophia.mitchell@restaurant.test" },
            new { Name = "Ethan Brooks", Email = "ethan.brooks@restaurant.test" }
        };

        if (string.IsNullOrWhiteSpace(staffPassword))
        {
            throw new InvalidOperationException(
                "Configure DemoStaff:Password using User Secrets.");
        }

        foreach (var member in staffMembers)
        {
            var staff = await db.UserAccounts
                .FirstOrDefaultAsync(x => x.Email == member.Email);

            if (staff == null)
            {
                staff = new UserAccount
                {
                    FullName = member.Name,
                    Email = member.Email,
                    Role = "Staff",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                db.UserAccounts.Add(staff);
            }

            staff.PasswordHash =
                hasher.HashPassword(staff, staffPassword);

            staff.IsActive = true;
            staff.Role = "Staff";
        }

        await db.SaveChangesAsync();

        Console.WriteLine("Demo staff accounts created/updated.");

        // 2. DEMO INVENTORY
        var ingredients = new[]
        {
            new Ingredient { Name = "Chicken Breast", Unit = "kg", QuantityInStock = 18, ReorderLevel = 5, UnitCost = 950 },
            new Ingredient { Name = "Mozzarella Cheese", Unit = "kg", QuantityInStock = 2, ReorderLevel = 4, UnitCost = 1800 },
            new Ingredient { Name = "Parmesan Cheese", Unit = "kg", QuantityInStock = 6, ReorderLevel = 2, UnitCost = 3200 },
            new Ingredient { Name = "Fresh Cream", Unit = "litre", QuantityInStock = 3, ReorderLevel = 5, UnitCost = 850 },
            new Ingredient { Name = "Button Mushrooms", Unit = "kg", QuantityInStock = 1, ReorderLevel = 3, UnitCost = 1100 },
            new Ingredient { Name = "Tomatoes", Unit = "kg", QuantityInStock = 12, ReorderLevel = 4, UnitCost = 250 },
            new Ingredient { Name = "Romaine Lettuce", Unit = "kg", QuantityInStock = 2, ReorderLevel = 3, UnitCost = 650 },
            new Ingredient { Name = "Pasta", Unit = "kg", QuantityInStock = 15, ReorderLevel = 5, UnitCost = 450 },
            new Ingredient { Name = "Pizza Flour", Unit = "kg", QuantityInStock = 20, ReorderLevel = 8, UnitCost = 180 },
            new Ingredient { Name = "Olive Oil", Unit = "litre", QuantityInStock = 4, ReorderLevel = 2, UnitCost = 1600 },
            new Ingredient { Name = "Cheddar Cheese", Unit = "kg", QuantityInStock = 3, ReorderLevel = 4, UnitCost = 1450 },
            new Ingredient { Name = "Sweet Corn", Unit = "kg", QuantityInStock = 7, ReorderLevel = 2, UnitCost = 380 },
            new Ingredient { Name = "Chocolate", Unit = "kg", QuantityInStock = 8, ReorderLevel = 3, UnitCost = 1250 },
            new Ingredient { Name = "Burger Buns", Unit = "pieces", QuantityInStock = 30, ReorderLevel = 12, UnitCost = 90 },
            new Ingredient { Name = "Cooking Oil", Unit = "litre", QuantityInStock = 2, ReorderLevel = 6, UnitCost = 550 }
        };

        foreach (var ingredient in ingredients)
        {
            bool exists = await db.Ingredients.AnyAsync(
                x => x.Name == ingredient.Name);

            if (!exists)
            {
                db.Ingredients.Add(ingredient);
            }
        }

        Console.WriteLine("Added any missing demo inventory items.");

        // 3. DEMO ORDERS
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
            "Brad Pitt", "Jennifer Lawrence"
        };

        string[] orderTypes = { "Dine-in", "Takeaway" };

        string[] statuses =
        {
            "Completed", "Completed", "Completed",
            "Pending", "Preparing", "Ready", "Cancelled"
        };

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
                    CreatedAt = new DateTime(2026, 12, 14, 12, 0, 0)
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

        // 4. DEMO RESERVATIONS
        var demoReservations = await db.Reservations
            .Where(x => x.CustomerName.StartsWith(DemoPrefix))
            .OrderBy(x => x.Id)
            .ToListAsync();

        string[] reservationNames =
        {
            "Noah Williams", "Amelia Johnson", "Liam Wilson",
            "Charlotte Davis", "Benjamin Taylor", "Mia Thomas",
            "Lucas White", "Harper Martin", "Elijah Thompson",
            "Evelyn Garcia"
        };

        for (int i = 0; i < 10; i++)
        {
            var reservationDate = DateTime.Today
                .AddDays(i + 1)
                .AddHours(17 + (i % 4))
                .AddMinutes(i % 2 == 0 ? 30 : 0);

            if (i < demoReservations.Count)
            {
                demoReservations[i].CustomerName =
                    DemoPrefix + reservationNames[i];

                demoReservations[i].Phone = $"030098760{i:D2}";
                demoReservations[i].ReservationAt = reservationDate;
                demoReservations[i].GuestCount = 2 + (i % 7);
                demoReservations[i].Status =
                    i % 3 == 0 ? "Confirmed" : "Booked";
            }
            else
            {
                db.Reservations.Add(new Reservation
                {
                    CustomerName = DemoPrefix + reservationNames[i],
                    Phone = $"030098760{i:D2}",
                    ReservationAt = reservationDate,
                    GuestCount = 2 + (i % 7),
                    Status = i % 3 == 0 ? "Confirmed" : "Booked"
                });
            }
        }

        await db.SaveChangesAsync();

        Console.WriteLine("Demo data generation finished.");
    }
}
