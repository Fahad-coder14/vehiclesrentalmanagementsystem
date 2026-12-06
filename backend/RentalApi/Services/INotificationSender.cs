namespace RentalApi.Services;

public interface INotificationSender
{
    string Channel { get; }
    Task SendAsync(string recipient, string message);
}