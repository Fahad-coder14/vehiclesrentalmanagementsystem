using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentalApi.Services;

namespace RentalApi.Controllers;

[Authorize(Roles = "staff,admin")]
[ApiController]
[Route("api/rentals")]
public class CancellationController : ControllerBase
{
    private readonly CancellationService _service;

    public CancellationController(CancellationService service)
    {
        _service = service;
    }

    [HttpPost("{id}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        try
        {
            return Ok(await _service.CancelAsync(id));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }
}
