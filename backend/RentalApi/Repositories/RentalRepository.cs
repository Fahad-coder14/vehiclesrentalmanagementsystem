using Microsoft.Data.SqlClient;
using RentalApi.Data;
using RentalApi.Models;

namespace RentalApi.Repositories;

public class RentalRepository
{
    private readonly DbConnectionFactory _db;

    public RentalRepository(DbConnectionFactory db) => _db = db;

    // True when no active/booked rental and no maintenance overlaps these dates
    public async Task<bool> IsVehicleAvailableAsync(int vehicleId, DateTime start, DateTime end)
    {
        const string sql = @"
            SELECT CASE WHEN
                EXISTS (SELECT 1 FROM rentals
                        WHERE vehicle_id = @vehicleId
                          AND status IN ('booked','active')
                          AND start_date <= @end AND end_date >= @start)
                OR EXISTS (SELECT 1 FROM maintenance
                           WHERE vehicle_id = @vehicleId
                             AND start_date <= @end AND end_date >= @start)
                THEN 0 ELSE 1 END";

        using var conn = _db.Create();
        await conn.OpenAsync();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@vehicleId", vehicleId);
        cmd.Parameters.AddWithValue("@start", start.Date);
        cmd.Parameters.AddWithValue("@end", end.Date);
        return (int)(await cmd.ExecuteScalarAsync())! == 1;
    }

    // Saves the rental AND its deposit payment in ONE transaction (NFR-02):
    // either both are saved, or neither is.
    public async Task<int> CreateBookingAsync(Rental rental, Payment deposit)
    {
        const string rentalSql = @"
            INSERT INTO rentals (customer_id, vehicle_id, user_id, start_date, end_date,
                                 status, rent_amount, discount, deposit_amount)
            VALUES (@customerId, @vehicleId, @userId, @start, @end,
                    @status, @rent, @discount, @deposit);
            SELECT CAST(SCOPE_IDENTITY() AS int);";

        const string paymentSql = @"
            INSERT INTO payments (rental_id, payment_type, amount, method)
            VALUES (@rentalId, @type, @amount, @method)";

        using var conn = _db.Create();
        await conn.OpenAsync();
        using var tx = conn.BeginTransaction();

        try
        {
            int rentalId;

            using (var cmd = new SqlCommand(rentalSql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@customerId", rental.CustomerId);
                cmd.Parameters.AddWithValue("@vehicleId", rental.VehicleId);
                cmd.Parameters.AddWithValue("@userId", rental.UserId);
                cmd.Parameters.AddWithValue("@start", rental.StartDate.Date);
                cmd.Parameters.AddWithValue("@end", rental.EndDate.Date);
                cmd.Parameters.AddWithValue("@status", rental.Status);
                cmd.Parameters.AddWithValue("@rent", rental.RentAmount);
                cmd.Parameters.AddWithValue("@discount", rental.Discount);
                cmd.Parameters.AddWithValue("@deposit", rental.DepositAmount);
                rentalId = (int)(await cmd.ExecuteScalarAsync())!;
            }

            using (var cmd = new SqlCommand(paymentSql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@rentalId", rentalId);
                cmd.Parameters.AddWithValue("@type", deposit.PaymentType);
                cmd.Parameters.AddWithValue("@amount", deposit.Amount);
                cmd.Parameters.AddWithValue("@method", deposit.Method);
                await cmd.ExecuteNonQueryAsync();
            }

            await tx.CommitAsync();
            return rentalId;
        }
        catch
        {
            try { await tx.RollbackAsync(); } catch { /* the database trigger may already have rolled back */ }
            throw;
        }
    }
}