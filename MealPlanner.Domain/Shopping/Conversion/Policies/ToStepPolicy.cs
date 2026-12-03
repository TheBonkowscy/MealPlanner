namespace MealPlanner.Domain.Shopping.Conversion.Policies;

public class ToStepPolicy : IPurchasePolicyKind
{
    public string Name => PurchaseKinds.ToStep;

    public decimal? Apply(PurchasePolicy purchasePolicy, decimal total)
    {
        return total;
    }

    public string? Validate(PurchasePolicy row)
    {
        return string.Empty;
    }
}