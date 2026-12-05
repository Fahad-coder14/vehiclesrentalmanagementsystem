namespace RentalApi.Models;

public class Rental
{
    public int RentalId { get; set; }
    public int CustomerId { get; set; }
    public int VehicleId { get; set; }
    public int UserId { get; set; }          // staff member who completes the rental

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public DateTime? ActualReturnDate { get; set; }   // null until returned

    public string Status { get; set; } = "booked";    // booked, active, returned, cancelled

    public decimal RentAmount { get; set; }
    public decimal Discount { get; set; }
    public decimal DepositAmount { get; set; }

    // Composition: a Rental owns its payments and its inspection
    public List<Payment> Payments { get; } = new();
    public Inspection? Inspection { get; set; }

    // Number of days, counting both the first and the last day
    public int Days => (EndDate.Date - StartDate.Date).Days + 1;

    public bool IsOverdue(DateTime today) =>
        Status == "active" && ActualReturnDate == null && EndDate.Date < today.Date;
}