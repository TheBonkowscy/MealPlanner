namespace MealPlanner.Domain.Shopping.Conversion.Conversions;

public class RatioConversion : IConversionKind
{
    public string Name => PurchaseKinds.Ratio;

    public ConversionContribution Contribute(PurchaseConversion row, decimal quantity) =>
        new((quantity * row.TargetAmount / row.SourceAmount) ?? 0, false);

    public string? Validate(PurchaseConversion row)
    {
        var eitherAmountInvalid = row.SourceAmount is null or <= 0 
                                  || row.TargetAmount is null or <= 0;
        if (eitherAmountInvalid)
        {
            return "Amount must be greater than zero";
        }

        var sameFamilies = UnitFamilies.AreSameFamily(row.SourceUnit, row.TargetUnit);
        return !sameFamilies ? null : "Units can not be from the same family";
    }
}