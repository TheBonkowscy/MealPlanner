namespace MealPlanner.Domain.Shopping.Conversion.Policies;

public interface IPurchasePolicyKind
{
    string Name { get; }
    decimal? Apply(PurchasePolicy? purchasePolicy, decimal total);
    string? Validate(PurchasePolicy row);
}