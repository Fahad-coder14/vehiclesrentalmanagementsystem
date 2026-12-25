using System.ComponentModel.DataAnnotations;
using RentalApi.Models;

namespace RentalApi.Tests;

public class ValidationTests
{
    private static List<ValidationResult> Check(object model)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(model, new ValidationContext(model), results, true);
        return results;
    }

    // ---------- Sign-up ----------

    private static SignupRequest GoodSignup() => new()
    {
        FullName = "Ahmad Mehmood",
        Email = "ahmad@gmail.com",
        Phone = "03001234567",
        Password = "Strong123",
        AccountType = "customer"
    };

    [Fact]
    public void Signup_With_Good_Data_Is_Valid()
    {
        Assert.Empty(Check(GoodSignup()));
    }

    [Theory]
    [InlineData("short1A")]        // too short
    [InlineData("alllowercase1")]  // no capital letter
    [InlineData("ALLUPPERCASE1")]  // no small letter
    [InlineData("NoNumbersHere")]  // no digit
    public void Signup_Weak_Password_Is_Rejected(string password)
    {
        var req = GoodSignup();
        req.Password = password;
        Assert.NotEmpty(Check(req));
    }

    [Fact]
    public void Signup_Bad_Email_Is_Rejected()
    {
        var req = GoodSignup();
        req.Email = "not-an-email";
        Assert.NotEmpty(Check(req));
    }

    [Theory]
    [InlineData("12345")]
    [InlineData("04001234567")]
    [InlineData("0300123456")]
    public void Signup_Bad_Phone_Is_Rejected(string phone)
    {
        var req = GoodSignup();
        req.Phone = phone;
        Assert.NotEmpty(Check(req));
    }

    [Fact]
    public void Signup_Empty_Name_Is_Rejected()
    {
        var req = GoodSignup();
        req.FullName = "";
        Assert.NotEmpty(Check(req));
    }

    [Fact]
    public void Signup_Cannot_Ask_For_Admin_Account()
    {
        var req = GoodSignup();
        req.AccountType = "admin";
        Assert.NotEmpty(Check(req));
    }

    [Theory]
    [InlineData("customer")]
    [InlineData("staff")]
    [InlineData("Staff")]
    public void Signup_Customer_And_Staff_Account_Types_Are_Valid(string type)
    {
        var req = GoodSignup();
        req.AccountType = type;
        Assert.Empty(Check(req));
    }

    // ---------- Customer ----------

    private static CreateCustomerRequest GoodCustomer() => new()
    {
        Name = "Bilal Khan",
        Cnic = "35202-1234567-1",
        Phone = "03211234567",
        Email = "bilal@gmail.com",
        LicenceNo = "LHR-12345",
        LicenceExpiry = DateTime.Today.AddYears(2)
    };

    [Fact]
    public void Customer_With_Good_Data_Is_Valid()
    {
        Assert.Empty(Check(GoodCustomer()));
    }

    [Fact]
    public void Customer_Bad_Cnic_Is_Rejected()
    {
        var req = GoodCustomer();
        req.Cnic = "3520212345671";
        Assert.NotEmpty(Check(req));
    }

    [Fact]
    public void Customer_Bad_Phone_Is_Rejected()
    {
        var req = GoodCustomer();
        req.Phone = "abc";
        Assert.NotEmpty(Check(req));
    }

    [Fact]
    public void Customer_With_Expired_Licence_Is_Rejected()
    {
        var req = GoodCustomer();
        req.LicenceExpiry = DateTime.Today.AddDays(-1);
        Assert.NotEmpty(Check(req));
    }

    [Fact]
    public void Customer_Licence_Expiring_Today_Is_Rejected()
    {
        var req = GoodCustomer();
        req.LicenceExpiry = DateTime.Today;
        Assert.NotEmpty(Check(req));
    }

    // ---------- Vehicle ----------

    private static CreateVehicleRequest GoodVehicle() => new()
    {
        RegNo = "LEA-1234",
        Make = "Toyota",
        Model = "Corolla",
        VehicleType = "car",
        DailyRate = 8000m,
        Seats = 5,
        Transmission = "automatic"
    };

    [Fact]
    public void Vehicle_With_Good_Data_Is_Valid()
    {
        Assert.Empty(Check(GoodVehicle()));
    }

    [Fact]
    public void Vehicle_Unknown_Type_Is_Rejected()
    {
        var req = GoodVehicle();
        req.VehicleType = "boat";
        Assert.NotEmpty(Check(req));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-500)]
    [InlineData(5000000)]
    public void Vehicle_Bad_Daily_Rate_Is_Rejected(int rate)
    {
        var req = GoodVehicle();
        req.DailyRate = rate;
        Assert.NotEmpty(Check(req));
    }

    [Fact]
    public void Vehicle_Bad_Transmission_Is_Rejected()
    {
        var req = GoodVehicle();
        req.Transmission = "robot";
        Assert.NotEmpty(Check(req));
    }

    // ---------- Maintenance ----------

    [Fact]
    public void Maintenance_Negative_Cost_Is_Rejected()
    {
        var req = new CreateMaintenanceRequest
        {
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(2),
            Cost = -10m
        };
        Assert.NotEmpty(Check(req));
    }

    [Fact]
    public void Maintenance_With_Good_Data_Is_Valid()
    {
        var req = new CreateMaintenanceRequest
        {
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(2),
            Description = "Oil change",
            Cost = 3500m
        };
        Assert.Empty(Check(req));
    }
}
