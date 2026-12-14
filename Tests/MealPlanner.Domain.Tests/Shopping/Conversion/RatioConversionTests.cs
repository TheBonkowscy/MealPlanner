using AwesomeAssertions;
using MealPlanner.Domain.Ingredients;
using MealPlanner.Domain.Shopping.Conversion;
using MealPlanner.Domain.Shopping.Conversion.Conversions;
using MealPlanner.Tests.Shared.Factories;

namespace MealPlanner.Domain.Tests.Shopping.Conversion;

public class RatioConversionTests
{
    private const decimal Tolerance = 0.000001m;

    [Fact]
    public void Name_IsRatio()
    {
        // Arrange
        var sut = new RatioConversion();

        // Act
        var name = sut.Name;

        // Assert
        name.Should().Be("Ratio");
    }

    [Fact]
    public void Name_IsThePurchaseKindsConstant()
    {
        // Arrange
        var sut = new RatioConversion();

        // Act
        var name = sut.Name;

        // Assert
        name.Should().Be(PurchaseKinds.Ratio);
    }

    [Theory]
    [MemberData(nameof(ContributeTestData))]
    public void Contribute_ScalesTheQuantityByTheRatio(MeasureUnit sourceUnit, decimal sourceAmount,
        MeasureUnit targetUnit, decimal targetAmount, decimal quantity, decimal expected)
    {
        // Arrange
        var sut = new RatioConversion();
        var row = TestPurchaseRules.Ratio("Item", sourceUnit, sourceAmount, targetUnit, targetAmount);

        // Act
        var result = sut.Contribute(row, quantity);

        // Assert
        result.Should().Be(new ConversionContribution(expected, false));
    }

    [Theory]
    [MemberData(nameof(ExactMultipleOfAnInexactRatioTestData))]
    public void Contribute_WholeMultipleOfAnInexactRatio_IsExact(decimal sourceAmount, decimal targetAmount,
        decimal quantity, decimal expected)
    {
        // Arrange
        var sut = new RatioConversion();
        var row = TestPurchaseRules.Ratio("Mix", MeasureUnit.Pinch, sourceAmount, MeasureUnit.Package, targetAmount);

        // Act
        var result = sut.Contribute(row, quantity);

        // Assert
        result.Should().Be(new ConversionContribution(expected, false));
    }

    [Theory]
    [MemberData(nameof(InexactContributeTestData))]
    public void Contribute_ToAnInexactResult_IsWithinTolerance(decimal sourceAmount, decimal targetAmount,
        decimal quantity, decimal expected)
    {
        // Arrange
        var sut = new RatioConversion();
        var row = TestPurchaseRules.Ratio("Mix", MeasureUnit.Pinch, sourceAmount, MeasureUnit.Package, targetAmount);

        // Act
        var result = sut.Contribute(row, quantity);

        // Assert
        result.Quantity.Should().BeApproximately(expected, Tolerance);
        result.IsFloor.Should().BeFalse();
    }

    [Theory]
    [MemberData(nameof(ValidAmountsTestData))]
    public void Validate_TwoPositiveAmounts_ReturnsNull(decimal sourceAmount, decimal targetAmount)
    {
        // Arrange
        var sut = new RatioConversion();
        var row = TestPurchaseRules.Ratio("Bread", MeasureUnit.Slice1, sourceAmount, MeasureUnit.Piece, targetAmount);

        // Act
        var result = sut.Validate(row);

        // Assert
        result.Should().BeNull();
    }

    [Theory]
    [MemberData(nameof(InvalidAmountsTestData))]
    public void Validate_AnAmountMissingZeroOrNegative_ReturnsAMessage(decimal? sourceAmount, decimal? targetAmount)
    {
        // Arrange
        var sut = new RatioConversion();
        var row = TestPurchaseRules.Conversion("Bread", MeasureUnit.Slice1, MeasureUnit.Piece, PurchaseKinds.Ratio,
            sourceAmount, targetAmount);

        // Act
        var result = sut.Validate(row);

        // Assert
        result.Should().NotBeNullOrWhiteSpace();
    }

    [Theory]
    [InlineData(MeasureUnit.Piece, MeasureUnit.Gram)]
    [InlineData(MeasureUnit.Gram, MeasureUnit.Package)]
    [InlineData(MeasureUnit.Milliliter, MeasureUnit.Bottle)]
    [InlineData(MeasureUnit.Slice2, MeasureUnit.Gram)]
    public void Validate_UnitsInAFamily_AreAccepted(MeasureUnit sourceUnit, MeasureUnit targetUnit)
    {
        // Arrange
        var sut = new RatioConversion();
        var row = TestPurchaseRules.Ratio("Tomato", sourceUnit, 1, targetUnit, 1);

        // Act
        var result = sut.Validate(row);

        // Assert
        result.Should().BeNull();
    }

    public static IEnumerable<object[]> ContributeTestData()
    {
        yield return [MeasureUnit.Slice1, 10m, MeasureUnit.Piece, 1m, 13m, 1.3m];
        yield return [MeasureUnit.Piece, 1m, MeasureUnit.Gram, 150m, 3m, 450m];
        yield return [MeasureUnit.Tablespoon, 40m, MeasureUnit.Piece, 3m, 3m, 0.225m];
        yield return [MeasureUnit.Slice1, 10m, MeasureUnit.Piece, 1m, 10m, 1m];
        yield return [MeasureUnit.Slice1, 10m, MeasureUnit.Piece, 1m, 4.5m, 0.45m];
        yield return [MeasureUnit.Slice1, 10m, MeasureUnit.Piece, 1m, 0m, 0m];
        yield return [MeasureUnit.Piece, 1m, MeasureUnit.Gram, 150m, 0.5m, 75m];
        yield return [MeasureUnit.Slice2, 1m, MeasureUnit.Gram, 15m, 7m, 105m];
        yield return [MeasureUnit.Milliliter, 750m, MeasureUnit.Bottle, 1m, 1500m, 2m];
        yield return [MeasureUnit.Milliliter, 750m, MeasureUnit.Bottle, 1m, 3m, 0.004m];
    }

    public static IEnumerable<object[]> ExactMultipleOfAnInexactRatioTestData()
    {
        yield return [3m, 2m, 3m, 2m];
        yield return [7m, 3m, 14m, 6m];
        yield return [3m, 1m, 6m, 2m];
        yield return [6m, 5m, 12m, 10m];
    }

    public static IEnumerable<object[]> InexactContributeTestData()
    {
        yield return [3m, 1m, 1m, 1m / 3m];
        yield return [3m, 2m, 1m, 2m / 3m];
        yield return [7m, 1m, 1m, 1m / 7m];
        yield return [7m, 3m, 2m, 6m / 7m];
        yield return [3m, 1m, 10m, 10m / 3m];
    }

    public static IEnumerable<object[]> ValidAmountsTestData()
    {
        yield return [10m, 1m];
        yield return [1m, 150m];
        yield return [40m, 3m];
        yield return [0.5m, 0.25m];
        yield return [0.000001m, 0.000001m];
        yield return [1m, 1m];
    }

    public static IEnumerable<object?[]> InvalidAmountsTestData()
    {
        yield return [null, 1m];
        yield return [10m, null];
        yield return [null, null];
        yield return [0m, 1m];
        yield return [10m, 0m];
        yield return [0m, 0m];
        yield return [-10m, 1m];
        yield return [10m, -1m];
        yield return [-10m, -1m];
    }
}
