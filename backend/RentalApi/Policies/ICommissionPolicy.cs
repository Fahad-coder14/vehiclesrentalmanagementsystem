namespace RentalApi.Policies;

public interface ICommissionPolicy
{
    decimal RatePercent { get; }
    decimal Calculate(decimal netRent);
}