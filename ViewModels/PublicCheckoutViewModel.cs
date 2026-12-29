using System.ComponentModel.DataAnnotations;

namespace RestaurantOperations.ViewModels;

public class PublicCheckoutViewModel
{
    [Required, StringLength(100)]
    public string CustomerName { get; set; } = "";

    [Required, Phone, StringLength(30)]
    public string CustomerPhone { get; set; } = "";

    [Required]
    public string OrderType { get; set; } = "Takeaway";

    [StringLength(300)]
    public string? DeliveryAddress { get; set; }

    [MinLength(1, ErrorMessage = "Your cart is empty.")]
    public List<PublicOrderItemViewModel> Items { get; set; } = [];
}

public class PublicOrderItemViewModel
{
    [Range(1, int.MaxValue)]
    public int MenuItemId { get; set; }

    [Range(1, 50)]
    public int Quantity { get; set; }
}