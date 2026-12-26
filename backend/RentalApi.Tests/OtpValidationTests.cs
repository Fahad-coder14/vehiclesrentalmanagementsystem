using System.ComponentModel.DataAnnotations;
using RentalApi.Models;

namespace RentalApi.Tests;

public class OtpValidationTests
{
    private static List<ValidationResult> Check(object model)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(model, new ValidationContext(model), results, true);
        return results;
    }

    [Fact]
    public void Six_Digit_Code_Is_Valid()
    {
        var req = new VerifyOtpRequest { Login = "ahmad@gmail.com", Code = "123456" };
        Assert.Empty(Check(req));
    }

    [Theory]
    [InlineData("")]         // empty
    [InlineData("12345")]    // too short
    [InlineData("1234567")]  // too long
    [InlineData("12345a")]   // has a letter
    [InlineData("12 456")]   // has a space
    public void Bad_Code_Is_Rejected(string code)
    {
        var req = new VerifyOtpRequest { Login = "ahmad@gmail.com", Code = code };
        Assert.NotEmpty(Check(req));
    }
}
