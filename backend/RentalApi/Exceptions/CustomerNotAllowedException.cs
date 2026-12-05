namespace RentalApi.Exceptions;

// Thrown for blacklisted customers or expired licences
public class CustomerNotAllowedException : Exception
{
    public CustomerNotAllowedException(string message) : base(message) { }
}