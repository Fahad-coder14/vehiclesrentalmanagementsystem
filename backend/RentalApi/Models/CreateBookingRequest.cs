using System.ComponentModel.DataAnnotations;

namespace RentalApi.Models;

public class CreateBookingRequest
{
    [Range(1, int.MaxValue)] public int CustomerId { get; set; }
    [Range(1, int.MaxValue)] public int VehicleId { get; set; }
    [Range(1, int.MaxValue)] public int UserId { get; set; }   // staff member; replaced by login later
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}