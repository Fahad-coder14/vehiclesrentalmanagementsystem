using System.ComponentModel.DataAnnotations;

namespace RentalApi.Models;

public class ResendOtpRequest
{
    [Required(ErrorMessage = "Enter your email or phone.")]
    public string Login { get; set; } = "";
}
