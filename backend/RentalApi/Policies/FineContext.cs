using RentalApi.Models;

namespace RentalApi.Policies;

public record FineContext(
    Rental Rental,
    decimal DailyRate,
    int PreviousLateReturns,
    DateTime Today);