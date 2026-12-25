using System.ComponentModel.DataAnnotations;

namespace RentalApi.Models;

// The licence expiry date must be after today.
public class FutureDateAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        return value is DateTime d && d.Date > DateTime.Today;
    }
}

public class CreateCustomerRequest
{
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(60, MinimumLength = 3, ErrorMessage = "Name must be 3 to 60 characters.")]
    [RegularExpression(@"^[A-Za-z][A-Za-z .'-]*$", ErrorMessage = "Name can only have letters, spaces and . ' -")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^\d{5}-\d{7}-\d$", ErrorMessage = "CNIC must look like 35202-1234567-1.")]
    public string Cnic { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone is required.")]
    [RegularExpression(@"^(\+92|0)3\d{9}$", ErrorMessage = "Phone must look like 03001234567 or +923001234567.")]
    public string Phone { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Email is not valid.")]
    [StringLength(100, ErrorMessage = "Email is too long.")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Licence number is required.")]
    [StringLength(30, MinimumLength = 5, ErrorMessage = "Licence number must be 5 to 30 characters.")]
    [RegularExpression(@"^[A-Za-z0-9-]+$", ErrorMessage = "Licence number can only have letters, numbers and -")]
    public string LicenceNo { get; set; } = string.Empty;

    [FutureDate(ErrorMessage = "Licence expiry must be a future date.")]
    public DateTime LicenceExpiry { get; set; }
}
