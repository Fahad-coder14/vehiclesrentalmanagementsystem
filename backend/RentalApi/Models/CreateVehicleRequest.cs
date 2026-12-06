namespace RentalApi.Models;

public class CreateVehicleRequest
{
    public string RegNo { get; set; } = "";
    public string Make { get; set; } = "";
    public string Model { get; set; } = "";
    public string VehicleType { get; set; } = "";   // car, bike or van
    public decimal DailyRate { get; set; }

    // Car and Van
    public int Seats { get; set; }
    public string Transmission { get; set; } = "manual";   // Car only
    // Bike
    public int EngineCc { get; set; }
    public bool HelmetIncluded { get; set; } = true;
    // Van
    public int LoadCapacityKg { get; set; }
}