using System.ComponentModel.DataAnnotations;

namespace RestaurantOperations.ViewModels;

public class OtpViewModel
{
    [Required, StringLength(6, MinimumLength = 6)]
    [RegularExpression(@"^\d{6}$", ErrorMessage = "Enter the six-digit code.")]
    public string Code { get; set; } = "";
}
