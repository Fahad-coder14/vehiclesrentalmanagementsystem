namespace RentalApi.Policies;

// Cancelling within one day of the start date costs 20% of the rent
public class CancellationFine : IFinePolicy
{
    private const decimal Share = 0.20m;

    public string FineType => "cancellation";

    public decimal Calculate(FineContext context)
    {
        var rental = context.Rental;
        var lastFreeDay = rental.StartDate.Date.AddDays(-1);
        return context.Today.Date > lastFreeDay ? rental.RentAmount * Share : 0;
    }
}