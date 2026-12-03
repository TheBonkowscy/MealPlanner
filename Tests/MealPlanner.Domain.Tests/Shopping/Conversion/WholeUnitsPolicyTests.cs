using AwesomeAssertions;
using MealPlanner.Domain.Ingredients;
using MealPlanner.Domain.Shopping.Conversion;
using MealPlanner.Domain.Shopping.Conversion.Policies;
using MealPlanner.Tests.Shared.Factories;

namespace MealPlanner.Domain.Tests.Shopping.Conversion;

public class WholeUnitsPolicyTests
{
    [Fact]
    public void Name_IsWholeUnits()
    {
        // Arrange
        var sut = new WholeUnitsPolicy();

        // Act
        var name = sut.Name;

        // Assert
        name.Should().Be("WholeUnits");
    }

    [Fact]
    public void Name_IsThePurchaseKindsConstant()
    {
        // Arrange
        var sut = new WholeUnitsPolicy();

        // Act
        var name = sut.Name;

        // Assert
        name.Should().Be(PurchaseKinds.WholeUnits);
    }

    [Theory]
    [MemberData(nameof(ApplyTestData))]
    public void Apply_WithoutARow_RoundsUpToAWholeNumber(decimal total, decimal expected)
    {
        // Arrange
        var sut = new WholeUnitsPolicy();

        // Act
        var result = sut.Apply(null, total);

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [MemberData(nameof(ApplyTestData))]
    public void Apply_WithARow_GivesTheSameAsWithoutOne(decimal total, decimal expected)
    {
        // Arrange
        var sut = new WholeUnitsPolicy();
        var row = TestPurchaseRules.Policy("Chicken", MeasureUnit.Kilogram, PurchaseKinds.WholeUnits);

        // Act
        var result = sut.Apply(row, total);

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void Validate_NoStep_ReturnsNull()
    {
        // Arrange
        var sut = new WholeUnitsPolicy();
        var row = TestPurchaseRules.Policy("Chicken", MeasureUnit.Kilogram, PurchaseKinds.WholeUnits);

        // Act
        var result = sut.Validate(row);

        // Assert
        result.Should().BeNull();
    }

    [Theory]
    [MemberData(nameof(StepTestData))]
    public void Validate_AStepIsSet_ReturnsAMessage(decimal step)
    {
        // Arrange
        var sut = new WholeUnitsPolicy();
        var row = TestPurchaseRules.Policy("Chicken", MeasureUnit.Kilogram, PurchaseKinds.WholeUnits, step);

        // Act
        var result = sut.Validate(row);

        // Assert
        result.Should().NotBeNullOrWhiteSpace();
    }

    public static IEnumerable<object[]> ApplyTestData()
    {
        yield return [1.3m, 2m];
        yield return [2m, 2m];
        yield return [0.000001m, 1m];
        yield return [0.5m, 1m];
        yield return [1m, 1m];
        yield return [1.000001m, 2m];
        yield return [0.999999m, 1m];
        yield return [2.4m, 3m];
        yield return [2.5m, 3m];
        yield return [0m, 0m];
        yield return [1234567.1m, 1234568m];
    }

    public static IEnumerable<object[]> StepTestData()
    {
        yield return [100m];
        yield return [1m];
        yield return [0.25m];
        yield return [0m];
        yield return [-5m];
    }
}
