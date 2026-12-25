using System.ComponentModel.DataAnnotations;

namespace RentalApi.Models;

public class CreateMaintenanceRequest
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    [StringLength(200, ErrorMessage = "Description must be 200 characters or less.")]
    public string? Description { get; set; }

    [Range(0, 10000000, ErrorMessage = "Cost must be between 0 and 10,000,000.")]
    public decimal Cost { get; set; }
}
