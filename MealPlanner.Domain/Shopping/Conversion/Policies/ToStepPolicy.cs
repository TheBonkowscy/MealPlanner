namespace MealPlanner.Domain.Shopping.Conversion.Policies;

public class ToStepPolicy : IPurchasePolicyKind
{
    public string Name => PurchaseKinds.ToStep;

    public decimal? Apply(PurchasePolicy? purchasePolicy, decimal total)
    {
        if (total <= 0) return 0;

        var step = purchasePolicy?.Step ?? 1;
        var totalOverStep = Math.Round(total / step, 0, MidpointRounding.AwayFromZero);
        var result = Math.Max(1, totalOverStep) * step;
        return result;
    }

    public string? Validate(PurchasePolicy row)
    {
        return row.Step > 0 ? null : "Step must be greater than zero";
    }
}