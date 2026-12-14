using MealPlanner.Domain.Ingredients;
using MealPlanner.Domain.Shopping.Conversion.Policies;

namespace MealPlanner.Domain.Shopping.Conversion.Conversions;

public interface IConvertToPurchaseUnits
{
    ShoppingTrips Convert(ShoppingTrips trips, PurchaseRules rules);
}

public class PurchaseUnitConverter(IEnumerable<IConversionKind> conversions, IEnumerable<IPurchasePolicyKind> policies) : IConvertToPurchaseUnits
{
    public ShoppingTrips Convert(ShoppingTrips trips, PurchaseRules rules)
    {
        var newTrips = trips.Trips
            .Select(trip => trip with { Items = ConvertTrip(trip, rules) })
            .Where(trip => trip.Items.Count > 0).ToList();
        return trips with { Trips = newTrips };
    }

    private List<PlannedItem> ConvertTrip(PlannedTrip trip, PurchaseRules rules) =>
    [
        .. trip.Items.GroupBy(x => x.IngredientId)
            .SelectMany(x => ConvertIngredient([.. x], rules))
            .OrderBy(x => x.IngredientName, StringComparer.CurrentCultureIgnoreCase)
            .ThenBy(x => x.Unit)
    ];

    private IEnumerable<PlannedItem> ConvertIngredient(List<PlannedItem> parts, PurchaseRules rules)
    {
        return parts.Select(x => ToEntry(x, rules)).GroupBy(BuildKey)
            .Select(x => BuildLine([.. x], rules)).OfType<PlannedItem>();
    }
    
    private sealed record Entry(PlannedItem Part, MeasureUnit Unit, decimal Quantity, bool IsFloor, bool Converted);

    private Entry ToEntry(PlannedItem part, PurchaseRules rules)
    {
        var conversion = rules.ConversionFor(part.IngredientId, part.Unit);
        var kind = conversions.FirstOrDefault(x => x.Name == conversion?.Kind);
        if (conversion is null || kind is null)
        {
            return new Entry(part, part.Unit, part.Quantity, false, false);
        }
        
        var inSource = InUnit(part.Quantity, part.Unit, conversion.SourceUnit);
        var contribution = kind.Contribute(conversion, inSource);

        return new Entry(part, conversion.TargetUnit, contribution.Quantity, contribution.IsFloor, true);
    }

    private static (UnitFamily?, MeasureUnit?) BuildKey(Entry entry)
    {
        var unit = entry.Unit;
        var family = UnitFamilies.FamilyOf(unit);
        if (family is null)
        {
            return (null, unit);
        }

        return (family, null);
    }

    private PlannedItem? BuildLine(List<Entry> entries, PurchaseRules rules)
    {
        var first = entries[0];
        var family = UnitFamilies.FamilyOf(first.Unit);
        
        var ingredientId = first.Part.IngredientId;
        var ingredientName = first.Part.IngredientName;
        var ingredientUnit = first.Unit;
        var policy = rules.PolicyFor(ingredientId, first.Unit);
        var policyKind = policies.FirstOrDefault(x => x.Name == policy?.Kind);
        
        return family is null 
            ? MapWithoutFamily(ingredientId, ingredientName, entries, policy, policyKind, ingredientUnit) 
            : MapWithFamily(ingredientId, ingredientName, entries, policy, policyKind, family.Value);
    }

    private PlannedItem? MapWithoutFamily(int ingredientId,
        string ingredientName,
        List<Entry> entries,
        PurchasePolicy? policy,
        IPurchasePolicyKind? policyKind,
        MeasureUnit unit)
    {
        var total = entries.Sum(x => x.Quantity);
        if (entries.Any(x => x.IsFloor))
        {
            total = Math.Max(total, 1);
        }

        if (policyKind is not null && policy is not null)
        {
            total = Math.Round(total, 6, MidpointRounding.AwayFromZero);
            var applied = policyKind.Apply(policy, total);
            if (applied is null) return null;
            total = applied.Value;
        }
        else if (entries.Any(x => x.Converted))
        {
            total = Math.Round(total, 6, MidpointRounding.AwayFromZero);
            var wholeUnitsPolicy = policies.First(x => x.Name == PurchaseKinds.WholeUnits);
            total = wholeUnitsPolicy.Apply(null, total) ?? total;
        }

        return new PlannedItem(ingredientId,
            ingredientName,
            unit,
            total,
            entries.Any(x => x.Part.ShelfLifeWarning),
            ConvertedFrom(entries, unit, total));
    }

    private static PlannedItem? MapWithFamily(int ingredientId,
        string ingredientName,
        List<Entry> entries,
        PurchasePolicy? policy,
        IPurchasePolicyKind? policyKind,
        UnitFamily family)
    {
        MeasureUnit finalUnit;
        decimal finalQuantity;
        
        var baseUnit = family == UnitFamily.Mass ? MeasureUnit.Gram : MeasureUnit.Milliliter;
        var total = entries.Sum(x => InUnit(x.Quantity, x.Unit, baseUnit));
        
        var hasPolicy = policy is not null && policyKind is not null;
        if (hasPolicy)
        {
            total = InUnit(total, baseUnit, policy!.Unit);
            total = Math.Round(total, 6, MidpointRounding.AwayFromZero);
            var applied = policyKind!.Apply(policy, total);
            if (applied is null)
            {
                return null;
            }

            finalUnit = policy.Unit;
            finalQuantity = applied.Value;
        }
        else
        {
            var candidates = entries.Select(x => x.Unit).Distinct().ToList();
            var unitsDescending = candidates.OrderByDescending(x => InUnit(1, x, baseUnit)).ToList();
            var fittingUnits = unitsDescending.Where(x => InUnit(total, baseUnit, x) >= 1).ToList();
            finalUnit = fittingUnits.Count > 0 ? fittingUnits[0] : unitsDescending.Last();
            finalQuantity = InUnit(total, baseUnit, finalUnit);
        }
        
        return new PlannedItem(ingredientId,
            ingredientName,
            finalUnit,
            finalQuantity,
            entries.Any(x => x.Part.ShelfLifeWarning),
            ConvertedFrom(entries, finalUnit, finalQuantity));
    }

    private static decimal InUnit(decimal value, MeasureUnit from, MeasureUnit to)
    {
        _ = UnitFamilies.TryConvert(value, from, to, out var result);
        return result;
    }

    private static List<ConvertedPart> ConvertedFrom(List<Entry> entries, MeasureUnit unit, decimal quantity)
    {
        var firstEntry = entries.First();
        var firstPart = firstEntry.Part;
        return entries.Count == 1 
               && !firstEntry.Converted
               && firstPart.Unit == unit
               && firstPart.Quantity == quantity
            ? [] 
            :
            [
                .. entries.Select(x => new ConvertedPart(x.Part.Unit, x.Part.Quantity))
                    .OrderBy(x => x.Unit).ThenBy(x => x.Quantity)
            ];
    }
}
