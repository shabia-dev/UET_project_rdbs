using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RestaurantOperations.Data;
using RestaurantOperations.Models;
using RestaurantOperations.Services;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();

// Session
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.IdleTimeout = TimeSpan.FromMinutes(10);
});

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("RestaurantDb")));

// Application services
builder.Services.AddScoped<IOtpService, OtpService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IPasswordHasher<UserAccount>, PasswordHasher<UserAccount>>();

// Authentication
builder.Services.AddAuthentication(
    CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";
        options.AccessDeniedPath = "/Auth/AccessDenied";
        options.Cookie.Name = "RestaurantOperations.Auth";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

// Authorization
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(
        "AdminOnly",
        policy => policy.RequireRole("Admin"));

    options.AddPolicy(
        "AdminOrStaff",
        policy => policy.RequireRole("Admin", "Staff"));
});

var app = builder.Build();

// HTTP pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

// Default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Database and initial admin/menu seeding
await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    await db.Database.EnsureCreatedAsync();

    var hasher = scope.ServiceProvider
        .GetRequiredService<IPasswordHasher<UserAccount>>();

    var adminEmail =
        app.Configuration["SeedAdmin:Email"]
        ?? "admin@restaurant.local";

    var adminPassword =
        app.Configuration["SeedAdmin:Password"];

    if (string.IsNullOrWhiteSpace(adminPassword))
    {
        throw new InvalidOperationException(
            "Configure SeedAdmin:Password using User Secrets.");
    }

    if (!await db.UserAccounts.AnyAsync(u => u.Email == adminEmail))
    {
        var admin = new UserAccount
        {
            FullName = "System Administrator",
            Email = adminEmail,
            Role = "Admin",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        admin.PasswordHash =
            hasher.HashPassword(admin, adminPassword);

        db.UserAccounts.Add(admin);
        await db.SaveChangesAsync();
    }


    // Add missing menu items without overwriting existing records.
    var menuItemsToSeed = new List<MenuItem>
    {
        // BOWLS
        new()
        {
            Name = "Aurelia Caesar",
            Category = "Bowls",
            Description = "Chicken breast, crisp romaine, anchovy and capers.",
            Price = 1950,
            IsAvailable = true
        },
        new()
        {
            Name = "Golden Crunch",
            Category = "Bowls",
            Description = "Chicken breast, cherry tomatoes, sweet corn, Greek yogurt and tortilla.",
            Price = 1950,
            IsAvailable = true
        },
        new()
        {
            Name = "Ember Power Bowl",
            Category = "Bowls",
            Description = "Chicken breast, cherry tomatoes, kidney beans and chickpeas.",
            Price = 2150,
            IsAvailable = true
        },
        new()
        {
            Name = "Buttermilk Chicken with Parmesan",
            Category = "Bowls",
            Description = "Buttermilk chicken, sun-dried tomatoes, feta, greens and parmesan.",
            Price = 1950,
            IsAvailable = true
        },

        // SHARING PLATES
        new()
        {
            Name = "Curly Fries",
            Category = "Sharing Plates",
            Description = "Crispy seasoned curly-cut fries.",
            Price = 850,
            IsAvailable = true
        },
        new()
        {
            Name = "Soy Glazed Wings",
            Category = "Sharing Plates",
            Description = "Chicken wings glazed with soy, honey, garlic and a hint of chilli.",
            Price = 1650,
            IsAvailable = true
        },
        new()
        {
            Name = "Loaded Fries",
            Category = "Sharing Plates",
            Description = "Waffle fries topped with chicken, melted cheese and pickled cucumber.",
            Price = 2250,
            IsAvailable = true
        },

        // SANDWICHES
        new()
        {
            Name = "Tuna Melt",
            Category = "Sandwiches",
            Description = "A warm toasted sandwich with tuna, cream cheese and dill.",
            Price = 2350,
            IsAvailable = true
        },
        new()
        {
            Name = "Chicken Caesar Sandwich",
            Category = "Sandwiches",
            Description = "Chicken, parmesan and Caesar dressing in a buttery croissant.",
            Price = 2150,
            IsAvailable = true
        },
        new()
        {
            Name = "Hot Honey Chicken Sando",
            Category = "Sandwiches",
            Description = "Smoked chicken, garlic-herb butter and hot honey in a brioche bun.",
            Price = 2150,
            IsAvailable = true
        },

        // BURGERS
        new()
        {
            Name = "Neapolitan Smash Burger",
            Category = "Burgers",
            Description = "Smash beef patty, cheddar, tomato, rocket and mustard.",
            Price = 2250,
            IsAvailable = true
        },
        new()
        {
            Name = "Ember Special Burger",
            Category = "Burgers",
            Description = "Beef patty, fried egg, crispy onion and brioche bun.",
            Price = 2650,
            IsAvailable = true
        },

        // PIZZA
        new()
        {
            Name = "Truffle Mushroom Pizza",
            Category = "Pizza",
            Description = "Fresh mushrooms, parmesan, mozzarella and crispy basil.",
            Price = 2950,
            IsAvailable = true
        },
        new()
        {
            Name = "Four Cheese Pizza",
            Category = "Pizza",
            Description = "Blue cheese, gouda, fresh mozzarella and parmesan.",
            Price = 2550,
            IsAvailable = true
        },
        new()
        {
            Name = "Smoked Chicken Pizza",
            Category = "Pizza",
            Description = "Smoked chicken, sun-dried tomatoes, jalapeno and mozzarella.",
            Price = 2850,
            IsAvailable = true
        },

        // PASTA
        new()
        {
            Name = "Lasagna W/ Truffle Cream",
            Category = "Pasta",
            Description = "Layered lasagna with house mince, parmesan, tomato and mushrooms.",
            Price = 2450,
            IsAvailable = true
        },
        new()
        {
            Name = "Mac & Cheese",
            Category = "Pasta",
            Description = "Creamy cheddar and mozzarella pasta with chicken tempura and honey-chilli sauce.",
            Price = 2350,
            IsAvailable = true
        },
        new()
        {
            Name = "Truffle Mushroom Pasta",
            Category = "Pasta",
            Description = "Fresh mushrooms, turkey bacon, sun-dried tomatoes and white truffle oil.",
            Price = 2150,
            IsAvailable = true
        },
        new()
        {
            Name = "Spaghetti Pomodoro with Burrata",
            Category = "Pasta",
            Description = "Tomato spaghetti finished with creamy burrata, garlic and parmesan.",
            Price = 2150,
            IsAvailable = true
        },
        new()
        {
            Name = "Chicken Ravioli",
            Category = "Pasta",
            Description = "Chicken ravioli with mushrooms, parmesan and chilli oil.",
            Price = 2350,
            IsAvailable = true
        },
        new()
        {
            Name = "Caramelized Onion Spaghetti",
            Category = "Pasta",
            Description = "Chicken spaghetti with caramelized onion, parmesan and mozzarella.",
            Price = 2350,
            IsAvailable = true
        },
        new()
        {
            Name = "Fettuccine with Buttermilk Chicken",
            Category = "Pasta",
            Description = "Buttermilk chicken with truffle parmesan sauce and fresh herbs.",
            Price = 2450,
            IsAvailable = true
        },

        // DESSERT
        new()
        {
            Name = "Flourless Chocolate Cake",
            Category = "Dessert",
            Description = "Rich, decadent flourless chocolate cake.",
            Price = 1550,
            IsAvailable = true
        },
        new()
        {
            Name = "Kunafa Loaded Cookies",
            Category = "Dessert",
            Description = "Loaded cookies inspired by kunafa and chocolate.",
            Price = 750,
            IsAvailable = true
        }
    };

    var existingMenuNames = await db.MenuItems
        .Select(item => item.Name)
        .ToListAsync();

    var existingNames = new HashSet<string>(
        existingMenuNames,
        StringComparer.OrdinalIgnoreCase);

    var missingMenuItems = menuItemsToSeed
        .Where(item => !existingNames.Contains(item.Name))
        .ToList();

    if (missingMenuItems.Count > 0)
    {
        db.MenuItems.AddRange(missingMenuItems);
        await db.SaveChangesAsync();

        Console.WriteLine(
            $"Added {missingMenuItems.Count} new menu items.");
    }

}

// Close the database seeding scope above.

// Dedicated demo-data seeding command
if (args.Contains("--seed-demo-data"))
{
    await using var demoScope = app.Services.CreateAsyncScope();

    var demoDb = demoScope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    var demoHasher = demoScope.ServiceProvider
        .GetRequiredService<IPasswordHasher<UserAccount>>();

    var staffPassword =
        app.Configuration["DemoStaff:Password"];

    await DemoDataSeeder.SeedAsync(
        demoDb,
        demoHasher,
        staffPassword);

    return;
}

app.Run();
