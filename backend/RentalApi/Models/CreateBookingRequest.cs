using System.ComponentModel.DataAnnotations;

namespace RentalApi.Models;

public class CreateBookingRequest
{
    [Range(1, int.MaxValue)] public int CustomerId { get; set; }
    [Range(1, int.MaxValue)] public int VehicleId { get; set; }
    public int UserId { get; set; }   // ignored: the server takes it from the login token
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}
