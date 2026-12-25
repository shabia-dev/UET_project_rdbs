using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RestaurantOperations.Data;
using RestaurantOperations.Models;
using RestaurantOperations.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.IdleTimeout = TimeSpan.FromMinutes(10);
});
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("RestaurantDb")));
builder.Services.AddScoped<IOtpService, OtpService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IPasswordHasher<UserAccount>, PasswordHasher<UserAccount>>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";
        options.AccessDeniedPath = "/Auth/AccessDenied";
        options.Cookie.Name = "RestaurantOperations.Auth";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
    options.AddPolicy("AdminOrStaff", policy => policy.RequireRole("Admin", "Staff"));
});

var app = builder.Build();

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

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Login}/{id?}");

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.EnsureCreatedAsync();

    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<UserAccount>>();
var adminEmail = app.Configuration["SeedAdmin:Email"] ?? "admin@restaurant.local";
var adminPassword = app.Configuration["SeedAdmin:Password"];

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
        admin.PasswordHash = hasher.HashPassword(admin, adminPassword);
        db.UserAccounts.Add(admin);
        await db.SaveChangesAsync();
    }

    if (!await db.MenuItems.AnyAsync())
    {
        db.MenuItems.AddRange(
            new MenuItem { Name = "Classic Margherita", Category = "Pizza", Description = "Tomato, mozzarella and basil", Price = 1250, IsAvailable = true },
            new MenuItem { Name = "Grilled Chicken Alfredo", Category = "Pasta", Description = "Creamy sauce with grilled chicken", Price = 1650, IsAvailable = true },
            new MenuItem { Name = "Crispy Chicken Burger", Category = "Burgers", Description = "Chicken patty, lettuce and house sauce", Price = 1100, IsAvailable = true },
            new MenuItem { Name = "Chocolate Brownie", Category = "Dessert", Description = "Warm chocolate brownie", Price = 650, IsAvailable = true }
        );
        await db.SaveChangesAsync();
    }
}
if (args.Contains("--seed-demo-data"))
{
    await using var scope = app.Services.CreateAsyncScope();

    var db = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    await DemoDataSeeder.SeedAsync(db);

    return;
}
app.Run();