using MealPlanner.Domain.Shopping.Conversion.Conversions;
using MealPlanner.Domain.Shopping.Conversion.Policies;

namespace MealPlanner.Domain.Shopping.Conversion;

public static class PurchaseKinds
{
    public const string AnyAmount = "AnyAmount";
    public const string Ratio = "Ratio";
    public const string WholeUnits = "WholeUnits";
    public const string ToStep = "ToStep";
    public const string Ignore = "Ignore";

    public static List<IConversionKind> Conversions { get; } = [new AnyAmountConversion(), new RatioConversion()];

    public static List<IPurchasePolicyKind> Policies { get; } =
        [new IgnorePolicy(), new ToStepPolicy(), new WholeUnitsPolicy()];
}