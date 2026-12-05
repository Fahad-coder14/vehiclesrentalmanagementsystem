using Microsoft.Data.SqlClient;
using RentalApi.Data;
using RentalApi.Models;

namespace RentalApi.Repositories;

public class VehicleRepository
{
    private readonly DbConnectionFactory _db;

    public VehicleRepository(DbConnectionFactory db) => _db = db;

    private const string SelectSql = @"
        SELECT v.vehicle_id, v.reg_no, v.make, v.model, v.vehicle_type, v.daily_rate, v.is_active,
               c.seats AS car_seats, c.transmission,
               b.engine_cc, b.helmet_included,
               vn.load_capacity_kg, vn.seats AS van_seats
        FROM vehicles v
        LEFT JOIN cars  c  ON c.vehicle_id  = v.vehicle_id
        LEFT JOIN bikes b  ON b.vehicle_id  = v.vehicle_id
        LEFT JOIN vans  vn ON vn.vehicle_id = v.vehicle_id";

    public async Task<List<Vehicle>> GetAllAsync()
    {
        var list = new List<Vehicle>();
        using var conn = _db.Create();
        await conn.OpenAsync();
        using var cmd = new SqlCommand(SelectSql + " ORDER BY v.vehicle_id", conn);
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            list.Add(Map(reader));
        return list;
    }

    public async Task<Vehicle?> GetByIdAsync(int id)
    {
        using var conn = _db.Create();
        await conn.OpenAsync();
        using var cmd = new SqlCommand(SelectSql + " WHERE v.vehicle_id = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);   // parameterised query (NFR-03)
        using var reader = await cmd.ExecuteReaderAsync();
        return await reader.ReadAsync() ? Map(reader) : null;
    }

    
        // Vehicles that are active and free (no rental, no maintenance) for the whole date range
    public async Task<List<Vehicle>> GetAvailableAsync(DateTime start, DateTime end)
    {
        const string filterSql = @"
            WHERE v.is_active = 1
              AND NOT EXISTS (SELECT 1 FROM rentals r
                              WHERE r.vehicle_id = v.vehicle_id
                                AND r.status IN ('booked','active')
                                AND r.start_date <= @end AND r.end_date >= @start)
              AND NOT EXISTS (SELECT 1 FROM maintenance m
                              WHERE m.vehicle_id = v.vehicle_id
                                AND m.start_date <= @end AND m.end_date >= @start)
            ORDER BY v.vehicle_id";

        var list = new List<Vehicle>();
        using var conn = _db.Create();
        await conn.OpenAsync();
        using var cmd = new SqlCommand(SelectSql + filterSql, conn);
        cmd.Parameters.AddWithValue("@start", start.Date);
        cmd.Parameters.AddWithValue("@end", end.Date);
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            list.Add(Map(reader));
        return list;
    }
    // Builds a Car, Bike or Van depending on the vehicle_type column
    private static Vehicle Map(SqlDataReader r)
    {
        var type = GetString(r, "vehicle_type");

        Vehicle vehicle = type switch
        {
            "car"  => new Car  { Seats = GetInt(r, "car_seats"), Transmission = GetString(r, "transmission") },
            "bike" => new Bike { EngineCc = GetInt(r, "engine_cc"), HelmetIncluded = GetBool(r, "helmet_included") },
            "van"  => new Van  { LoadCapacityKg = GetInt(r, "load_capacity_kg"), Seats = GetInt(r, "van_seats") },
            _ => throw new InvalidOperationException($"Unknown vehicle type '{type}'.")
        };

        vehicle.VehicleId = GetInt(r, "vehicle_id");
        vehicle.RegNo = GetString(r, "reg_no");
        vehicle.Make = GetString(r, "make");
        vehicle.Model = GetString(r, "model");
        vehicle.DailyRate = r.GetDecimal(r.GetOrdinal("daily_rate"));
        vehicle.IsActive = GetBool(r, "is_active");
        return vehicle;
    }

    private static int GetInt(SqlDataReader r, string col)
    {
        var i = r.GetOrdinal(col);
        return r.IsDBNull(i) ? 0 : r.GetInt32(i);
    }

    private static string GetString(SqlDataReader r, string col)
    {
        var i = r.GetOrdinal(col);
        return r.IsDBNull(i) ? "" : r.GetString(i);
    }

    private static bool GetBool(SqlDataReader r, string col)
    {
        var i = r.GetOrdinal(col);
        return !r.IsDBNull(i) && r.GetBoolean(i);
    }
}