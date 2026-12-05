namespace RentalApi.Policies;

// Staff earn a percentage of the rent (after discount)
public class PercentageCommission : ICommissionPolicy
{
    public decimal RatePercent { get; }

    public PercentageCommission(decimal ratePercent = 5m) => RatePercent = ratePercent;

    public decimal Calculate(decimal netRent) =>
        Math.Round(netRent * RatePercent / 100m, 2);
}