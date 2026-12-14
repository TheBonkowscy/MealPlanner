using AwesomeAssertions;
using MealPlanner.Domain.Shopping.Conversion;
using MealPlanner.Domain.Shopping.Conversion.Conversions;
using MealPlanner.Domain.Shopping.Conversion.Policies;

namespace MealPlanner.Domain.Tests.Shopping.Conversion;

public class PurchaseKindsTests
{
    [Theory]
    [MemberData(nameof(ConstantsTestData))]
    public void Constants_AreThePersistedNames(string constant, string persistedName)
    {
        // Arrange
        // Act
        var value = constant;

        // Assert
        value.Should().Be(persistedName);
    }

    [Fact]
    public void Conversions_AreRatioAndAnyAmount()
    {
        // Arrange
        // Act
        var names = PurchaseKinds.Conversions.Select(kind => kind.Name);

        // Assert
        names.Should().BeEquivalentTo(["Ratio", "AnyAmount"]);
    }

    [Fact]
    public void Policies_AreWholeUnitsToStepAndIgnore()
    {
        // Arrange
        // Act
        var names = PurchaseKinds.Policies.Select(kind => kind.Name);

        // Assert
        names.Should().BeEquivalentTo(["WholeUnits", "ToStep", "Ignore"]);
    }

    [Fact]
    public void Conversions_HaveUniqueNames()
    {
        // Arrange
        // Act
        var names = PurchaseKinds.Conversions.Select(kind => kind.Name);

        // Assert
        names.Should().OnlyHaveUniqueItems();
    }

    [Fact]
    public void Policies_HaveUniqueNames()
    {
        // Arrange
        // Act
        var names = PurchaseKinds.Policies.Select(kind => kind.Name);

        // Assert
        names.Should().OnlyHaveUniqueItems();
    }

    [Theory]
    [InlineData(PurchaseKinds.Ratio, typeof(RatioConversion))]
    [InlineData(PurchaseKinds.AnyAmount, typeof(AnyAmountConversion))]
    public void Conversions_EachNameIsServedByItsClass(string name, Type expectedType)
    {
        // Arrange
        // Act
        var kind = PurchaseKinds.Conversions.Single(conversion => conversion.Name == name);

        // Assert
        kind.Should().BeOfType(expectedType);
    }

    [Theory]
    [InlineData(PurchaseKinds.WholeUnits, typeof(WholeUnitsPolicy))]
    [InlineData(PurchaseKinds.ToStep, typeof(ToStepPolicy))]
    [InlineData(PurchaseKinds.Ignore, typeof(IgnorePolicy))]
    public void Policies_EachNameIsServedByItsClass(string name, Type expectedType)
    {
        // Arrange
        // Act
        var kind = PurchaseKinds.Policies.Single(policy => policy.Name == name);

        // Assert
        kind.Should().BeOfType(expectedType);
    }

    [Fact]
    public void Conversions_RegisterEveryConversionKindClass()
    {
        // Arrange
        var implementations = typeof(IConversionKind).Assembly.GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false } && typeof(IConversionKind).IsAssignableFrom(type))
            .Select(type => type.FullName);

        // Act
        var registered = PurchaseKinds.Conversions.Select(kind => kind.GetType().FullName);

        // Assert
        registered.Should().BeEquivalentTo(implementations);
    }

    [Fact]
    public void Policies_RegisterEveryPolicyKindClass()
    {
        // Arrange
        var implementations = typeof(IPurchasePolicyKind).Assembly.GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false } && typeof(IPurchasePolicyKind).IsAssignableFrom(type))
            .Select(type => type.FullName);

        // Act
        var registered = PurchaseKinds.Policies.Select(kind => kind.GetType().FullName);

        // Assert
        registered.Should().BeEquivalentTo(implementations);
    }

    public static IEnumerable<object[]> ConstantsTestData()
    {
        yield return [PurchaseKinds.Ratio, "Ratio"];
        yield return [PurchaseKinds.AnyAmount, "AnyAmount"];
        yield return [PurchaseKinds.WholeUnits, "WholeUnits"];
        yield return [PurchaseKinds.ToStep, "ToStep"];
        yield return [PurchaseKinds.Ignore, "Ignore"];
    }
}
