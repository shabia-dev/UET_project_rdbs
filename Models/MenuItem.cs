
using System.ComponentModel.DataAnnotations;

namespace RestaurantOperations.Models;

public class MenuItem
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = "";

    [Required, StringLength(60)]
    public string Category { get; set; } = "";

    [StringLength(300)]
    public string Description { get; set; } = "";

    [Range(0.01, 1000000)]
    public decimal Price { get; set; }

    [StringLength(300)]
    public string? ImagePath { get; set; }

    public bool IsAvailable { get; set; } = true;
}