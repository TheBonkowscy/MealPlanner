namespace MealPlanner.Domain.Shopping.Conversion.Policies;

public class WholeUnitsPolicy : IPurchasePolicyKind
{
    public string Name => PurchaseKinds.WholeUnits;

    public decimal? Apply(PurchasePolicy purchasePolicy, decimal total)
    {
        return total;
    }

    public string? Validate(PurchasePolicy row)
    {
        return string.Empty;
    }
}