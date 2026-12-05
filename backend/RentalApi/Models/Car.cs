namespace RentalApi.Models;

public class Car : Vehicle
{
    public int Seats { get; set; }
    public string Transmission { get; set; } = "manual";

    public override string VehicleType => "car";

    public override decimal CalculateRent(int days)
    {
        if (days <= 0)
            throw new ArgumentOutOfRangeException(nameof(days), "Days must be at least 1.");
        return days * DailyRate;
    }

    // Cars: deposit is 125% of one day's rate
    public override decimal CalculateDeposit() => DailyRate * 1.25m;
}