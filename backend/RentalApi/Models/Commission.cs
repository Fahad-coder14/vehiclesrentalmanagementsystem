namespace RentalApi.Models;

public class Commission
{
    public int CommissionId { get; set; }
    public int RentalId { get; set; }
    public int UserId { get; set; }
    public decimal RatePercent { get; set; }
    public decimal Amount { get; set; }
    public DateTime CalculatedAt { get; set; } = DateTime.Now;
}