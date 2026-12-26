using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.Extensions.Configuration;
using RentalApi.Services;

namespace RentalApi.Tests;

public class JwtServiceTests
{
    private const string TestKey = "A-test-key-that-is-long-enough-for-hmac-sha256-signing";

    private static JwtService MakeService(string? expiryMinutes = "60", string? key = TestKey)
    {
        var settings = new Dictionary<string, string?>
        {
            ["Jwt:Key"] = key,
            ["Jwt:Issuer"] = "TestIssuer",
            ["Jwt:Audience"] = "TestAudience",
            ["Jwt:ExpiryMinutes"] = expiryMinutes
        };
        var config = new ConfigurationBuilder().AddInMemoryCollection(settings).Build();
        return new JwtService(config);
    }

    private static JwtSecurityToken Read(string token) => new JwtSecurityTokenHandler().ReadJwtToken(token);

    [Fact]
    public void Token_Carries_User_Id_Name_And_Role()
    {
        var token = Read(MakeService().CreateToken(7, "Sara Khan", "staff"));

        Assert.Equal("7", token.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);
        Assert.Equal("Sara Khan", token.Claims.First(c => c.Type == ClaimTypes.Name).Value);
        Assert.Equal("staff", token.Claims.First(c => c.Type == ClaimTypes.Role).Value);
    }

    [Theory]
    [InlineData("admin")]
    [InlineData("staff")]
    [InlineData("customer")]
    public void Token_Role_Matches_The_Role_Given(string role)
    {
        var token = Read(MakeService().CreateToken(1, "Someone", role));
        Assert.Equal(role, token.Claims.First(c => c.Type == ClaimTypes.Role).Value);
    }

    [Fact]
    public void Token_Has_The_Configured_Issuer_And_Audience()
    {
        var token = Read(MakeService().CreateToken(1, "Someone", "admin"));

        Assert.Equal("TestIssuer", token.Issuer);
        Assert.Contains("TestAudience", token.Audiences);
    }

    [Fact]
    public void Token_Expires_After_The_Configured_Minutes()
    {
        var token = Read(MakeService("60").CreateToken(1, "Someone", "admin"));

        Assert.True(token.ValidTo > DateTime.UtcNow.AddMinutes(59));
        Assert.True(token.ValidTo < DateTime.UtcNow.AddMinutes(61));
    }

    [Fact]
    public void Token_Expires_After_480_Minutes_When_Not_Configured()
    {
        var token = Read(MakeService(null).CreateToken(1, "Someone", "admin"));

        Assert.True(token.ValidTo > DateTime.UtcNow.AddMinutes(479));
        Assert.True(token.ValidTo < DateTime.UtcNow.AddMinutes(481));
    }

    [Fact]
    public void Token_Is_Signed_With_HmacSha256()
    {
        var token = Read(MakeService().CreateToken(1, "Someone", "admin"));
        Assert.Equal("HS256", token.Header.Alg);
    }

    [Fact]
    public void Missing_Key_Makes_Token_Creation_Fail()
    {
        var service = MakeService(key: null);
        Assert.ThrowsAny<Exception>(() => service.CreateToken(1, "Someone", "admin"));
    }
}
