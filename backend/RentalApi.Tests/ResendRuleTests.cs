using System.ComponentModel.DataAnnotations;
using RentalApi.Models;
using RentalApi.Services;

namespace RentalApi.Tests;

public class ResendRuleTests
{
    [Fact]
    public void Code_Just_Sent_Cannot_Be_Resent()
    {
        var now = DateTime.Now;
        Assert.False(AuthService.CanResend(now.AddMinutes(5), now));
    }

    [Fact]
    public void After_30_Seconds_Still_Too_Early()
    {
        var now = DateTime.Now;
        Assert.False(AuthService.CanResend(now.AddSeconds(-30).AddMinutes(5), now));
    }

    [Fact]
    public void After_61_Seconds_Resend_Is_Allowed()
    {
        var now = DateTime.Now;
        Assert.True(AuthService.CanResend(now.AddSeconds(-61).AddMinutes(5), now));
    }

    [Fact]
    public void Expired_Code_Can_Be_Resent()
    {
        var now = DateTime.Now;
        Assert.True(AuthService.CanResend(now.AddMinutes(-1), now));
    }

    [Fact]
    public void Empty_Login_Is_Rejected()
    {
        var results = new List<ValidationResult>();
        var req = new ResendOtpRequest { Login = "" };
        Validator.TryValidateObject(req, new ValidationContext(req), results, true);
        Assert.NotEmpty(results);
    }
}
