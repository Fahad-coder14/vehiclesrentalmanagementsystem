namespace RentalApi.Models;

public record ReturnSummary(
    int RentalId,
    DateTime ReturnDate,
    int DaysLate,
    decimal RentDue,
    decimal TotalFines,
    decimal DepositRefund,
    decimal ExtraToCollect,
    decimal CommissionAmount,
    List<Fine> Fines);