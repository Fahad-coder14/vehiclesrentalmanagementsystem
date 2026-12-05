using System.ComponentModel.DataAnnotations;

namespace RentalApi.Models;

public class CreateCustomerRequest
{
    [Required] public string Name { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^\d{5}-\d{7}-\d$", ErrorMessage = "CNIC must look like 35202-1234567-1.")]
    public string Cnic { get; set; } = string.Empty;

    [Required] public string Phone { get; set; } = string.Empty;

    [EmailAddress] public string? Email { get; set; }

    [Required] public string LicenceNo { get; set; } = string.Empty;

    public DateTime LicenceExpiry { get; set; }
}