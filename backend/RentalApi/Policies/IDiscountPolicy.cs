namespace RentalApi.Policies;

public interface IDiscountPolicy
{
    decimal Calculate(decimal rentAmount, int days);
}