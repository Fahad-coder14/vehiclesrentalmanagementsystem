namespace RentalApi.Models;

public record CancelSummary(
    int RentalId,
    decimal CancellationFee,
    decimal DepositRefund,
    decimal ExtraToCollect);