using Microsoft.Data.SqlClient;
using RentalApi.Models;

namespace RentalApi.Repositories;

public class CancellationRepository
{
    private readonly string _cs;

    public CancellationRepository(IConfiguration config)
    {
        _cs = config.GetConnectionString("RentalDb")
            ?? throw new InvalidOperationException("Missing connection string RentalDb");
    }

    // Cancels a booked rental, saves the fine and the deposit refund, all in one transaction.
    public async Task<CancelSummary> CancelAsync(int rentalId, decimal fee)
    {
        await using var conn = new SqlConnection(_cs);
        await conn.OpenAsync();
        await using var tx = (SqlTransaction)await conn.BeginTransactionAsync();

        try
        {
            // 1. Only a 'booked' rental can be cancelled
            await using (var cmd = new SqlCommand(
                "UPDATE rentals SET status = 'cancelled' WHERE rental_id = @id AND status = 'booked'",
                conn, tx))
            {
                cmd.Parameters.AddWithValue("@id", rentalId);
                if (await cmd.ExecuteNonQueryAsync() == 0)
                    throw new InvalidOperationException("Only a booked rental can be cancelled.");
            }

            // 2. Read the deposit that was paid
            decimal deposit;
            await using (var cmd = new SqlCommand(
                "SELECT deposit_amount FROM rentals WHERE rental_id = @id", conn, tx))
            {
                cmd.Parameters.AddWithValue("@id", rentalId);
                deposit = (decimal)(await cmd.ExecuteScalarAsync())!;
            }

            decimal refund = Math.Max(deposit - fee, 0);
            decimal extra = Math.Max(fee - deposit, 0);

            // 3. Save the fine and its payment
            if (fee > 0)
            {
                await ExecAsync(conn, tx,
                    @"INSERT INTO fines (rental_id, fine_type, amount, reason)
                      VALUES (@id, 'cancellation', @amt, 'Cancelled within one day of start date')",
                    rentalId, fee);

                await ExecAsync(conn, tx,
                    "INSERT INTO payments (rental_id, payment_type, amount) VALUES (@id, 'fine', @amt)",
                    rentalId, fee);
            }

            // 4. Give back what is left of the deposit
            if (refund > 0)
            {
                await ExecAsync(conn, tx,
                    "INSERT INTO payments (rental_id, payment_type, amount) VALUES (@id, 'refund', @amt)",
                    rentalId, refund);
            }

            await tx.CommitAsync();
            return new CancelSummary(rentalId, fee, refund, extra);
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    private static async Task ExecAsync(SqlConnection conn, SqlTransaction tx, string sql, int id, decimal amount)
    {
        await using var cmd = new SqlCommand(sql, conn, tx);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@amt", amount);
        await cmd.ExecuteNonQueryAsync();
    }
}