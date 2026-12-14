using AwesomeAssertions;
using MealPlanner.Domain.Ingredients;
using MealPlanner.Domain.Shopping.Conversion;
using MealPlanner.Domain.Shopping.Conversion.Policies;
using MealPlanner.Tests.Shared.Factories;

namespace MealPlanner.Domain.Tests.Shopping.Conversion;

public class IgnorePolicyTests
{
    [Fact]
    public void Name_IsIgnore()
    {
        // Arrange
        var sut = new IgnorePolicy();

        // Act
        var name = sut.Name;

        // Assert
        name.Should().Be("Ignore");
    }

    [Fact]
    public void Name_IsThePurchaseKindsConstant()
    {
        // Arrange
        var sut = new IgnorePolicy();

        // Act
        var name = sut.Name;

        // Assert
        name.Should().Be(PurchaseKinds.Ignore);
    }

    [Theory]
    [MemberData(nameof(TotalTestData))]
    public void Apply_WhateverTheTotal_ReturnsNull(decimal total)
    {
        // Arrange
        var sut = new IgnorePolicy();
        var row = TestPurchaseRules.Policy("Water", MeasureUnit.Milliliter, PurchaseKinds.Ignore);

        // Act
        var result = sut.Apply(row, total);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public void Apply_WithoutARow_ReturnsNull()
    {
        // Arrange
        var sut = new IgnorePolicy();

        // Act
        var result = sut.Apply(null, 1);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public void Validate_NoStep_ReturnsNull()
    {
        // Arrange
        var sut = new IgnorePolicy();
        var row = TestPurchaseRules.Policy("Water", MeasureUnit.Milliliter, PurchaseKinds.Ignore);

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
        var sut = new IgnorePolicy();
        var row = TestPurchaseRules.Policy("Water", MeasureUnit.Milliliter, PurchaseKinds.Ignore, step);

        // Act
        var result = sut.Validate(row);

        // Assert
        result.Should().NotBeNullOrWhiteSpace();
    }

    public static IEnumerable<object[]> TotalTestData()
    {
        yield return [0m];
        yield return [0.000001m];
        yield return [1m];
        yield return [1.5m];
        yield return [1000m];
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
