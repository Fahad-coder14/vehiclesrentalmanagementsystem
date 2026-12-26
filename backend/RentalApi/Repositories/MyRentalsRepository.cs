using Microsoft.Data.SqlClient;
using RentalApi.Data;

namespace RentalApi.Repositories;

// Read-only rental lists: one customer's own rentals, and all rentals for staff.
public class MyRentalsRepository
{
    private readonly DbConnectionFactory _db;

    public MyRentalsRepository(DbConnectionFactory db) => _db = db;

    public async Task<List<object>> GetForCustomerAsync(int customerId)
    {
        const string sql = @"
            SELECT r.rental_id, v.reg_no, v.make, v.model, r.start_date, r.end_date,
                   r.status, r.rent_amount, r.discount, r.deposit_amount
            FROM rentals r
            JOIN vehicles v ON v.vehicle_id = r.vehicle_id
            WHERE r.customer_id = @id
            ORDER BY r.rental_id DESC";

        var list = new List<object>();
        using var conn = _db.Create();
        await conn.OpenAsync();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", customerId);
        using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
        {
            list.Add(new
            {
                rentalId = r.GetInt32(0),
                regNo = r.GetString(1),
                make = r.GetString(2),
                model = r.GetString(3),
                startDate = r.GetDateTime(4).ToString("yyyy-MM-dd"),
                endDate = r.GetDateTime(5).ToString("yyyy-MM-dd"),
                status = r.GetString(6),
                rentAmount = r.GetDecimal(7),
                discount = r.GetDecimal(8),
                amountDue = r.GetDecimal(7) - r.GetDecimal(8),
                depositAmount = r.GetDecimal(9)
            });
        }
        return list;
    }

    // All rentals for the staff desk. status is optional: booked, active, returned or cancelled.
    public async Task<List<object>> GetAllAsync(string? status)
    {
        const string sql = @"
            SELECT r.rental_id, c.name, v.reg_no, v.make, v.model, r.start_date, r.end_date,
                   r.status, r.rent_amount, r.discount, r.deposit_amount
            FROM rentals r
            JOIN customers c ON c.customer_id = r.customer_id
            JOIN vehicles v ON v.vehicle_id = r.vehicle_id
            WHERE (@status IS NULL OR r.status = @status)
            ORDER BY r.rental_id DESC";

        var list = new List<object>();
        using var conn = _db.Create();
        await conn.OpenAsync();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@status", (object?)status ?? DBNull.Value);
        using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
        {
            list.Add(new
            {
                rentalId = r.GetInt32(0),
                customer = r.GetString(1),
                regNo = r.GetString(2),
                make = r.GetString(3),
                model = r.GetString(4),
                startDate = r.GetDateTime(5).ToString("yyyy-MM-dd"),
                endDate = r.GetDateTime(6).ToString("yyyy-MM-dd"),
                status = r.GetString(7),
                rentAmount = r.GetDecimal(8),
                discount = r.GetDecimal(9),
                amountDue = r.GetDecimal(8) - r.GetDecimal(9),
                depositAmount = r.GetDecimal(10)
            });
        }
        return list;
    }
}
