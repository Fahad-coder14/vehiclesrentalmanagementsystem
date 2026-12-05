namespace RentalApi.Policies;

public interface IFinePolicy
{
    string FineType { get; }
    decimal Calculate(FineContext context);
}