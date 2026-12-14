namespace MealPlanner.Domain.Shopping.Conversion.Policies;

public class WholeUnitsPolicy : IPurchasePolicyKind
{
    public string Name => PurchaseKinds.WholeUnits;

    public decimal? Apply(PurchasePolicy? purchasePolicy, decimal total)
    {
        if (total <= 0)
        {
            return 0;
        }
        
        return Math.Max(1, Math.Round(total, MidpointRounding.AwayFromZero));
    }

    public string? Validate(PurchasePolicy row)
    {
        return row.Step is not null ? "Step can not be set" : null;
    }
}