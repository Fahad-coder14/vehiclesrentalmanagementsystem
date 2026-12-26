using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentalApi.Repositories;

namespace RentalApi.Controllers;

// The staff desk list of rentals.
[Authorize(Roles = "staff,admin")]
[ApiController]
[Route("api/rentals")]
public class RentalListController : ControllerBase
{
    private static readonly string[] Statuses = { "booked", "active", "returned", "cancelled" };

    private readonly MyRentalsRepository _repo;

    public RentalListController(MyRentalsRepository repo) => _repo = repo;

    // GET /api/rentals or GET /api/rentals?status=booked
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? status)
    {
        if (!string.IsNullOrWhiteSpace(status) && !Statuses.Contains(status.Trim().ToLower()))
            return BadRequest(new { message = "Status must be booked, active, returned or cancelled." });

        string? filter = string.IsNullOrWhiteSpace(status) ? null : status.Trim().ToLower();
        return Ok(await _repo.GetAllAsync(filter));
    }
}
