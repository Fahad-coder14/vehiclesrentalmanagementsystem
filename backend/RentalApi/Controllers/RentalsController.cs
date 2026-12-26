using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentalApi.Exceptions;
using RentalApi.Models;
using RentalApi.Repositories;
using RentalApi.Services;

namespace RentalApi.Controllers;

[Authorize]
[ApiController]
[Route("api/rentals")]
public class RentalsController : ControllerBase
{
    private readonly BookingService _booking;
    private readonly VehicleRepository _vehicles;

    public RentalsController(BookingService booking, VehicleRepository vehicles)
    {
        _booking = booking;
        _vehicles = vehicles;
    }

    // FR-04: list the vehicles available between two dates
    [HttpGet("available")]
    public async Task<IActionResult> GetAvailable([FromQuery] DateTime start, [FromQuery] DateTime end)
    {
        if (end.Date < start.Date)
            return BadRequest(new { message = "End date cannot be before the start date." });

        var days = (end.Date - start.Date).Days + 1;
        var list = await _vehicles.GetAvailableAsync(start, end);

        return Ok(list.Select(v => new
        {
            v.VehicleId,
            v.RegNo,
            v.Make,
            v.Model,
            v.VehicleType,
            v.DailyRate,
            Days = days,
            Rent = v.CalculateRent(days),
            Deposit = v.CalculateDeposit()
        }));
    }

    // FR-05 / FR-06: book a vehicle
    [Authorize(Roles = "staff,admin")]
    [HttpPost]
    public async Task<IActionResult> Book(CreateBookingRequest request)
    {
        try
        {
            request.UserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var rental = await _booking.BookAsync(request);

            return StatusCode(StatusCodes.Status201Created, new
            {
                rental.RentalId,
                rental.CustomerId,
                rental.VehicleId,
                rental.StartDate,
                rental.EndDate,
                rental.Days,
                rental.RentAmount,
                rental.Discount,
                AmountDue = rental.RentAmount - rental.Discount,
                rental.DepositAmount,
                rental.Status
            });
        }
        catch (VehicleNotAvailableException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (CustomerNotAllowedException ex)
        {
            return UnprocessableEntity(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}


