using MealPlanner.Domain.Ingredients;
using MealPlanner.Domain.Shopping.Conversion;

namespace MealPlanner.Tests.Shared.Factories;

public static class TestPurchaseRules
{
    private const string RatioKind = "Ratio";
    private const string AnyAmountKind = "AnyAmount";

    public static PurchaseConversion Ratio(string ingredient, MeasureUnit source, decimal sourceAmount,
        MeasureUnit target, decimal targetAmount) =>
        Conversion(ingredient, source, target, RatioKind, sourceAmount, targetAmount);

    public static PurchaseConversion AnyAmount(string ingredient, MeasureUnit source, MeasureUnit target) =>
        Conversion(ingredient, source, target, AnyAmountKind);

    public static PurchaseConversion Conversion(string ingredient, MeasureUnit source, MeasureUnit target,
        string kind, decimal? sourceAmount = null, decimal? targetAmount = null) =>
        new(TestShoppingNeeds.IdOf(ingredient), source, target, kind, sourceAmount, targetAmount);

    public static PurchasePolicy Policy(string ingredient, MeasureUnit unit, string kind, decimal? step = null) =>
        new(TestShoppingNeeds.IdOf(ingredient), unit, kind, step);

    public static PurchaseRules Rules(IEnumerable<PurchaseConversion>? conversions = null,
        IEnumerable<PurchasePolicy>? policies = null) =>
        new(conversions ?? [], policies ?? []);
}
