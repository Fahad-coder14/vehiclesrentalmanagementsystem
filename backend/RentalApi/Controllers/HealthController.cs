using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using RentalApi.Data;

namespace RentalApi.Controllers;

[ApiController]
[Route("api/health")]
public class HealthController : ControllerBase
{
    private readonly DbConnectionFactory _db;

    public HealthController(DbConnectionFactory db) => _db = db;

    [HttpGet("db")]
    public async Task<IActionResult> CheckDb()
    {
        using var conn = _db.Create();
        await conn.OpenAsync();
        using var cmd = new SqlCommand("SELECT COUNT(*) FROM vehicles", conn);
        var count = (int)(await cmd.ExecuteScalarAsync())!;
        return Ok(new { status = "connected", vehicles = count });
    }
}