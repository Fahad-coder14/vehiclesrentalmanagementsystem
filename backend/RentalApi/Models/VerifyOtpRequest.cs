using System.ComponentModel.DataAnnotations;

namespace RentalApi.Models;

public class VerifyOtpRequest
{
    [Required(ErrorMessage = "Enter your email or phone.")]
    public string Login { get; set; } = "";   // email or phone used at sign-up

    [Required(ErrorMessage = "Enter the 6-digit code.")]
    [RegularExpression(@"^\d{6}$", ErrorMessage = "The code must be exactly 6 digits.")]
    public string Code { get; set; } = "";
}
