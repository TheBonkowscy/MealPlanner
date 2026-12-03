using MealPlanner.Domain.Ingredients;

namespace MealPlanner.Domain.Shopping.Conversion;

public record PurchaseRules
{
    private readonly IEnumerable<PurchaseConversion> _purchases;
    private readonly IEnumerable<PurchasePolicy> _policies;

    public PurchaseRules(IEnumerable<PurchaseConversion> purchases, IEnumerable<PurchasePolicy> policies)
    {
        _purchases = purchases;
        _policies = policies;
    }

    public PurchaseConversion? ConversionFor(int ingredientId, MeasureUnit sourceUnit) =>
        _purchases
            .FirstOrDefault(x => x.SourceUnit == sourceUnit && x.IngredientId == ingredientId) 
        ?? _purchases
            .FirstOrDefault(x => x.IngredientId == ingredientId && UnitFamilies.AreSameFamily(x.SourceUnit, sourceUnit));

    public PurchasePolicy? PolicyFor(int ingredientId, MeasureUnit sourceUnit)
    {
        return _policies.FirstOrDefault(x => x.IngredientId == ingredientId && x.Unit == sourceUnit)
               ?? _policies.FirstOrDefault(x => x.IngredientId == ingredientId && UnitFamilies.AreSameFamily(x.Unit, sourceUnit));
    }
    
    public static PurchaseRules Empty => new([], []);
}