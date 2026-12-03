using AwesomeAssertions;
using MealPlanner.Domain.Ingredients;
using MealPlanner.Domain.Shopping.Conversion;
using MealPlanner.Domain.Shopping.Conversion.Policies;
using MealPlanner.Tests.Shared.Factories;

namespace MealPlanner.Domain.Tests.Shopping.Conversion;

public class ToStepPolicyTests
{
    [Fact]
    public void Name_IsToStep()
    {
        // Arrange
        var sut = new ToStepPolicy();

        // Act
        var name = sut.Name;

        // Assert
        name.Should().Be("ToStep");
    }

    [Fact]
    public void Name_IsThePurchaseKindsConstant()
    {
        // Arrange
        var sut = new ToStepPolicy();

        // Act
        var name = sut.Name;

        // Assert
        name.Should().Be(PurchaseKinds.ToStep);
    }

    [Theory]
    [MemberData(nameof(ApplyTestData))]
    public void Apply_RoundsUpToAMultipleOfTheStep(decimal step, decimal total, decimal expected)
    {
        // Arrange
        var sut = new ToStepPolicy();
        var row = TestPurchaseRules.Policy("Ham", MeasureUnit.Gram, PurchaseKinds.ToStep, step);

        // Act
        var result = sut.Apply(row, total);

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [MemberData(nameof(ValidStepTestData))]
    public void Validate_APositiveStep_ReturnsNull(decimal step)
    {
        // Arrange
        var sut = new ToStepPolicy();
        var row = TestPurchaseRules.Policy("Ham", MeasureUnit.Gram, PurchaseKinds.ToStep, step);

        // Act
        var result = sut.Validate(row);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public void Validate_NoStep_ReturnsAMessage()
    {
        // Arrange
        var sut = new ToStepPolicy();
        var row = TestPurchaseRules.Policy("Ham", MeasureUnit.Gram, PurchaseKinds.ToStep);

        // Act
        var result = sut.Validate(row);

        // Assert
        result.Should().NotBeNullOrWhiteSpace();
    }

    [Theory]
    [MemberData(nameof(NonPositiveStepTestData))]
    public void Validate_AStepOfZeroOrLess_ReturnsAMessage(decimal step)
    {
        // Arrange
        var sut = new ToStepPolicy();
        var row = TestPurchaseRules.Policy("Ham", MeasureUnit.Gram, PurchaseKinds.ToStep, step);

        // Act
        var result = sut.Validate(row);

        // Assert
        result.Should().NotBeNullOrWhiteSpace();
    }

    public static IEnumerable<object[]> ApplyTestData()
    {
        yield return [100m, 205m, 300m];
        yield return [100m, 100m, 100m];
        yield return [0.25m, 0.3m, 0.5m];
        yield return [100m, 0.000001m, 100m];
        yield return [100m, 100.000001m, 200m];
        yield return [100m, 0m, 0m];
        yield return [15m, 31m, 45m];
        yield return [250m, 1000m, 1000m];
        yield return [250m, 1001m, 1250m];
        yield return [500m, 1m, 500m];
        yield return [0.1m, 0.3m, 0.3m];
        yield return [1m, 2.5m, 3m];
        yield return [0.5m, 1.2m, 1.5m];
    }

    public static IEnumerable<object[]> ValidStepTestData()
    {
        yield return [100m];
        yield return [1m];
        yield return [0.25m];
        yield return [0.000001m];
    }

    public static IEnumerable<object[]> NonPositiveStepTestData()
    {
        yield return [0m];
        yield return [-5m];
        yield return [-0.25m];
        yield return [-0.000001m];
    }
}
