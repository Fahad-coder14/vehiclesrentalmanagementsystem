namespace RentalApi.Exceptions;

// Thrown for a wrong, expired or over-used OTP
public class InvalidOtpException : Exception
{
    public InvalidOtpException(string message) : base(message) { }
}