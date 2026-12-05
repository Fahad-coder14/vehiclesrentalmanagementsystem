namespace RentalApi.Models;

public class Van : Vehicle
{
    public int LoadCapacityKg { get; set; }
    public int Seats { get; set; }

    public override string VehicleType => "van";

    // Vans: daily rate plus a fixed loading and cleaning fee
    public override decimal CalculateRent(int days)
    {
        if (days <= 0)
            throw new ArgumentOutOfRangeException(nameof(days), "Days must be at least 1.");
        return (days * DailyRate) + 1000m;
    }

    // Vans: deposit is 120% of one day's rate
    public override decimal CalculateDeposit() => DailyRate * 1.2m;
}