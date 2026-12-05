namespace RentalApi.Policies;

// Grace period first, then a daily fine that rises for repeat offenders
public class LateReturnFine : IFinePolicy
{
    private readonly int _graceDays;
    private const decimal DailyFineShare = 0.25m;     // 25% of the daily rate per late day
    private const decimal RepeatOffenderRise = 0.5m;  // +50% for each earlier late return

    public LateReturnFine(int graceDays = 1) => _graceDays = graceDays;

    public string FineType => "late_return";

    public decimal Calculate(FineContext context)
    {
        var returned = context.Rental.ActualReturnDate;
        if (returned is null) return 0;

        var daysLate = (returned.Value.Date - context.Rental.EndDate.Date).Days;
        var chargeableDays = daysLate - _graceDays;
        if (chargeableDays <= 0) return 0;

        var multiplier = 1m + RepeatOffenderRise * context.PreviousLateReturns;
        return chargeableDays * context.DailyRate * DailyFineShare * multiplier;
    }
}