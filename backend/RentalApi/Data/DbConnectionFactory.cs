using Microsoft.Data.SqlClient;

namespace RentalApi.Data;

public class DbConnectionFactory
{
    private readonly string _connectionString;

    public DbConnectionFactory(IConfiguration config)
    {
        _connectionString = config.GetConnectionString("RentalDb")
            ?? throw new InvalidOperationException("Missing connection string 'RentalDb'.");
    }

    public SqlConnection Create() => new SqlConnection(_connectionString);
}