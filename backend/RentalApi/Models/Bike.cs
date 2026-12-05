namespace RentalApi.Models;

public class Bike : Vehicle
{
    public int EngineCc { get; set; }
    public bool HelmetIncluded { get; set; } = true;

    public override string VehicleType => "bike";

    public override decimal CalculateRent(int days)
    {
        if (days <= 0)
            throw new ArgumentOutOfRangeException(nameof(days), "Days must be at least 1.");
        return days * DailyRate;
    }

    // Bikes: deposit is 150% of one day's rate
    public override decimal CalculateDeposit() => DailyRate * 1.5m;
}