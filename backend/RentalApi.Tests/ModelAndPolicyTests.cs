using RentalApi.Exceptions;
using RentalApi.Models;
using RentalApi.Policies;

namespace RentalApi.Tests;

public class ModelAndPolicyTests
{
    // ---------- Damage fine ----------

    private static FineContext WithInspection(Inspection? inspection) =>
        new(new Rental { Inspection = inspection }, 0m, 0, DateTime.Today);

    [Fact]
    public void Damage_Fine_Equals_The_Inspection_Damage_Charge()
    {
        var policy = new DamageFine();
        var ctx = WithInspection(new Inspection { DamageCharge = 4500m });
        Assert.Equal(4500m, policy.Calculate(ctx));
    }

    [Fact]
    public void Damage_Fine_Is_Zero_Without_An_Inspection()
    {
        var policy = new DamageFine();
        Assert.Equal(0m, policy.Calculate(WithInspection(null)));
    }

    [Fact]
    public void Damage_Fine_Type_Matches_Database()
    {
        Assert.Equal("damage", new DamageFine().FineType);
    }

    // ---------- Rental ----------

    [Fact]
    public void Rental_Days_Counts_The_First_And_Last_Day()
    {
        var rental = new Rental { StartDate = new DateTime(2026, 12, 10), EndDate = new DateTime(2026, 12, 12) };
        Assert.Equal(3, rental.Days);
    }

    [Fact]
    public void Same_Day_Rental_Is_One_Day()
    {
        var rental = new Rental { StartDate = new DateTime(2026, 12, 10), EndDate = new DateTime(2026, 12, 10) };
        Assert.Equal(1, rental.Days);
    }

    [Fact]
    public void Active_Rental_Past_Its_End_Date_Is_Overdue()
    {
        var rental = new Rental { Status = "active", EndDate = new DateTime(2026, 12, 3) };
        Assert.True(rental.IsOverdue(new DateTime(2026, 12, 4)));
    }

    [Fact]
    public void Rental_On_Its_Last_Day_Is_Not_Overdue()
    {
        var rental = new Rental { Status = "active", EndDate = new DateTime(2026, 12, 3) };
        Assert.False(rental.IsOverdue(new DateTime(2026, 12, 3)));
    }

    [Fact]
    public void Returned_Rental_Is_Not_Overdue()
    {
        var rental = new Rental
        {
            Status = "active",
            EndDate = new DateTime(2026, 12, 3),
            ActualReturnDate = new DateTime(2026, 12, 4)
        };
        Assert.False(rental.IsOverdue(new DateTime(2026, 12, 10)));
    }

    [Fact]
    public void Booked_Rental_Is_Not_Overdue()
    {
        var rental = new Rental { Status = "booked", EndDate = new DateTime(2026, 12, 3) };
        Assert.False(rental.IsOverdue(new DateTime(2026, 12, 10)));
    }

    // ---------- Fleet ----------

    [Fact]
    public void Fleet_Finds_A_Vehicle_By_Reg_No_Ignoring_Case()
    {
        var fleet = new Fleet();
        fleet.Add(new Car { RegNo = "LEA-1234" });
        Assert.NotNull(fleet.FindByRegNo("lea-1234"));
    }

    [Fact]
    public void Fleet_Returns_Null_For_An_Unknown_Reg_No()
    {
        var fleet = new Fleet();
        fleet.Add(new Car { RegNo = "LEA-1234" });
        Assert.Null(fleet.FindByRegNo("XYZ-0000"));
    }

    [Fact]
    public void Fleet_Active_Vehicles_Skips_Inactive_Ones()
    {
        var fleet = new Fleet();
        fleet.Add(new Car { RegNo = "LEA-1234", IsActive = true });
        fleet.Add(new Bike { RegNo = "LHR-9001", IsActive = false });
        Assert.Single(fleet.ActiveVehicles());
    }

    [Fact]
    public void Fleet_Remove_Takes_The_Vehicle_Out()
    {
        var fleet = new Fleet();
        var car = new Car { RegNo = "LEA-1234" };
        fleet.Add(car);
        Assert.True(fleet.Remove(car));
        Assert.Empty(fleet.Vehicles);
    }

    // ---------- Auth exception ----------

    [Fact]
    public void Auth_Exception_Defaults_To_Status_400()
    {
        var ex = new AuthException("Wrong code.");
        Assert.Equal(400, ex.StatusCode);
    }

    [Fact]
    public void Auth_Exception_Keeps_A_Custom_Status_Code()
    {
        var ex = new AuthException("Already registered.", 409);
        Assert.Equal(409, ex.StatusCode);
    }

    [Fact]
    public void Auth_Exception_Keeps_Its_Message()
    {
        var ex = new AuthException("Wrong code.");
        Assert.Equal("Wrong code.", ex.Message);
    }
}