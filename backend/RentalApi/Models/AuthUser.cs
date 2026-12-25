namespace RentalApi.Models;

public class AuthUser
{
    public int UserId { get; set; }
    public string FullName { get; set; } = "";
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string PasswordHash { get; set; } = "";
    public string Role { get; set; } = "staff";
    public bool IsVerified { get; set; }
    public bool IsApproved { get; set; } = true;
}
