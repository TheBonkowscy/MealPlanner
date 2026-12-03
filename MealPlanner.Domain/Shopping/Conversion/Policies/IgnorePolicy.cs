namespace MealPlanner.Domain.Shopping.Conversion.Policies;

public class IgnorePolicy : IPurchasePolicyKind
{
    public string Name => PurchaseKinds.Ignore;

    public decimal? Apply(PurchasePolicy purchasePolicy, decimal total)
    {
        return total;
    }

    public string? Validate(PurchasePolicy row)
    {
        return string.Empty;
    }
}