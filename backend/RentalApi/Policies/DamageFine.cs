namespace RentalApi.Policies;

public class DamageFine : IFinePolicy
{
    public string FineType => "damage";

    public decimal Calculate(FineContext context) =>
        context.Rental.Inspection?.DamageCharge ?? 0;
}