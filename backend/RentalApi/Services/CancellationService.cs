using RentalApi.Models;
using RentalApi.Policies;
using RentalApi.Repositories;

namespace RentalApi.Services;

public class CancellationService
{
    private readonly RentalRepository _rentals;
    private readonly CancellationRepository _cancellations;
    private readonly CancellationFine _policy;

    public CancellationService(
        RentalRepository rentals,
        CancellationRepository cancellations,
        CancellationFine policy)
    {
        _rentals = rentals;
        _cancellations = cancellations;
        _policy = policy;
    }

    public async Task<CancelSummary> CancelAsync(int rentalId)
    {
        var rental = await _rentals.GetByIdAsync(rentalId)
            ?? throw new KeyNotFoundException("Rental not found.");

        var context = new FineContext(
            Rental: rental,
            DailyRate: 0m,
            PreviousLateReturns: 0,
            Today: DateTime.Today);

        decimal fee = _policy.Calculate(context);

        return await _cancellations.CancelAsync(rentalId, fee);
    }
}