using Microsoft.AspNetCore.Mvc;
using RentalApi.Exceptions;
using RentalApi.Models;
using RentalApi.Services;

namespace RentalApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _auth;

    public AuthController(AuthService auth)
    {
        _auth = auth;
    }

    [HttpPost("signup")]
    public async Task<IActionResult> Signup(SignupRequest req)
    {
        try
        {
            return Ok(new { message = await _auth.SignupAsync(req) });
        }
        catch (AuthException ex)
        {
            return StatusCode(ex.StatusCode, new { error = ex.Message });
        }
    }

    [HttpPost("verify-otp")]
    public async Task<IActionResult> VerifyOtp(VerifyOtpRequest req)
    {
        try
        {
            await _auth.VerifyOtpAsync(req);
            return Ok(new { message = "Account verified. You can log in now." });
        }
        catch (AuthException ex)
        {
            return StatusCode(ex.StatusCode, new { error = ex.Message });
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest req)
    {
        try
        {
            var user = await _auth.LoginAsync(req);
            return Ok(new { user.UserId, user.FullName, user.Role });
        }
        catch (AuthException ex)
        {
            return StatusCode(ex.StatusCode, new { error = ex.Message });
        }
    }
}