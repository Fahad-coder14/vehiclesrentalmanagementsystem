namespace RentalApi.Models;

public class Inspection
{
    public int InspectionId { get; set; }
    public int RentalId { get; set; }
    public DateTime InspectedAt { get; set; } = DateTime.Now;
    public string? ConditionNotes { get; set; }
    public decimal DamageCharge { get; set; }
}