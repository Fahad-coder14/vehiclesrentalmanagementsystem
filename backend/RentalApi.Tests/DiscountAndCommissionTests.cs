using RentalApi.Policies;

namespace RentalApi.Tests;

public class DiscountAndCommissionTests
{
    // ---------- Long rental discount ----------

    [Theory]
    [InlineData(1, 0)]
    [InlineData(2, 0)]
    [InlineData(3, 1500)]      // 5% of 30000
    [InlineData(4, 1500)]
    [InlineData(5, 3000)]      // 10%
    [InlineData(6, 3000)]
    [InlineData(7, 4500)]      // 15%
    [InlineData(30, 4500)]
    public void Discount_Grows_With_Rental_Length(int days, decimal expected)
    {
        IDiscountPolicy policy = new LongRentalDiscount();
        Assert.Equal(expected, policy.Calculate(30000m, days));
    }

    [Fact]
    public void Discount_Is_Rounded_To_Two_Decimals()
    {
        IDiscountPolicy policy = new LongRentalDiscount();
        Assert.Equal(16.67m, policy.Calculate(333.33m, 3));   // 5% of 333.33 = 16.6665
    }

    // ---------- Commission ----------

    [Fact]
    public void Commission_Defaults_To_5_Percent()
    {
        ICommissionPolicy policy = new PercentageCommission();
        Assert.Equal(1200m, policy.Calculate(24000m));
    }

    [Fact]
    public void Commission_Rate_Can_Be_Changed()
    {
        ICommissionPolicy policy = new PercentageCommission(10m);
        Assert.Equal(2400m, policy.Calculate(24000m));
    }

    [Fact]
    public void Commission_On_Zero_Rent_Is_Zero()
    {
        ICommissionPolicy policy = new PercentageCommission();
        Assert.Equal(0m, policy.Calculate(0m));
    }
}