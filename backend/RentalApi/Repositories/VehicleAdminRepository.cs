using Microsoft.Data.SqlClient;
using RentalApi.Models;

namespace RentalApi.Repositories;

public class VehicleAdminRepository
{
    private readonly string _cs;

    public VehicleAdminRepository(IConfiguration config)
    {
        _cs = config.GetConnectionString("RentalDb")
            ?? throw new InvalidOperationException("Missing connection string RentalDb");
    }

    // Saves the vehicle and its car/bike/van row together (one transaction).
    public async Task<int> AddVehicleAsync(CreateVehicleRequest r)
    {
        await using var conn = new SqlConnection(_cs);
        await conn.OpenAsync();
        await using var tx = (SqlTransaction)await conn.BeginTransactionAsync();

        try
        {
            const string sql = @"
                INSERT INTO vehicles (reg_no, make, model, vehicle_type, daily_rate)
                VALUES (@reg, @make, @model, @type, @rate);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            int id;
            await using (var cmd = new SqlCommand(sql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@reg", r.RegNo);
                cmd.Parameters.AddWithValue("@make", r.Make);
                cmd.Parameters.AddWithValue("@model", r.Model);
                cmd.Parameters.AddWithValue("@type", r.VehicleType);
                cmd.Parameters.AddWithValue("@rate", r.DailyRate);
                id = (int)(await cmd.ExecuteScalarAsync())!;
            }

            string subSql = r.VehicleType switch
            {
                "car"  => "INSERT INTO cars (vehicle_id, seats, transmission) VALUES (@id, @seats, @trans)",
                "bike" => "INSERT INTO bikes (vehicle_id, engine_cc, helmet_included) VALUES (@id, @cc, @helmet)",
                _      => "INSERT INTO vans (vehicle_id, load_capacity_kg, seats) VALUES (@id, @load, @seats)"
            };

            await using (var cmd = new SqlCommand(subSql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@id", id);
                if (r.VehicleType == "car")
                {
                    cmd.Parameters.AddWithValue("@seats", r.Seats);
                    cmd.Parameters.AddWithValue("@trans", r.Transmission);
                }
                else if (r.VehicleType == "bike")
                {
                    cmd.Parameters.AddWithValue("@cc", r.EngineCc);
                    cmd.Parameters.AddWithValue("@helmet", r.HelmetIncluded);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@load", r.LoadCapacityKg);
                    cmd.Parameters.AddWithValue("@seats", r.Seats);
                }
                await cmd.ExecuteNonQueryAsync();
            }

            await tx.CommitAsync();
            return id;
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    // Returns false if the vehicle does not exist.
    public async Task<bool> UpdateRateAsync(int vehicleId, decimal newRate)
    {
        return await ExecAsync(
            "UPDATE vehicles SET daily_rate = @v WHERE vehicle_id = @id", vehicleId, newRate) > 0;
    }

    public async Task<bool> SetActiveAsync(int vehicleId, bool isActive)
    {
        return await ExecAsync(
            "UPDATE vehicles SET is_active = @v WHERE vehicle_id = @id", vehicleId, isActive) > 0;
    }

    // True if the vehicle has a booked or active rental that has not ended yet.
    public async Task<bool> HasOpenRentalsAsync(int vehicleId)
    {
        const string sql = @"
            SELECT COUNT(*) FROM rentals
            WHERE vehicle_id = @id AND status IN ('booked','active')";

        await using var conn = new SqlConnection(_cs);
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", vehicleId);
        return (int)(await cmd.ExecuteScalarAsync())! > 0;
    }

    public async Task<bool> VehicleExistsAsync(int vehicleId)
    {
        await using var conn = new SqlConnection(_cs);
        await conn.OpenAsync();
        await using var cmd = new SqlCommand("SELECT COUNT(*) FROM vehicles WHERE vehicle_id = @id", conn);
        cmd.Parameters.AddWithValue("@id", vehicleId);
        return (int)(await cmd.ExecuteScalarAsync())! > 0;
    }

    // The database trigger rejects overlaps with rentals (error 50002).
    public async Task<int> AddMaintenanceAsync(int vehicleId, CreateMaintenanceRequest r)
    {
        const string sql = @"
            INSERT INTO maintenance (vehicle_id, start_date, end_date, description, cost)
            VALUES (@vid, @start, @end, @desc, @cost);
            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        await using var conn = new SqlConnection(_cs);
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@vid", vehicleId);
        cmd.Parameters.AddWithValue("@start", r.StartDate.Date);
        cmd.Parameters.AddWithValue("@end", r.EndDate.Date);
        cmd.Parameters.AddWithValue("@desc", (object?)r.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@cost", r.Cost);
        return (int)(await cmd.ExecuteScalarAsync())!;
    }

    private async Task<int> ExecAsync(string sql, int id, object value)
    {
        await using var conn = new SqlConnection(_cs);
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@v", value);
        return await cmd.ExecuteNonQueryAsync();
    }
}