using RentalApi.Models;
using RentalApi.Repositories;

namespace RentalApi.Services;

// Runs in the background for as long as the API is running.
public class ReminderWorker : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(1);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ReminderWorker> _logger;

    public ReminderWorker(IServiceScopeFactory scopeFactory, ILogger<ReminderWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await RunOnceAsync();
            }
            catch (Exception ex)
            {
                // One bad round must never stop the worker.
                _logger.LogError(ex, "Reminder worker round failed");
            }

            await Task.Delay(Interval, stoppingToken);
        }
    }

    private async Task RunOnceAsync()
    {
        using var scope = _scopeFactory.CreateScope();
        var repo = scope.ServiceProvider.GetRequiredService<ReminderRepository>();
        var senders = scope.ServiceProvider.GetRequiredService<IEnumerable<INotificationSender>>().ToList();

        await repo.CreateOverdueAlertsAsync();

        foreach (var job in await repo.GetDueAsync())
        {
            var sender = senders.FirstOrDefault(s => s.Channel == job.Channel);
            string? recipient = job.Channel == "email" ? job.Email : job.Phone;

            if (sender == null || string.IsNullOrWhiteSpace(recipient))
            {
                await repo.MarkAsync(job.ReminderId, false);
                continue;
            }

            try
            {
                await sender.SendAsync(recipient, BuildMessage(job));
                await repo.MarkAsync(job.ReminderId, true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Could not send reminder {Id}", job.ReminderId);
                await repo.MarkAsync(job.ReminderId, false);
            }
        }
    }

    private static string BuildMessage(ReminderJob job)
    {
        string date = job.EndDate.ToString("dd MMM yyyy");
        return job.ReminderType == "overdue_alert"
            ? $"Dear {job.CustomerName}, vehicle {job.RegNo} was due back on {date} and is now overdue. Please return it as soon as possible."
            : $"Dear {job.CustomerName}, vehicle {job.RegNo} is due back on {date}. Please return it on time to avoid late fines.";
    }
}