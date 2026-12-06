using System.ComponentModel.DataAnnotations;

namespace RentalApi.Models;

public class ReturnRequest
{
    // Leave empty to use today's date
    public DateTime? ReturnDate { get; set; }

    [Range(0, 10000000)]
    public decimal DamageCharge { get; set; }

    public string? ConditionNotes { get; set; }
}