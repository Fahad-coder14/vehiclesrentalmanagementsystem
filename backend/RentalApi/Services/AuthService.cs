using System.Security.Cryptography;
using Microsoft.Data.SqlClient;
using RentalApi.Exceptions;
using RentalApi.Models;
using RentalApi.Repositories;

namespace RentalApi.Services;

public class AuthService
{
    private const int OtpMinutes = 5;
    private const int MaxAttempts = 5;

    private readonly AuthRepository _repo;
    private readonly IEnumerable<INotificationSender> _senders;

    public AuthService(AuthRepository repo, IEnumerable<INotificationSender> senders)
    {
        _repo = repo;
        _senders = senders;
    }

    public async Task<string> SignupAsync(SignupRequest req)
    {
        string? email = string.IsNullOrWhiteSpace(req.Email) ? null : req.Email.Trim().ToLower();
        string? phone = string.IsNullOrWhiteSpace(req.Phone) ? null : NormalizePhone(req.Phone);
        string type = (req.AccountType ?? "customer").Trim().ToLower();

        if (string.IsNullOrWhiteSpace(req.FullName))
            throw new AuthException("Full name is required.");
        if (type != "customer" && type != "staff")
            throw new AuthException("Account type must be customer or staff.");
        if (email == null && phone == null)
            throw new AuthException("Give an email or a phone number.");
        if (req.Password.Length < 6)
            throw new AuthException("Password must be at least 6 characters.");

        string hash = BCrypt.Net.BCrypt.HashPassword(req.Password);

        // Customers are approved at once. Staff must wait for the admin.
        bool approved = type == "customer";

        int userId;
        try
        {
            userId = await _repo.CreateUserAsync(req.FullName.Trim(), email, phone, hash, type, approved);
        }
        catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
        {
            throw new AuthException("This email or phone is already registered.", 409);
        }

        await SendOtpAsync(userId, email, phone);

        return approved
            ? "Account created. A 6-digit code was sent. It is valid for 5 minutes."
            : "Account created. A 6-digit code was sent. After you verify it, the admin must approve your staff account before you can log in.";
    }

    public async Task VerifyOtpAsync(VerifyOtpRequest req)
    {
        var user = await _repo.FindByLoginAsync(req.Login.Trim().ToLower())
                   ?? await _repo.FindByLoginAsync(req.Login.Trim())
                   ?? await _repo.FindByLoginAsync(NormalizePhone(req.Login.Trim())!)
                   ?? throw new AuthException("User not found.", 404);

        if (user.IsVerified)
            throw new AuthException("Account is already verified.");

        var otp = await _repo.GetActiveOtpAsync(user.UserId)
                  ?? throw new AuthException("No active code. Please sign up again.");

        if (otp.Attempts >= MaxAttempts)
            throw new AuthException("Too many wrong attempts.", 429);
        if (otp.ExpiresAt < DateTime.Now)
            throw new AuthException("The code has expired.");

        if (!BCrypt.Net.BCrypt.Verify(req.Code.Trim(), otp.CodeHash))
        {
            await _repo.AddAttemptAsync(otp.OtpId);
            throw new AuthException("Wrong code.");
        }

        await _repo.CompleteVerificationAsync(otp.OtpId, user.UserId);
    }

    public async Task<AuthUser> LoginAsync(LoginRequest req)
    {
        var user = await _repo.FindByLoginAsync(req.Login.Trim().ToLower())
                   ?? await _repo.FindByLoginAsync(req.Login.Trim())
                   ?? await _repo.FindByLoginAsync(NormalizePhone(req.Login.Trim())!)
                   ?? throw new AuthException("Wrong login or password.", 401);

        if (!BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
            throw new AuthException("Wrong login or password.", 401);

        if (!user.IsVerified)
            throw new AuthException("Please verify your OTP first.", 403);

        if (!user.IsApproved)
            throw new AuthException("Your staff account is waiting for admin approval.", 403);

        return user;
    }

    public Task<List<AuthUser>> PendingStaffAsync()
    {
        return _repo.ListPendingStaffAsync();
    }

    public async Task ApproveStaffAsync(int userId)
    {
        if (!await _repo.ApproveStaffAsync(userId))
            throw new AuthException("No waiting staff account with that id.", 404);
    }

    public async Task RejectStaffAsync(int userId)
    {
        if (!await _repo.RejectStaffAsync(userId))
            throw new AuthException("No waiting staff account with that id.", 404);
    }

    // Stores every phone number in one format: 03XXXXXXXXX.
    // So +923001234567 and 03001234567 are the same number.
    public static string? NormalizePhone(string? phone)
    {
        if (phone == null) return null;
        string t = phone.Trim();
        return t.StartsWith("+92") && t.Length > 3 ? "0" + t.Substring(3) : t;
    }
    private const int ResendSeconds = 60;

    // A new code is allowed only 60 seconds after the last one was made.
    public static bool CanResend(DateTime lastCodeExpiresAt, DateTime now)
    {
        DateTime made = lastCodeExpiresAt.AddMinutes(-OtpMinutes);
        return (now - made).TotalSeconds >= ResendSeconds;
    }

    public async Task<string> ResendOtpAsync(ResendOtpRequest req)
    {
        var user = await _repo.FindByLoginAsync(req.Login.Trim().ToLower())
                   ?? await _repo.FindByLoginAsync(req.Login.Trim())
                   ?? await _repo.FindByLoginAsync(NormalizePhone(req.Login.Trim())!)
                   ?? throw new AuthException("User not found.", 404);

        if (user.IsVerified)
            throw new AuthException("Account is already verified.");

        var old = await _repo.GetActiveOtpAsync(user.UserId);
        if (old != null && !CanResend(old.Value.ExpiresAt, DateTime.Now))
            throw new AuthException($"Please wait {ResendSeconds} seconds before asking for a new code.", 429);

        await SendOtpAsync(user.UserId, user.Email, user.Phone);
        return "A new 6-digit code was sent. It is valid for 5 minutes.";
    }
    private async Task SendOtpAsync(int userId, string? email, string? phone)
    {
        string channel = email != null ? "email" : "sms";
        string recipient = email ?? phone!;

        string code = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
        string codeHash = BCrypt.Net.BCrypt.HashPassword(code);

        await _repo.SaveOtpAsync(userId, codeHash, channel, DateTime.Now.AddMinutes(OtpMinutes));

        var sender = _senders.First(s => s.Channel == channel);
        await sender.SendAsync(recipient, $"Your verification code is {code}");
    }
}
