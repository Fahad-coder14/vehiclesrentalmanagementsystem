using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using RentalApi.Exceptions;
using RentalApi.Models;
using RentalApi.Repositories;
using RentalApi.Services;

namespace RentalApi.Controllers;

public class MyBookingRequest
{
    [Range(1, int.MaxValue)] public int VehicleId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}

// Everything a logged-in customer can do for themselves.
[Authorize(Roles = "customer")]
[ApiController]
[Route("api/me")]
public class MeController : ControllerBase
{
    private readonly CustomerRepository _customers;
    private readonly MyRentalsRepository _myRentals;
    private readonly RentalRepository _rentals;
    private readonly BookingService _booking;
    private readonly CancellationService _cancellation;

    public MeController(
        CustomerRepository customers,
        MyRentalsRepository myRentals,
        RentalRepository rentals,
        BookingService booking,
        CancellationService cancellation)
    {
        _customers = customers;
        _myRentals = myRentals;
        _rentals = rentals;
        _booking = booking;
        _cancellation = cancellation;
    }

    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile()
    {
        var c = await _customers.GetByUserIdAsync(UserId);
        if (c == null)
            return NotFound(new { message = "You have no customer profile yet. Create one first." });
        return Ok(ToDto(c));
    }

    [HttpPost("profile")]
    public async Task<IActionResult> CreateProfile(CreateCustomerRequest request)
    {
        if (await _customers.GetByUserIdAsync(UserId) != null)
            return Conflict(new { message = "You already have a customer profile." });

        var c = new Customer
        {
            Name = request.Name.Trim(),
            Cnic = request.Cnic,
            Phone = request.Phone.Trim(),
            Email = request.Email,
            LicenceNo = request.LicenceNo.Trim(),
            LicenceExpiry = request.LicenceExpiry
        };

        try
        {
            c.CustomerId = await _customers.AddAsync(c, UserId);
        }
        catch (SqlException ex) when (ex.Number is 2627 or 2601)
        {
            return Conflict(new { message = "A customer with this CNIC already exists. Please ask the staff for help." });
        }

        return StatusCode(StatusCodes.Status201Created, ToDto(c));
    }

    [HttpGet("rentals")]
    public async Task<IActionResult> MyRentals()
    {
        var c = await _customers.GetByUserIdAsync(UserId);
        if (c == null) return Ok(new List<object>());
        return Ok(await _myRentals.GetForCustomerAsync(c.CustomerId));
    }

    [HttpPost("rentals")]
    public async Task<IActionResult> Book(MyBookingRequest request)
    {
        var c = await _customers.GetByUserIdAsync(UserId);
        if (c == null)
            return Conflict(new { message = "Create your customer profile first." });

        try
        {
            var rental = await _booking.BookAsync(new CreateBookingRequest
            {
                CustomerId = c.CustomerId,
                VehicleId = request.VehicleId,
                UserId = UserId,
                StartDate = request.StartDate,
                EndDate = request.EndDate
            });

            return StatusCode(StatusCodes.Status201Created, new
            {
                rental.RentalId,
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

    [HttpPost("rentals/{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        var c = await _customers.GetByUserIdAsync(UserId);
        var rental = await _rentals.GetByIdAsync(id);

        // A customer can only cancel their own rental.
        if (c == null || rental == null || rental.CustomerId != c.CustomerId)
            return NotFound(new { message = "Rental not found." });

        try
        {
            return Ok(await _cancellation.CancelAsync(id));
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    private static object ToDto(Customer c) => new
    {
        c.CustomerId,
        c.Name,
        c.Cnic,
        c.Phone,
        c.Email,
        c.LicenceNo,
        c.LicenceExpiry,
        c.IsBlacklisted,
        CanRent = c.CanRent(DateTime.Today)
    };
}
