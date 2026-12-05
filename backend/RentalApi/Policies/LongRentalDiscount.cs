namespace RentalApi.Policies;

// The longer the rental, the bigger the discount
public class LongRentalDiscount : IDiscountPolicy
{
    public decimal Calculate(decimal rentAmount, int days)
    {
        decimal share = days switch
        {
            >= 7 => 0.15m,
            >= 5 => 0.10m,
            >= 3 => 0.05m,
            _ => 0m
        };
        return Math.Round(rentAmount * share, 2);
    }
}