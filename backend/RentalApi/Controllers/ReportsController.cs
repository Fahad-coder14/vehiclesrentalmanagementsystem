using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentalApi.Repositories;

namespace RentalApi.Controllers;

[Authorize(Roles = "admin")]
[ApiController]
[Route("api/reports")]
public class ReportsController : ControllerBase
{
    private readonly ReportRepository _reports;

    public ReportsController(ReportRepository reports)
    {
        _reports = reports;
    }

    [HttpGet("monthly-income")]
    public async Task<IActionResult> MonthlyIncome() =>
        Ok(await _reports.MonthlyIncomeAsync());

    [HttpGet("most-rented")]
    public async Task<IActionResult> MostRented() =>
        Ok(await _reports.MostRentedAsync());

    [HttpGet("overdue")]
    public async Task<IActionResult> Overdue() =>
        Ok(await _reports.OverdueAsync());

    [HttpGet("kpis")]
    public async Task<IActionResult> Kpis() =>
        Ok((await _reports.KpisAsync()).FirstOrDefault());

    [HttpGet("utilisation")]
    public async Task<IActionResult> Utilisation([FromQuery] DateTime start, [FromQuery] DateTime end)
    {
        if (end < start)
            return BadRequest("end must not be before start.");
        return Ok(await _reports.UtilisationAsync(start, end));
    }
}
