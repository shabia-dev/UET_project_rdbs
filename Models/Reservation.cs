using System.ComponentModel.DataAnnotations;

namespace RestaurantOperations.Models;

public class Reservation
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string CustomerName { get; set; } = "";
    [Required, Phone, StringLength(30)] public string Phone { get; set; } = "";
    public DateTime ReservationAt { get; set; }
    public int GuestCount { get; set; }
    public string Status { get; set; } = "Booked";
}
