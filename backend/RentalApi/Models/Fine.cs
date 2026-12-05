namespace RentalApi.Models;

public class Fine
{
    public int FineId { get; set; }
    public int RentalId { get; set; }
    public string FineType { get; set; } = "late_return";   // late_return, damage, cancellation
    public decimal Amount { get; set; }
    public string? Reason { get; set; }
    public bool DeductedFromDeposit { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}