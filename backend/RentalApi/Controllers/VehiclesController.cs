using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentalApi.Models;
using RentalApi.Repositories;

namespace RentalApi.Controllers;

[Authorize]
[ApiController]
[Route("api/vehicles")]
public class VehiclesController : ControllerBase
{
    private readonly VehicleRepository _vehicles;

    public VehiclesController(VehicleRepository vehicles) => _vehicles = vehicles;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var list = await _vehicles.GetAllAsync();
        return Ok(list.Select(ToDto));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var vehicle = await _vehicles.GetByIdAsync(id);
        return vehicle is null
            ? NotFound(new { message = $"Vehicle {id} not found." })
            : Ok(ToDto(vehicle));
    }

    // Shows the OOP in action: each type calculates its own rent and deposit
    private static object ToDto(Vehicle v) => new
    {
        v.VehicleId,
        v.RegNo,
        v.Make,
        v.Model,
        v.VehicleType,
        v.DailyRate,
        v.IsActive,
        Deposit = v.CalculateDeposit(),
        RentFor3Days = v.CalculateRent(3)
    };
}
