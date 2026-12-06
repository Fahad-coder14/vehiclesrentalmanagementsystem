namespace RentalApi.Models;

public class CreateMaintenanceRequest
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string? Description { get; set; }
    public decimal Cost { get; set; }
}