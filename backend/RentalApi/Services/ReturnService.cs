using RentalApi.Models;
using RentalApi.Policies;
using RentalApi.Repositories;

namespace RentalApi.Services;

public class ReturnService
{
    private readonly RentalRepository _rentals;
    private readonly VehicleRepository _vehicles;
    private readonly IEnumerable<IFinePolicy> _finePolicies;
    private readonly ICommissionPolicy _commissionPolicy;

    public ReturnService(
        RentalRepository rentals,
        VehicleRepository vehicles,
        IEnumerable<IFinePolicy> finePolicies,
        ICommissionPolicy commissionPolicy)
    {
        _rentals = rentals;
        _vehicles = vehicles;
        _finePolicies = finePolicies;
        _commissionPolicy = commissionPolicy;
    }

    // booked -> active (the customer collects the vehicle)
    public async Task PickUpAsync(int rentalId)
    {
        _ = await _rentals.GetByIdAsync(rentalId)
            ?? throw new KeyNotFoundException($"Rental {rentalId} not found.");

        if (!await _rentals.MarkPickedUpAsync(rentalId))
            throw new InvalidOperationException("Only a booked rental can be picked up.");
    }

    // active -> returned, with fines, refund and commission
    public async Task<ReturnSummary> ReturnAsync(int rentalId, ReturnRequest request, int staffUserId)
    {
        var rental = await _rentals.GetByIdAsync(rentalId)
            ?? throw new KeyNotFoundException($"Rental {rentalId} not found.");

        if (rental.Status != "active")
            throw new InvalidOperationException("Only an active rental can be returned. Pick it up first.");

        var vehicle = await _vehicles.GetByIdAsync(rental.VehicleId)
            ?? throw new KeyNotFoundException($"Vehicle {rental.VehicleId} not found.");

        var returnDate = (request.ReturnDate ?? DateTime.Today).Date;
        if (returnDate < rental.StartDate.Date)
            throw new ArgumentException("The return date cannot be before the start date.");

        rental.ActualReturnDate = returnDate;

        var inspection = new Inspection
        {
            RentalId = rentalId,
            InspectedAt = DateTime.Now,
            ConditionNotes = request.ConditionNotes,
            DamageCharge = request.DamageCharge
        };
        rental.Inspection = inspection;

        // Ask every fine policy (late return, damage) what it charges
        var previousLateReturns = await _rentals.CountLateReturnsAsync(rental.CustomerId);
        var context = new FineContext(rental, vehicle.DailyRate, previousLateReturns, DateTime.Today);

        var fines = new List<Fine>();
        foreach (var policy in _finePolicies)
        {
            var amount = Math.Round(policy.Calculate(context), 2);
            if (amount <= 0) continue;

            fines.Add(new Fine
            {
                RentalId = rentalId,
                FineType = policy.FineType,
                Amount = amount,
                Reason = DescribeFine(policy.FineType, rental, request),
                DeductedFromDeposit = rental.DepositAmount > 0
            });
        }

        // Money: fines are taken from the deposit; the rest is refunded
        var totalFines = fines.Sum(f => f.Amount);
        var rentDue = rental.RentAmount - rental.Discount;
        var refund = Math.Max(rental.DepositAmount - totalFines, 0);
        var extraToCollect = Math.Max(totalFines - rental.DepositAmount, 0);

        var payments = new List<Payment>();
        if (rentDue > 0)
            payments.Add(new Payment { RentalId = rentalId, PaymentType = "rent", Amount = rentDue });
        if (totalFines > 0)
            payments.Add(new Payment { RentalId = rentalId, PaymentType = "fine", Amount = totalFines });
        if (refund > 0)
            payments.Add(new Payment { RentalId = rentalId, PaymentType = "refund", Amount = refund });

        // Staff commission on the rent after discount
        var commission = new Commission
        {
            RentalId = rentalId,
            UserId = staffUserId,
            RatePercent = _commissionPolicy.RatePercent,
            Amount = _commissionPolicy.Calculate(rentDue)
        };

        await _rentals.CompleteReturnAsync(rental, inspection, fines, payments, commission);

        var daysLate = Math.Max((returnDate - rental.EndDate.Date).Days, 0);
        return new ReturnSummary(
            rentalId, returnDate, daysLate, rentDue, totalFines,
            refund, extraToCollect, commission.Amount, fines);
    }

    private static string DescribeFine(string fineType, Rental rental, ReturnRequest request) =>
        fineType switch
        {
            "late_return" =>
                $"Returned {(rental.ActualReturnDate!.Value.Date - rental.EndDate.Date).Days} day(s) after the end date",
            "damage" =>
                string.IsNullOrWhiteSpace(request.ConditionNotes) ? "Damage found at inspection" : request.ConditionNotes!,
            _ => fineType
        };
}
