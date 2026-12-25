using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantOperations.Data;
using RestaurantOperations.Models;

namespace RestaurantOperations.Controllers;

[Authorize]
public class ReservationsController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.Reservations.OrderByDescending(x => x.ReservationAt).ToListAsync());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Reservation model)
    {
        if (!ModelState.IsValid || model.GuestCount < 1 || model.ReservationAt <= DateTime.Now)
        {
            TempData["Error"] = "Enter valid reservation details and a future date/time.";
            return RedirectToAction(nameof(Index));
        }
        db.Reservations.Add(model);
        await db.SaveChangesAsync();
        TempData["Success"] = "Reservation added.";
        return RedirectToAction(nameof(Index));
    }
}
