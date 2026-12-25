using System.ComponentModel.DataAnnotations;

namespace RestaurantOperations.Models;

public class Ingredient
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string Name { get; set; } = "";
    [Required, StringLength(30)] public string Unit { get; set; } = "kg";
    public decimal QuantityInStock { get; set; }
    public decimal ReorderLevel { get; set; }
    public decimal UnitCost { get; set; }
}
