using RentalApi.Models;

namespace RentalApi.Tests;

public class VehicleTests
{
    [Fact]
    public void Car_Rent_Is_Days_Times_DailyRate()
    {
        Vehicle car = new Car { DailyRate = 10000m };
        Assert.Equal(30000m, car.CalculateRent(3));
    }

    [Fact]
    public void Car_Deposit_Is_125_Percent_Of_DailyRate()
    {
        Vehicle car = new Car { DailyRate = 10000m };
        Assert.Equal(12500m, car.CalculateDeposit());
    }

    [Fact]
    public void Bike_Rent_Is_Days_Times_DailyRate()
    {
        Vehicle bike = new Bike { DailyRate = 1500m };
        Assert.Equal(4500m, bike.CalculateRent(3));
    }

    [Fact]
    public void Bike_Deposit_Is_150_Percent_Of_DailyRate()
    {
        Vehicle bike = new Bike { DailyRate = 1500m };
        Assert.Equal(2250m, bike.CalculateDeposit());
    }

    [Fact]
    public void Van_Rent_Adds_A_Flat_Fee()
    {
        Vehicle van = new Van { DailyRate = 7000m };
        Assert.Equal(22000m, van.CalculateRent(3));   // 3 x 7000 + 1000
    }

    [Fact]
    public void Van_Deposit_Is_120_Percent_Of_DailyRate()
    {
        Vehicle van = new Van { DailyRate = 7000m };
        Assert.Equal(8400m, van.CalculateDeposit());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    public void Zero_Or_Negative_Days_Is_Rejected(int days)
    {
        Vehicle car = new Car { DailyRate = 10000m };
        Assert.Throws<ArgumentOutOfRangeException>(() => car.CalculateRent(days));
    }

    [Fact]
    public void Each_Subclass_Reports_Its_Own_Type()
    {
        Assert.Equal("car", new Car().VehicleType);
        Assert.Equal("bike", new Bike().VehicleType);
        Assert.Equal("van", new Van().VehicleType);
    }
}