namespace RentalApi.Services;

// Same idea as EmailSender: prints the SMS for now.
public class SmsSender : INotificationSender
{
    private readonly ILogger<SmsSender> _logger;

    public SmsSender(ILogger<SmsSender> logger)
    {
        _logger = logger;
    }

    public string Channel => "sms";

    public Task SendAsync(string recipient, string message)
    {
        _logger.LogWarning("SMS to {Recipient}: {Message}", recipient, message);
        return Task.CompletedTask;
    }
}