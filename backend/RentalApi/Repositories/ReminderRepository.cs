using Microsoft.Data.SqlClient;
using RentalApi.Models;

namespace RentalApi.Repositories;

public class ReminderRepository
{
    private readonly string _cs;

    public ReminderRepository(IConfiguration config)
    {
        _cs = config.GetConnectionString("RentalDb")
            ?? throw new InvalidOperationException("Missing connection string RentalDb");
    }

    // Creates one overdue alert for every active rental that is late and has none yet.
    public async Task<int> CreateOverdueAlertsAsync()
    {
        const string sql = @"
            INSERT INTO reminders (rental_id, reminder_type, channel, scheduled_for)
            SELECT r.rental_id, 'overdue_alert',
                   CASE WHEN c.email IS NOT NULL THEN 'email' ELSE 'sms' END,
                   CAST(GETDATE() AS DATE)
            FROM rentals r
            JOIN customers c ON c.customer_id = r.customer_id
            WHERE r.status = 'active'
              AND r.actual_return_date IS NULL
              AND r.end_date < CAST(GETDATE() AS DATE)
              AND NOT EXISTS (SELECT 1 FROM reminders x
                              WHERE x.rental_id = r.rental_id
                                AND x.reminder_type = 'overdue_alert')";

        await using var conn = new SqlConnection(_cs);
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        return await cmd.ExecuteNonQueryAsync();
    }

    // Pending reminders that are due today or earlier, for rentals still open.
    public async Task<List<ReminderJob>> GetDueAsync()
    {
        const string sql = @"
            SELECT rem.reminder_id, rem.rental_id, rem.reminder_type, rem.channel,
                   c.name, c.email, c.phone, v.reg_no, r.end_date
            FROM reminders rem
            JOIN rentals   r ON r.rental_id   = rem.rental_id
            JOIN customers c ON c.customer_id = r.customer_id
            JOIN vehicles  v ON v.vehicle_id  = r.vehicle_id
            WHERE rem.status = 'pending'
              AND rem.scheduled_for <= CAST(GETDATE() AS DATE)
              AND r.status IN ('booked','active')
            ORDER BY rem.reminder_id";

        var list = new List<ReminderJob>();

        await using var conn = new SqlConnection(_cs);
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
        {
            list.Add(new ReminderJob(
                r.GetInt32(0), r.GetInt32(1), r.GetString(2), r.GetString(3),
                r.GetString(4), r.IsDBNull(5) ? null : r.GetString(5),
                r.GetString(6), r.GetString(7), r.GetDateTime(8)));
        }
        return list;
    }

    public async Task MarkAsync(int reminderId, bool sent)
    {
        const string sql = @"
            UPDATE reminders
            SET status = @status, sent_at = CASE WHEN @status = 'sent' THEN SYSDATETIME() ELSE NULL END
            WHERE reminder_id = @id";

        await using var conn = new SqlConnection(_cs);
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", reminderId);
        cmd.Parameters.AddWithValue("@status", sent ? "sent" : "failed");
        await cmd.ExecuteNonQueryAsync();
    }
}