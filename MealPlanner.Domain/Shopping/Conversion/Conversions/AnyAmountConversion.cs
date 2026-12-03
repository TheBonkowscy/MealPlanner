namespace MealPlanner.Domain.Shopping.Conversion.Conversions;

public class AnyAmountConversion : IConversionKind
{
    public string Name { get; } = PurchaseKinds.AnyAmount;

    public ConversionContribution Contribute(PurchaseConversion conversion, decimal quantity)
    {
        return new ConversionContribution(quantity, true);
    }

    public string? Validate(PurchaseConversion row)
    {
        return string.Empty;
    }
}