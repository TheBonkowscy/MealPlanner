using System.Collections.Concurrent;
using MealPlanner.Domain.Ingredients;

namespace MealPlanner.Domain.Shopping.Conversion;

public static class UnitFamilies
{
    private static readonly ConcurrentDictionary<MeasureUnit, (UnitFamily Family, decimal Factor)> Units = new()
    {
        [MeasureUnit.Milligram] = (UnitFamily.Mass, 0.001m),
        [MeasureUnit.Gram] = (UnitFamily.Mass, 1m),
        [MeasureUnit.Kilogram] = (UnitFamily.Mass, 1000m),
        
        [MeasureUnit.Milliliter] = (UnitFamily.Volume, 1m),
        [MeasureUnit.Liter] = (UnitFamily.Volume, 1000m),
        [MeasureUnit.Teaspoon] = (UnitFamily.Volume, 5m),
        [MeasureUnit.Tablespoon] = (UnitFamily.Volume, 15m),
        [MeasureUnit.GlassCup] = (UnitFamily.Volume, 250m),
    };
    
    public static bool AreSameFamily(MeasureUnit first, MeasureUnit second)
    {
        var sourceFamily = FamilyOf(first);
        var targetFamily = FamilyOf(second);

        if (sourceFamily is null) return false;
        if (targetFamily is null) return false;
        
        return sourceFamily == targetFamily;
    }

    public static bool TryConvert(decimal value, MeasureUnit source, MeasureUnit target, out decimal result)
    {
        result = default;
        
        if (source == target)
        {
            result = value;
            return true;
        }
        
        if (!AreSameFamily(source, target))
        {
            return false;
        }

        var sourceFactor = Units[source].Factor;
        var targetFactor = Units[target].Factor;

        result = value * sourceFactor / targetFactor;
        return true;
    }

    public static UnitFamily? FamilyOf(MeasureUnit unit) => 
        Units.TryGetValue(unit, out var result) 
            ? result.Family 
            : null;
}