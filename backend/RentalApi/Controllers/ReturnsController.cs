using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentalApi.Models;
using RentalApi.Services;

namespace RentalApi.Controllers;

[Authorize(Roles = "staff,admin")]
[ApiController]
[Route("api/rentals")]
public class ReturnsController : ControllerBase
{
    private readonly ReturnService _returns;

    public ReturnsController(ReturnService returns) => _returns = returns;

    // The customer collects the vehicle: booked -> active
    [HttpPost("{id:int}/pickup")]
    public async Task<IActionResult> PickUp(int id)
    {
        try
        {
            await _returns.PickUpAsync(id);
            return Ok(new { message = $"Rental {id} is now active." });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // The customer returns the vehicle: fines, deposit refund and commission
    [HttpPost("{id:int}/return")]
    public async Task<IActionResult> Return(int id, ReturnRequest request)
    {
        try
        {
            var summary = await _returns.ReturnAsync(id, request, int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!));
            return Ok(summary);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}

