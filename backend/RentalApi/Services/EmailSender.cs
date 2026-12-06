namespace RentalApi.Services;

// For now this only prints the message in the PowerShell window.
// Later we replace the Console line with real MailKit code.
public class EmailSender : INotificationSender
{
    private readonly ILogger<EmailSender> _logger;

    public EmailSender(ILogger<EmailSender> logger)
    {
        _logger = logger;
    }

    public string Channel => "email";

    public Task SendAsync(string recipient, string message)
    {
        _logger.LogWarning("EMAIL to {Recipient}: {Message}", recipient, message);
        return Task.CompletedTask;
    }
}