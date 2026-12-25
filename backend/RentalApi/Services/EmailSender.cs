using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace RentalApi.Services;

// Sends real emails through Gmail (SMTP) using MailKit.
// If the Email settings are missing, it only prints the message in PowerShell.
public class EmailSender : INotificationSender
{
    private readonly ILogger<EmailSender> _logger;
    private readonly IConfiguration _config;

    public EmailSender(ILogger<EmailSender> logger, IConfiguration config)
    {
        _logger = logger;
        _config = config;
    }

    public string Channel => "email";

    public async Task SendAsync(string recipient, string message)
    {
        string? from = _config["Email:Address"];
        string? appPassword = _config["Email:AppPassword"];

        // Always print it too, so we can see it in PowerShell.
        _logger.LogWarning("EMAIL to {Recipient}: {Message}", recipient, message);

        if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(appPassword))
            return; // not configured: print only

        // Only verification codes are really sent.
        // (The sample customers in the database have fake addresses.)
        if (!message.Contains("verification code"))
            return;

        try
        {
            var mail = new MimeMessage();
            mail.From.Add(new MailboxAddress("Rental System", from));
            mail.To.Add(MailboxAddress.Parse(recipient));
            mail.Subject = "Your verification code";
            mail.Body = new TextPart("plain") { Text = message };

            using var client = new SmtpClient();
            await client.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(from, appPassword);
            await client.SendAsync(mail);
            await client.DisconnectAsync(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Could not send the email to {Recipient}", recipient);
        }
    }
}