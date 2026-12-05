namespace RentalApi.Models;

public abstract class Vehicle
{
    public int VehicleId { get; set; }
    public string RegNo { get; set; } = string.Empty;
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public decimal DailyRate { get; set; }
    public bool IsActive { get; set; } = true;

    // Each type must say what it is and how it calculates its own money
    public abstract string VehicleType { get; }
    public abstract decimal CalculateRent(int days);
    public abstract decimal CalculateDeposit();
}