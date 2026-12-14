using MealPlanner.Domain.Ingredients;
using MealPlanner.Domain.Shopping;

namespace MealPlanner.Tests.Shared.Factories;

public static class TestPlannedItems
{
    public static PlannedItem Item(string name, MeasureUnit unit, decimal quantity, bool warning = false) =>
        new(TestShoppingNeeds.IdOf(name), name, unit, quantity, warning, []);

    public static PlannedTrip Trip(DateOnly date, params PlannedItem[] items) => new(date, items);

    public static ShoppingTrips Trips(DateOnly start, params PlannedTrip[] trips) => new(start, trips);
}
