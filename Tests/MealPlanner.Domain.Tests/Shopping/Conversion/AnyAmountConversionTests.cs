using AwesomeAssertions;
using MealPlanner.Domain.Ingredients;
using MealPlanner.Domain.Shopping.Conversion;
using MealPlanner.Domain.Shopping.Conversion.Conversions;
using MealPlanner.Tests.Shared.Factories;

namespace MealPlanner.Domain.Tests.Shopping.Conversion;

public class AnyAmountConversionTests
{
    [Fact]
    public void Name_IsAnyAmount()
    {
        // Arrange
        var sut = new AnyAmountConversion();

        // Act
        var name = sut.Name;

        // Assert
        name.Should().Be("AnyAmount");
    }

    [Fact]
    public void Name_IsThePurchaseKindsConstant()
    {
        // Arrange
        var sut = new AnyAmountConversion();

        // Act
        var name = sut.Name;

        // Assert
        name.Should().Be(PurchaseKinds.AnyAmount);
    }

    [Theory]
    [MemberData(nameof(QuantityTestData))]
    public void Contribute_WhateverTheQuantity_GivesZeroWithAFloor(decimal quantity)
    {
        // Arrange
        var sut = new AnyAmountConversion();
        var row = TestPurchaseRules.AnyAmount("Salt", MeasureUnit.Pinch, MeasureUnit.Package);

        // Act
        var result = sut.Contribute(row, quantity);

        // Assert
        result.Should().Be(new ConversionContribution(0, true));
    }

    [Fact]
    public void Contribute_RowInAFamilyUnit_GivesZeroWithAFloor()
    {
        // Arrange
        var sut = new AnyAmountConversion();
        var row = TestPurchaseRules.AnyAmount("Oil", MeasureUnit.Tablespoon, MeasureUnit.Bottle);

        // Act
        var result = sut.Contribute(row, 3);

        // Assert
        result.Should().Be(new ConversionContribution(0, true));
    }

    [Fact]
    public void Validate_NoAmountsAndATargetWithoutAFamily_ReturnsNull()
    {
        // Arrange
        var sut = new AnyAmountConversion();
        var row = TestPurchaseRules.AnyAmount("Salt", MeasureUnit.Pinch, MeasureUnit.Package);

        // Act
        var result = sut.Validate(row);

        // Assert
        result.Should().BeNull();
    }

    [Theory]
    [MemberData(nameof(AmountsTestData))]
    public void Validate_AnAmountIsSet_ReturnsAMessage(decimal? sourceAmount, decimal? targetAmount)
    {
        // Arrange
        var sut = new AnyAmountConversion();
        var row = TestPurchaseRules.Conversion("Salt", MeasureUnit.Pinch, MeasureUnit.Package, PurchaseKinds.AnyAmount,
            sourceAmount, targetAmount);

        // Act
        var result = sut.Validate(row);

        // Assert
        result.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public void Validate_TargetInTheMassFamily_ReturnsAMessage()
    {
        // Arrange
        var sut = new AnyAmountConversion();
        var row = TestPurchaseRules.AnyAmount("Salt", MeasureUnit.Pinch, MeasureUnit.Gram);

        // Act
        var result = sut.Validate(row);

        // Assert
        result.Should().NotBeNullOrWhiteSpace();
    }

    [Theory]
    [MemberData(nameof(AllUnitsTestData))]
    public void Validate_IsNullOnlyWhenTheTargetUnitBelongsToNoFamily(MeasureUnit target, bool expectsValid)
    {
        // Arrange
        var sut = new AnyAmountConversion();
        var source = target == MeasureUnit.Pinch ? MeasureUnit.Package : MeasureUnit.Pinch;
        var row = TestPurchaseRules.AnyAmount("Salt", source, target);

        // Act
        var result = sut.Validate(row);

        // Assert
        (result is null).Should().Be(expectsValid);
    }

    [Theory]
    [InlineData(MeasureUnit.Tablespoon, MeasureUnit.Bottle)]
    [InlineData(MeasureUnit.Teaspoon, MeasureUnit.Package)]
    [InlineData(MeasureUnit.Gram, MeasureUnit.Package)]
    [InlineData(MeasureUnit.Pinch, MeasureUnit.Package)]
    public void Validate_AnySourceUnit_IsAccepted(MeasureUnit sourceUnit, MeasureUnit targetUnit)
    {
        // Arrange
        var sut = new AnyAmountConversion();
        var row = TestPurchaseRules.AnyAmount("Spice", sourceUnit, targetUnit);

        // Act
        var result = sut.Validate(row);

        // Assert
        result.Should().BeNull();
    }

    public static IEnumerable<object[]> QuantityTestData()
    {
        yield return [0m];
        yield return [0.000001m];
        yield return [1m];
        yield return [3m];
        yield return [1000000m];
    }

    public static IEnumerable<object?[]> AmountsTestData()
    {
        yield return [10m, 1m];
        yield return [1m, null];
        yield return [null, 1m];
        yield return [0m, null];
        yield return [null, 0m];
    }

    public static IEnumerable<object[]> AllUnitsTestData()
    {
        foreach (var unit in Enum.GetValues<MeasureUnit>())
        {
            yield return [unit, UnitFamilies.FamilyOf(unit) is null];
        }
    }
}
