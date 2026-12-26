using Microsoft.AspNetCore.Authorization;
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
    private readonly JwtService _jwt;

    public AuthController(AuthService auth, JwtService jwt)
    {
        _auth = auth;
        _jwt = jwt;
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
            return Ok(new { message = "Account verified. Staff accounts now wait for admin approval. Customers can log in." });
        }
        catch (AuthException ex)
        {
            return StatusCode(ex.StatusCode, new { error = ex.Message });
        }
    }

    [HttpPost("resend-otp")]
    public async Task<IActionResult> ResendOtp(ResendOtpRequest req)
    {
        try
        {
            return Ok(new { message = await _auth.ResendOtpAsync(req) });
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
            string token = _jwt.CreateToken(user.UserId, user.FullName, user.Role);
            return Ok(new { token, user.UserId, user.FullName, user.Role });
        }
        catch (AuthException ex)
        {
            return StatusCode(ex.StatusCode, new { error = ex.Message });
        }
    }

    // ---- Admin only: approve or reject new staff ----

    [Authorize(Roles = "admin")]
    [HttpGet("pending-staff")]
    public async Task<IActionResult> PendingStaff()
    {
        var list = await _auth.PendingStaffAsync();
        return Ok(list.Select(u => new { u.UserId, u.FullName, u.Email, u.Phone }));
    }

    [Authorize(Roles = "admin")]
    [HttpPost("approve-staff/{userId:int}")]
    public async Task<IActionResult> Approve(int userId)
    {
        try
        {
            await _auth.ApproveStaffAsync(userId);
            return Ok(new { message = "Staff account approved." });
        }
        catch (AuthException ex)
        {
            return StatusCode(ex.StatusCode, new { error = ex.Message });
        }
    }

    [Authorize(Roles = "admin")]
    [HttpPost("reject-staff/{userId:int}")]
    public async Task<IActionResult> Reject(int userId)
    {
        try
        {
            await _auth.RejectStaffAsync(userId);
            return Ok(new { message = "Staff account rejected and removed." });
        }
        catch (AuthException ex)
        {
            return StatusCode(ex.StatusCode, new { error = ex.Message });
        }
    }
}
