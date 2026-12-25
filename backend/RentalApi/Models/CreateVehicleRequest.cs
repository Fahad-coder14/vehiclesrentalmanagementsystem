using System.ComponentModel.DataAnnotations;

namespace RentalApi.Models;

public class CreateVehicleRequest
{
    [Required(ErrorMessage = "Registration number is required.")]
    [StringLength(15, MinimumLength = 3, ErrorMessage = "Registration number must be 3 to 15 characters.")]
    [RegularExpression(@"^[A-Za-z0-9 -]+$", ErrorMessage = "Registration number can only have letters, numbers, space and -")]
    public string RegNo { get; set; } = "";

    [Required(ErrorMessage = "Make is required.")]
    [StringLength(40, MinimumLength = 2, ErrorMessage = "Make must be 2 to 40 characters.")]
    public string Make { get; set; } = "";

    [Required(ErrorMessage = "Model is required.")]
    [StringLength(40, MinimumLength = 1, ErrorMessage = "Model must be 1 to 40 characters.")]
    public string Model { get; set; } = "";

    [Required]
    [RegularExpression(@"^(?i)(car|bike|van)$", ErrorMessage = "VehicleType must be car, bike or van.")]
    public string VehicleType { get; set; } = "";   // car, bike or van

    [Range(100, 1000000, ErrorMessage = "Daily rate must be between 100 and 1,000,000.")]
    public decimal DailyRate { get; set; }

    // Car and Van
    [Range(0, 60, ErrorMessage = "Seats must be between 0 and 60.")]
    public int Seats { get; set; }

    [RegularExpression(@"^(?i)(manual|automatic)$", ErrorMessage = "Transmission must be manual or automatic.")]
    public string Transmission { get; set; } = "manual";   // Car only

    // Bike
    [Range(0, 2000, ErrorMessage = "Engine size must be between 0 and 2000 cc.")]
    public int EngineCc { get; set; }

    public bool HelmetIncluded { get; set; } = true;

    // Van
    [Range(0, 20000, ErrorMessage = "Load capacity must be between 0 and 20000 kg.")]
    public int LoadCapacityKg { get; set; }
}
