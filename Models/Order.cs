using System.ComponentModel.DataAnnotations;

namespace RestaurantOperations.Models;

public class Order
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string CustomerName { get; set; } = "";

    [StringLength(30)]
    public string? CustomerPhone { get; set; }

    [StringLength(300)]
    public string? DeliveryAddress { get; set; }

    [StringLength(30)]
    public string OrderType { get; set; } = "Dine-in";

    [StringLength(30)]
    public string Status { get; set; } = "Pending";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public decimal Total { get; set; }

    public List<OrderItem> Items { get; set; } = [];
}