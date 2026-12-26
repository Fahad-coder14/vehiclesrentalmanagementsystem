using Microsoft.Data.SqlClient;
using RentalApi.Data;
using RentalApi.Models;

namespace RentalApi.Repositories;

public class CustomerRepository
{
    private readonly DbConnectionFactory _db;

    public CustomerRepository(DbConnectionFactory db) => _db = db;

    private const string SelectSql =
        "SELECT customer_id, name, cnic, phone, email, licence_no, licence_expiry, is_blacklisted FROM customers";

    public async Task<List<Customer>> GetAllAsync()
    {
        var list = new List<Customer>();
        using var conn = _db.Create();
        await conn.OpenAsync();
        using var cmd = new SqlCommand(SelectSql + " ORDER BY customer_id", conn);
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            list.Add(Map(reader));
        return list;
    }

    public async Task<Customer?> GetByIdAsync(int id)
    {
        using var conn = _db.Create();
        await conn.OpenAsync();
        using var cmd = new SqlCommand(SelectSql + " WHERE customer_id = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        using var reader = await cmd.ExecuteReaderAsync();
        return await reader.ReadAsync() ? Map(reader) : null;
    }

    // The customer profile that belongs to a logged-in customer account (null if none yet).
    public async Task<Customer?> GetByUserIdAsync(int userId)
    {
        using var conn = _db.Create();
        await conn.OpenAsync();
        using var cmd = new SqlCommand(SelectSql + " WHERE user_id = @uid", conn);
        cmd.Parameters.AddWithValue("@uid", userId);
        using var reader = await cmd.ExecuteReaderAsync();
        return await reader.ReadAsync() ? Map(reader) : null;
    }

    // userId is only given when a customer creates their own profile.
    public async Task<int> AddAsync(Customer c, int? userId = null)
    {
        const string sql = @"
            INSERT INTO customers (name, cnic, phone, email, licence_no, licence_expiry, is_blacklisted, user_id)
            OUTPUT INSERTED.customer_id
            VALUES (@name, @cnic, @phone, @email, @licenceNo, @licenceExpiry, @blacklisted, @userId)";

        using var conn = _db.Create();
        await conn.OpenAsync();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@name", c.Name);
        cmd.Parameters.AddWithValue("@cnic", c.Cnic);
        cmd.Parameters.AddWithValue("@phone", c.Phone);
        cmd.Parameters.AddWithValue("@email", (object?)c.Email ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@licenceNo", c.LicenceNo);
        cmd.Parameters.AddWithValue("@licenceExpiry", c.LicenceExpiry.Date);
        cmd.Parameters.AddWithValue("@blacklisted", c.IsBlacklisted);
        cmd.Parameters.AddWithValue("@userId", (object?)userId ?? DBNull.Value);
        return (int)(await cmd.ExecuteScalarAsync())!;
    }

    private static Customer Map(SqlDataReader r) => new()
    {
        CustomerId = r.GetInt32(r.GetOrdinal("customer_id")),
        Name = r.GetString(r.GetOrdinal("name")),
        Cnic = r.GetString(r.GetOrdinal("cnic")),
        Phone = r.GetString(r.GetOrdinal("phone")),
        Email = r.IsDBNull(r.GetOrdinal("email")) ? null : r.GetString(r.GetOrdinal("email")),
        LicenceNo = r.GetString(r.GetOrdinal("licence_no")),
        LicenceExpiry = r.GetDateTime(r.GetOrdinal("licence_expiry")),
        IsBlacklisted = r.GetBoolean(r.GetOrdinal("is_blacklisted"))
    };
}
