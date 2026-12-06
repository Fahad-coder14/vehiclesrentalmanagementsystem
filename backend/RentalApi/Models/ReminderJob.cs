namespace RentalApi.Models;

public record ReminderJob(
    int ReminderId,
    int RentalId,
    string ReminderType,
    string Channel,
    string CustomerName,
    string? Email,
    string Phone,
    string RegNo,
    DateTime EndDate);