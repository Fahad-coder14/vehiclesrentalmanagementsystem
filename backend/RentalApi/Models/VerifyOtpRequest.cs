namespace RentalApi.Models;

public class VerifyOtpRequest
{
    public string Login { get; set; } = "";   // email or phone used at sign-up
    public string Code { get; set; } = "";
}