using MealPlanner.Domain.Ingredients;

namespace MealPlanner.Domain.Shopping.Conversion;

public record PurchasePolicy(int IngredientId, MeasureUnit Unit, string Kind, decimal? Step = null);