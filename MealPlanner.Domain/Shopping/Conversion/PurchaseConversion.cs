using MealPlanner.Domain.Ingredients;

namespace MealPlanner.Domain.Shopping.Conversion;

public record PurchaseConversion(int IngredientId, MeasureUnit SourceUnit, MeasureUnit TargetUnit, string Kind, decimal? SourceAmount = null, decimal? TargetAmount = null);