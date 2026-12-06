namespace RentalApi.Models;

public class LoginRequest
{
    public string Login { get; set; } = "";   // email or phone
    public string Password { get; set; } = "";
}