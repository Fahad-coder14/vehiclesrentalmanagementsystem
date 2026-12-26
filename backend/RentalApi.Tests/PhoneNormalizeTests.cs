using RentalApi.Services;

namespace RentalApi.Tests;

public class PhoneNormalizeTests
{
    [Theory]
    [InlineData("03001234567", "03001234567")]
    [InlineData("+923001234567", "03001234567")]
    [InlineData("  +923001234567  ", "03001234567")]
    [InlineData("ali@gmail.com", "ali@gmail.com")]
    public void Phone_Is_Saved_In_One_Format(string typed, string expected)
    {
        Assert.Equal(expected, AuthService.NormalizePhone(typed));
    }

    [Fact]
    public void Missing_Phone_Stays_Missing()
    {
        Assert.Null(AuthService.NormalizePhone(null));
    }

    [Fact]
    public void Both_Formats_Of_The_Same_Number_Match()
    {
        Assert.Equal(AuthService.NormalizePhone("03001234567"), AuthService.NormalizePhone("+923001234567"));
    }
}
