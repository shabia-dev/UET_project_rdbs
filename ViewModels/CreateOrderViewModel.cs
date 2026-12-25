using System.ComponentModel.DataAnnotations;

namespace RestaurantOperations.ViewModels;

public class CreateOrderViewModel
{
    [Required] public string CustomerName { get; set; } = "";
    [Required] public string OrderType { get; set; } = "Dine-in";
    [Required] public int MenuItemId { get; set; }
    [Range(1, 50)] public int Quantity { get; set; } = 1;
}
