namespace RentalApi.Models;

public class AppUser
{
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = "staff";        // admin or staff
    public bool IsVerified { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public bool IsAdmin => Role == "admin";
}