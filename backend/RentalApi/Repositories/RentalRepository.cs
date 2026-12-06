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

    // Saves the rental AND its deposit payment in ONE transaction (NFR-02)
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

    public async Task<Rental?> GetByIdAsync(int id)
    {
        const string sql = @"
            SELECT rental_id, customer_id, vehicle_id, user_id, start_date, end_date,
                   actual_return_date, status, rent_amount, discount, deposit_amount
            FROM rentals WHERE rental_id = @id";

        using var conn = _db.Create();
        await conn.OpenAsync();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);
        using var r = await cmd.ExecuteReaderAsync();
        if (!await r.ReadAsync()) return null;

        var returned = r.GetOrdinal("actual_return_date");
        return new Rental
        {
            RentalId = r.GetInt32(r.GetOrdinal("rental_id")),
            CustomerId = r.GetInt32(r.GetOrdinal("customer_id")),
            VehicleId = r.GetInt32(r.GetOrdinal("vehicle_id")),
            UserId = r.GetInt32(r.GetOrdinal("user_id")),
            StartDate = r.GetDateTime(r.GetOrdinal("start_date")),
            EndDate = r.GetDateTime(r.GetOrdinal("end_date")),
            ActualReturnDate = r.IsDBNull(returned) ? null : r.GetDateTime(returned),
            Status = r.GetString(r.GetOrdinal("status")),
            RentAmount = r.GetDecimal(r.GetOrdinal("rent_amount")),
            Discount = r.GetDecimal(r.GetOrdinal("discount")),
            DepositAmount = r.GetDecimal(r.GetOrdinal("deposit_amount"))
        };
    }

    // How many late-return fines this customer already has (repeat offenders pay more)
    public async Task<int> CountLateReturnsAsync(int customerId)
    {
        const string sql = @"
            SELECT COUNT(*)
            FROM fines f
            JOIN rentals r ON r.rental_id = f.rental_id
            WHERE r.customer_id = @customerId AND f.fine_type = 'late_return'";

        using var conn = _db.Create();
        await conn.OpenAsync();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@customerId", customerId);
        return (int)(await cmd.ExecuteScalarAsync())!;
    }

    // booked -> active. Returns false when the rental was not in 'booked' status.
    public async Task<bool> MarkPickedUpAsync(int rentalId)
    {
        const string sql = "UPDATE rentals SET status = 'active' WHERE rental_id = @id AND status = 'booked'";

        using var conn = _db.Create();
        await conn.OpenAsync();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", rentalId);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    // Saves the whole return in ONE transaction: status, inspection, fines, payments, commission
    public async Task CompleteReturnAsync(
        Rental rental,
        Inspection inspection,
        IEnumerable<Fine> fines,
        IEnumerable<Payment> payments,
        Commission commission)
    {
        using var conn = _db.Create();
        await conn.OpenAsync();
        using var tx = conn.BeginTransaction();

        try
        {
            await ExecAsync(conn, tx,
                "UPDATE rentals SET status = 'returned', actual_return_date = @date WHERE rental_id = @id",
                ("@date", rental.ActualReturnDate!.Value.Date), ("@id", rental.RentalId));

            await ExecAsync(conn, tx,
                @"INSERT INTO inspections (rental_id, inspected_at, condition_notes, damage_charge)
                  VALUES (@id, @at, @notes, @damage)",
                ("@id", rental.RentalId), ("@at", inspection.InspectedAt),
                ("@notes", inspection.ConditionNotes), ("@damage", inspection.DamageCharge));

            foreach (var f in fines)
                await ExecAsync(conn, tx,
                    @"INSERT INTO fines (rental_id, fine_type, amount, reason, deducted_from_deposit)
                      VALUES (@id, @type, @amount, @reason, @deducted)",
                    ("@id", rental.RentalId), ("@type", f.FineType), ("@amount", f.Amount),
                    ("@reason", f.Reason), ("@deducted", f.DeductedFromDeposit));

            foreach (var p in payments)
                await ExecAsync(conn, tx,
                    @"INSERT INTO payments (rental_id, payment_type, amount, method)
                      VALUES (@id, @type, @amount, @method)",
                    ("@id", rental.RentalId), ("@type", p.PaymentType),
                    ("@amount", p.Amount), ("@method", p.Method));

            await ExecAsync(conn, tx,
                @"INSERT INTO commissions (rental_id, user_id, rate_percent, amount)
                  VALUES (@id, @userId, @rate, @amount)",
                ("@id", rental.RentalId), ("@userId", commission.UserId),
                ("@rate", commission.RatePercent), ("@amount", commission.Amount));

            await tx.CommitAsync();
        }
        catch
        {
            try { await tx.RollbackAsync(); } catch { /* already rolled back */ }
            throw;
        }
    }

    private static async Task ExecAsync(
        SqlConnection conn, SqlTransaction tx, string sql, params (string Name, object? Value)[] args)
    {
        using var cmd = new SqlCommand(sql, conn, tx);
        foreach (var (name, value) in args)
            cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        await cmd.ExecuteNonQueryAsync();
    }
}