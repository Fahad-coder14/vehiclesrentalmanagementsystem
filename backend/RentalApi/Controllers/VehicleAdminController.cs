using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using RentalApi.Models;
using RentalApi.Repositories;

namespace RentalApi.Controllers;

[Authorize(Roles = "admin")]
[ApiController]
[Route("api/vehicles")]
public class VehicleAdminController : ControllerBase
{
    private readonly VehicleAdminRepository _repo;

    public VehicleAdminController(VehicleAdminRepository repo)
    {
        _repo = repo;
    }

    [HttpPost]
    public async Task<IActionResult> Add(CreateVehicleRequest r)
    {
        r.VehicleType = r.VehicleType.Trim().ToLower();

        if (r.VehicleType is not ("car" or "bike" or "van"))
            return BadRequest(new { error = "VehicleType must be car, bike or van." });
        if (string.IsNullOrWhiteSpace(r.RegNo) || string.IsNullOrWhiteSpace(r.Make) || string.IsNullOrWhiteSpace(r.Model))
            return BadRequest(new { error = "RegNo, Make and Model are required." });
        if (r.DailyRate <= 0)
            return BadRequest(new { error = "DailyRate must be greater than 0." });

        try
        {
            int id = await _repo.AddVehicleAsync(r);
            return Created($"/api/vehicles/{id}", new { vehicleId = id });
        }
        catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
        {
            return Conflict(new { error = "A vehicle with this RegNo already exists." });
        }
    }

    [HttpPut("{id}/rate")]
    public async Task<IActionResult> UpdateRate(int id, [FromQuery] decimal dailyRate)
    {
        if (dailyRate <= 0)
            return BadRequest(new { error = "dailyRate must be greater than 0." });

        return await _repo.UpdateRateAsync(id, dailyRate)
            ? Ok(new { message = "Daily rate updated." })
            : NotFound(new { error = "Vehicle not found." });
    }

    [HttpPost("{id}/deactivate")]
    public async Task<IActionResult> Deactivate(int id)
    {
        if (await _repo.HasOpenRentalsAsync(id))
            return Conflict(new { error = "Vehicle has booked or active rentals." });

        return await _repo.SetActiveAsync(id, false)
            ? Ok(new { message = "Vehicle deactivated." })
            : NotFound(new { error = "Vehicle not found." });
    }

    [HttpPost("{id}/activate")]
    public async Task<IActionResult> Activate(int id)
    {
        return await _repo.SetActiveAsync(id, true)
            ? Ok(new { message = "Vehicle activated." })
            : NotFound(new { error = "Vehicle not found." });
    }

    [HttpPost("{id}/maintenance")]
    public async Task<IActionResult> AddMaintenance(int id, CreateMaintenanceRequest r)
    {
        if (r.EndDate < r.StartDate)
            return BadRequest(new { error = "EndDate must not be before StartDate." });
        if (r.Cost < 0)
            return BadRequest(new { error = "Cost must not be negative." });
        if (!await _repo.VehicleExistsAsync(id))
            return NotFound(new { error = "Vehicle not found." });

        try
        {
            int mid = await _repo.AddMaintenanceAsync(id, r);
            return Created("", new { maintenanceId = mid });
        }
        catch (SqlException ex) when (ex.Number is 50001 or 50002 or 50003)
        {
            return Conflict(new { error = "The vehicle is already booked or in maintenance on those dates." });
        }
    }
}
