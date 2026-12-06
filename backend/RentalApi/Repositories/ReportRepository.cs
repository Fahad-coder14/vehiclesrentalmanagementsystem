using Microsoft.Data.SqlClient;

namespace RentalApi.Repositories;

public class ReportRepository
{
    private readonly string _connectionString;

    public ReportRepository(IConfiguration config)
    {
        _connectionString = config.GetConnectionString("RentalDb")
            ?? throw new InvalidOperationException("Missing connection string RentalDb");
    }

    public Task<List<Dictionary<string, object?>>> MonthlyIncomeAsync() =>
        QueryAsync("SELECT [month], income FROM vw_monthly_income ORDER BY [month]");

    public Task<List<Dictionary<string, object?>>> MostRentedAsync() =>
        QueryAsync("SELECT * FROM vw_most_rented ORDER BY times_rented DESC");

    public Task<List<Dictionary<string, object?>>> OverdueAsync() =>
        QueryAsync("SELECT * FROM vw_overdue_rentals");

    public Task<List<Dictionary<string, object?>>> KpisAsync() =>
        QueryAsync("SELECT * FROM vw_kpis");

    public Task<List<Dictionary<string, object?>>> UtilisationAsync(DateTime start, DateTime end) =>
        QueryAsync("EXEC sp_VehicleUtilisation @start, @end",
            new SqlParameter("@start", start.Date),
            new SqlParameter("@end", end.Date));

    private async Task<List<Dictionary<string, object?>>> QueryAsync(
        string sql, params SqlParameter[] parameters)
    {
        var rows = new List<Dictionary<string, object?>>();

        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddRange(parameters);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            var row = new Dictionary<string, object?>();
            for (int i = 0; i < reader.FieldCount; i++)
                row[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
            rows.Add(row);
        }
        return rows;
    }
}