
using System.ComponentModel.DataAnnotations;

namespace RestaurantOperations.ViewModels;

public class CreateOrderViewModel
{
    [Required]
    [StringLength(100)]
    public string CustomerName { get; set; } = "";

    [Required]
    public string OrderType { get; set; } = "Dine-in";

    [MinLength(1, ErrorMessage = "Add at least one menu item.")]
    public List<CreateOrderItemViewModel> Items { get; set; } = [new()];
}

public class CreateOrderItemViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Choose a menu item.")]
    public int MenuItemId { get; set; }

    [Range(1, 50, ErrorMessage = "Quantity must be between 1 and 50.")]
    public int Quantity { get; set; } = 1;
}