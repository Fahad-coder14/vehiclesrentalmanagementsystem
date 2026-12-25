using System.ComponentModel.DataAnnotations;

namespace RentalApi.Models;

public class SignupRequest
{
    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(60, MinimumLength = 3, ErrorMessage = "Full name must be 3 to 60 characters.")]
    [RegularExpression(@"^[A-Za-z][A-Za-z .'-]*$", ErrorMessage = "Full name can only have letters, spaces and . ' -")]
    public string FullName { get; set; } = "";

    [EmailAddress(ErrorMessage = "Email is not valid.")]
    [StringLength(100, ErrorMessage = "Email is too long.")]
    public string? Email { get; set; }

    [RegularExpression(@"^$|^(\+92|0)3\d{9}$", ErrorMessage = "Phone must look like 03001234567 or +923001234567.")]
    public string? Phone { get; set; }

    [Required(ErrorMessage = "Password is required.")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,64}$",
        ErrorMessage = "Password must be 8 to 64 characters with a small letter, a capital letter and a number.")]
    public string Password { get; set; } = "";

    [RegularExpression(@"^(?i)(customer|staff)$", ErrorMessage = "Account type must be customer or staff.")]
    public string AccountType { get; set; } = "customer";   // customer or staff
}
