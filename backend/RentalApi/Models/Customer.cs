namespace RentalApi.Models;

public class Customer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Cnic { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string LicenceNo { get; set; } = string.Empty;
    public DateTime LicenceExpiry { get; set; }
    public bool IsBlacklisted { get; set; }

    public bool HasValidLicence(DateTime today) => LicenceExpiry.Date >= today.Date;

    // Rule from the proposal: block blacklisted customers and expired licences
    public bool CanRent(DateTime today) => !IsBlacklisted && HasValidLicence(today);
}