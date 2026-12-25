namespace RentalApi.Models;

public class SignupRequest
{
    public string FullName { get; set; } = "";
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string Password { get; set; } = "";
    public string AccountType { get; set; } = "customer";   // customer or staff
}
