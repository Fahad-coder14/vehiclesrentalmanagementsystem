using Microsoft.Data.SqlClient;
using RentalApi.Models;

namespace RentalApi.Repositories;

public class AuthRepository
{
    private readonly string _cs;

    public AuthRepository(IConfiguration config)
    {
        _cs = config.GetConnectionString("RentalDb")
            ?? throw new InvalidOperationException("Missing connection string RentalDb");
    }

    // Returns the new user id. Throws SqlException 2601/2627 if email/phone already exists.
    public async Task<int> CreateUserAsync(string fullName, string? email, string? phone, string passwordHash,
        string role = "staff", bool isApproved = true)
    {
        const string sql = @"
            INSERT INTO users (full_name, email, phone, password_hash, role, is_verified, is_approved)
            VALUES (@name, @email, @phone, @hash, @role, 0, @approved);
            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        await using var conn = new SqlConnection(_cs);
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@name", fullName);
        cmd.Parameters.AddWithValue("@email", (object?)email ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@phone", (object?)phone ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@hash", passwordHash);
        cmd.Parameters.AddWithValue("@role", role);
        cmd.Parameters.AddWithValue("@approved", isApproved);
        return (int)(await cmd.ExecuteScalarAsync())!;
    }

    // Finds a user by email OR phone.
    public async Task<AuthUser?> FindByLoginAsync(string login)
    {
        const string sql = @"
            SELECT user_id, full_name, email, phone, password_hash, role, is_verified, is_approved
            FROM users WHERE email = @login OR phone = @login";

        await using var conn = new SqlConnection(_cs);
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@login", login);
        await using var r = await cmd.ExecuteReaderAsync();
        if (!await r.ReadAsync()) return null;

        return new AuthUser
        {
            UserId = r.GetInt32(0),
            FullName = r.GetString(1),
            Email = r.IsDBNull(2) ? null : r.GetString(2),
            Phone = r.IsDBNull(3) ? null : r.GetString(3),
            PasswordHash = r.GetString(4),
            Role = r.GetString(5),
            IsVerified = r.GetBoolean(6),
            IsApproved = r.GetBoolean(7)
        };
    }

    // Staff who verified their OTP but are still waiting for the admin.
    public async Task<List<AuthUser>> ListPendingStaffAsync()
    {
        const string sql = @"
            SELECT user_id, full_name, email, phone
            FROM users
            WHERE role = 'staff' AND is_approved = 0 AND is_verified = 1
            ORDER BY user_id";

        var list = new List<AuthUser>();
        await using var conn = new SqlConnection(_cs);
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
        {
            list.Add(new AuthUser
            {
                UserId = r.GetInt32(0),
                FullName = r.GetString(1),
                Email = r.IsDBNull(2) ? null : r.GetString(2),
                Phone = r.IsDBNull(3) ? null : r.GetString(3),
                Role = "staff",
                IsVerified = true,
                IsApproved = false
            });
        }
        return list;
    }

    // True if a waiting staff account was approved.
    public async Task<bool> ApproveStaffAsync(int userId)
    {
        const string sql = @"
            UPDATE users SET is_approved = 1
            WHERE user_id = @id AND role = 'staff' AND is_approved = 0";

        await using var conn = new SqlConnection(_cs);
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", userId);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    // True if a waiting staff account was rejected (deleted).
    public async Task<bool> RejectStaffAsync(int userId)
    {
        const string sql = @"
            SET NOCOUNT ON;
            DELETE o FROM otp_codes o
              JOIN users u ON u.user_id = o.user_id
              WHERE u.user_id = @id AND u.role = 'staff' AND u.is_approved = 0;
            DELETE FROM users WHERE user_id = @id AND role = 'staff' AND is_approved = 0;
            SELECT @@ROWCOUNT;";

        await using var conn = new SqlConnection(_cs);
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", userId);
        return (int)(await cmd.ExecuteScalarAsync())! > 0;
    }

    // Removes unused old codes, then saves the new one.
    public async Task SaveOtpAsync(int userId, string codeHash, string channel, DateTime expiresAt)
    {
        const string sql = @"
            DELETE FROM otp_codes WHERE user_id = @uid AND is_used = 0;
            INSERT INTO otp_codes (user_id, code_hash, channel, expires_at)
            VALUES (@uid, @hash, @channel, @exp);";

        await using var conn = new SqlConnection(_cs);
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@uid", userId);
        cmd.Parameters.AddWithValue("@hash", codeHash);
        cmd.Parameters.AddWithValue("@channel", channel);
        cmd.Parameters.AddWithValue("@exp", expiresAt);
        await cmd.ExecuteNonQueryAsync();
    }

    // The newest unused code for this user (null if none).
    public async Task<(int OtpId, string CodeHash, DateTime ExpiresAt, int Attempts)?> GetActiveOtpAsync(int userId)
    {
        const string sql = @"
            SELECT TOP 1 otp_id, code_hash, expires_at, attempts
            FROM otp_codes WHERE user_id = @uid AND is_used = 0
            ORDER BY otp_id DESC";

        await using var conn = new SqlConnection(_cs);
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@uid", userId);
        await using var r = await cmd.ExecuteReaderAsync();
        if (!await r.ReadAsync()) return null;
        return (r.GetInt32(0), r.GetString(1), r.GetDateTime(2), r.GetInt32(3));
    }

    public async Task AddAttemptAsync(int otpId)
    {
        await ExecAsync("UPDATE otp_codes SET attempts = attempts + 1 WHERE otp_id = @id", otpId);
    }

    // Marks the code used and the user verified, together.
    public async Task CompleteVerificationAsync(int otpId, int userId)
    {
        const string sql = @"
            UPDATE otp_codes SET is_used = 1 WHERE otp_id = @otp;
            UPDATE users SET is_verified = 1 WHERE user_id = @uid;";

        await using var conn = new SqlConnection(_cs);
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@otp", otpId);
        cmd.Parameters.AddWithValue("@uid", userId);
        await cmd.ExecuteNonQueryAsync();
    }

    private async Task ExecAsync(string sql, int id)
    {
        await using var conn = new SqlConnection(_cs);
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);
        await cmd.ExecuteNonQueryAsync();
    }
}
