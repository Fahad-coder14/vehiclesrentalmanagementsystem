namespace RentalApi.Models;

public class Reminder
{
    public int ReminderId { get; set; }
    public int RentalId { get; set; }
    public string ReminderType { get; set; } = "return_reminder";   // return_reminder, overdue_alert
    public string Channel { get; set; } = "email";                  // email, sms
    public DateTime ScheduledFor { get; set; }
    public string Status { get; set; } = "pending";                 // pending, sent, failed
    public DateTime? SentAt { get; set; }
}