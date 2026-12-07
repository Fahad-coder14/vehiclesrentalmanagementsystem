using RentalApi.Models;
using RentalApi.Policies;

namespace RentalApi.Tests;

public class FinePolicyTests
{
    private static FineContext Late(DateTime end, DateTime? returned, decimal dailyRate = 2000m, int previous = 0) =>
        new(new Rental { EndDate = end, ActualReturnDate = returned }, dailyRate, previous, DateTime.Today);

    // ---------- Late return ----------

    [Fact]
    public void Late_Return_Within_Grace_Day_Has_No_Fine()
    {
        var policy = new LateReturnFine();
        var ctx = Late(new DateTime(2026, 12, 3), new DateTime(2026, 12, 4));   // 1 day late
        Assert.Equal(0m, policy.Calculate(ctx));
    }

    [Fact]
    public void Late_Return_Charges_25_Percent_Of_Daily_Rate_After_Grace()
    {
        var policy = new LateReturnFine();
        var ctx = Late(new DateTime(2026, 12, 3), new DateTime(2026, 12, 6));   // 3 days late, 2 chargeable
        Assert.Equal(1000m, policy.Calculate(ctx));                              // 2 x 2000 x 0.25
    }

    [Fact]
    public void Repeat_Offender_Pays_50_Percent_More_Per_Earlier_Late_Return()
    {
        var policy = new LateReturnFine();
        var ctx = Late(new DateTime(2026, 12, 3), new DateTime(2026, 12, 6), previous: 1);
        Assert.Equal(1500m, policy.Calculate(ctx));                              // 1000 x 1.5
    }

    [Fact]
    public void Zero_Grace_Days_Charges_From_The_First_Late_Day()
    {
        var policy = new LateReturnFine(graceDays: 0);
        var ctx = Late(new DateTime(2026, 12, 3), new DateTime(2026, 12, 4));
        Assert.Equal(500m, policy.Calculate(ctx));                               // 1 x 2000 x 0.25
    }

    [Fact]
    public void Not_Yet_Returned_Has_No_Late_Fine()
    {
        var policy = new LateReturnFine();
        var ctx = Late(new DateTime(2026, 12, 3), null);
        Assert.Equal(0m, policy.Calculate(ctx));
    }

    [Fact]
    public void Late_Return_Fine_Type_Matches_Database()
    {
        Assert.Equal("late_return", new LateReturnFine().FineType);
    }

    // ---------- Cancellation ----------

    private static FineContext Cancel(DateTime start, DateTime today, decimal rent = 30000m) =>
        new(new Rental { StartDate = start, RentAmount = rent }, 0m, 0, today);

    [Fact]
    public void Cancelling_A_Week_Before_Start_Is_Free()
    {
        var policy = new CancellationFine();
        Assert.Equal(0m, policy.Calculate(Cancel(new DateTime(2026, 12, 10), new DateTime(2026, 12, 3))));
    }

    [Fact]
    public void Cancelling_The_Day_Before_Start_Is_Still_Free()
    {
        var policy = new CancellationFine();
        Assert.Equal(0m, policy.Calculate(Cancel(new DateTime(2026, 12, 10), new DateTime(2026, 12, 9))));
    }

    [Fact]
    public void Cancelling_On_The_Start_Date_Costs_20_Percent_Of_The_Rent()
    {
        var policy = new CancellationFine();
        Assert.Equal(6000m, policy.Calculate(Cancel(new DateTime(2026, 12, 10), new DateTime(2026, 12, 10))));
    }

    [Fact]
    public void Cancellation_Fine_Type_Matches_Database()
    {
        Assert.Equal("cancellation", new CancellationFine().FineType);
    }
}