namespace MealPlanner.Domain.Shopping.Conversion.Conversions;

public interface IConversionKind
{
    string Name { get; }
    ConversionContribution Contribute(PurchaseConversion row, decimal quantity);
    string? Validate(PurchaseConversion row);
}