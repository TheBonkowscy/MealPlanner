namespace MealPlanner.Domain.Shopping.Conversion.Policies;

public class IgnorePolicy : IPurchasePolicyKind
{
    public string Name => PurchaseKinds.Ignore;

    public decimal? Apply(PurchasePolicy? purchasePolicy, decimal total) => null;

    public string? Validate(PurchasePolicy row)
    {
        return row.Step is not null ? "Step must be null" : null;
    }
}