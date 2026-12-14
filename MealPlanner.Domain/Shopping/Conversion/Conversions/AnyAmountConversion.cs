namespace MealPlanner.Domain.Shopping.Conversion.Conversions;

public class AnyAmountConversion : IConversionKind
{
    public string Name => PurchaseKinds.AnyAmount;

    public ConversionContribution Contribute(PurchaseConversion conversion, decimal quantity)
    {
        return UnitFamilies.TryConvert(quantity, conversion.SourceUnit, conversion.TargetUnit, out var converted) 
            ? new ConversionContribution(Math.Floor(converted), true) 
            : new ConversionContribution(0, true);
    }

    public string? Validate(PurchaseConversion row)
    {
        var eitherAmountSet = row.SourceAmount is not null || row.TargetAmount is not null;
        if (eitherAmountSet)
        {
            return "Neither Source nor Target Amount can be set";
        }
        
        var targetFamily = UnitFamilies.FamilyOf(row.TargetUnit);
        return targetFamily == null ? null : "Validation error";
    }
}