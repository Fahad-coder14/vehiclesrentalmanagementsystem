namespace RentalApi.Models;

public class Payment
{
    public int PaymentId { get; set; }
    public int RentalId { get; set; }
    public string PaymentType { get; set; } = "rent";   // deposit, rent, fine, refund
    public decimal Amount { get; set; }
    public string Method { get; set; } = "cash";        // cash, card, bank_transfer
    public DateTime PaidAt { get; set; } = DateTime.Now;
}