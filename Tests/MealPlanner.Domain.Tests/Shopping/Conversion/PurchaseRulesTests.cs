using AwesomeAssertions;
using MealPlanner.Domain.Ingredients;
using MealPlanner.Domain.Shopping.Conversion;
using MealPlanner.Tests.Shared.Factories;

namespace MealPlanner.Domain.Tests.Shopping.Conversion;

public class PurchaseRulesTests
{
    [Fact]
    public void ConversionFor_RowStatedInThatUnit_IsReturned()
    {
        // Arrange
        var row = TestPurchaseRules.Ratio("Bread", MeasureUnit.Slice1, 10, MeasureUnit.Piece, 1);
        var rules = TestPurchaseRules.Rules([row]);

        // Act
        var result = rules.ConversionFor(TestShoppingNeeds.IdOf("Bread"), MeasureUnit.Slice1);

        // Assert
        result.Should().BeSameAs(row);
    }

    [Theory]
    [InlineData(MeasureUnit.Tablespoon)]
    [InlineData(MeasureUnit.Liter)]
    [InlineData(MeasureUnit.Teaspoon)]
    [InlineData(MeasureUnit.GlassCup)]
    public void ConversionFor_RowStatedInAnotherUnitOfTheVolumeFamily_IsReturned(MeasureUnit asked)
    {
        // Arrange
        var row = TestPurchaseRules.Ratio("Wine", MeasureUnit.Milliliter, 750, MeasureUnit.Bottle, 1);
        var rules = TestPurchaseRules.Rules([row]);

        // Act
        var result = rules.ConversionFor(TestShoppingNeeds.IdOf("Wine"), asked);

        // Assert
        result.Should().BeSameAs(row);
    }

    [Theory]
    [InlineData(MeasureUnit.Milligram)]
    [InlineData(MeasureUnit.Kilogram)]
    public void ConversionFor_RowStatedInAnotherUnitOfTheMassFamily_IsReturned(MeasureUnit asked)
    {
        // Arrange
        var row = TestPurchaseRules.Ratio("Pasta", MeasureUnit.Gram, 500, MeasureUnit.Package, 1);
        var rules = TestPurchaseRules.Rules([row]);

        // Act
        var result = rules.ConversionFor(TestShoppingNeeds.IdOf("Pasta"), asked);

        // Assert
        result.Should().BeSameAs(row);
    }

    [Fact]
    public void ConversionFor_UnitOfAnotherFamily_ReturnsNull()
    {
        // Arrange
        var row = TestPurchaseRules.Ratio("Pasta", MeasureUnit.Gram, 500, MeasureUnit.Package, 1);
        var rules = TestPurchaseRules.Rules([row]);

        // Act
        var result = rules.ConversionFor(TestShoppingNeeds.IdOf("Pasta"), MeasureUnit.Milliliter);

        // Assert
        result.Should().BeNull();
    }

    [Theory]
    [InlineData(MeasureUnit.Piece)]
    [InlineData(MeasureUnit.Teaspoon)]
    [InlineData(MeasureUnit.Gram)]
    public void ConversionFor_UnitWithoutAFamily_NeedsTheExactUnit(MeasureUnit asked)
    {
        // Arrange
        var row = TestPurchaseRules.AnyAmount("Salt", MeasureUnit.Pinch, MeasureUnit.Package);
        var rules = TestPurchaseRules.Rules([row]);

        // Act
        var result = rules.ConversionFor(TestShoppingNeeds.IdOf("Salt"), asked);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public void ConversionFor_OtherIngredient_ReturnsNull()
    {
        // Arrange
        var row = TestPurchaseRules.Ratio("Bread", MeasureUnit.Slice1, 10, MeasureUnit.Piece, 1);
        var rules = TestPurchaseRules.Rules([row]);

        // Act
        var result = rules.ConversionFor(TestShoppingNeeds.IdOf("Butter"), MeasureUnit.Slice1);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public void ConversionFor_TwoIngredientsOnTheSameUnit_EachGetsItsOwnRow()
    {
        // Arrange
        var breadRow = TestPurchaseRules.Ratio("Bread", MeasureUnit.Slice1, 10, MeasureUnit.Piece, 1);
        var hamRow = TestPurchaseRules.Ratio("Ham", MeasureUnit.Slice1, 1, MeasureUnit.Gram, 15);
        var rules = TestPurchaseRules.Rules([breadRow, hamRow]);

        // Act
        var bread = rules.ConversionFor(TestShoppingNeeds.IdOf("Bread"), MeasureUnit.Slice1);
        var ham = rules.ConversionFor(TestShoppingNeeds.IdOf("Ham"), MeasureUnit.Slice1);

        // Assert
        bread.Should().BeSameAs(breadRow);
        ham.Should().BeSameAs(hamRow);
    }

    [Fact]
    public void ConversionFor_OneIngredientWithRowsOfTwoFamilies_ReturnsTheRowOfTheAskedFamily()
    {
        // Arrange
        var massRow = TestPurchaseRules.Ratio("Butter", MeasureUnit.Gram, 200, MeasureUnit.Piece, 1);
        var volumeRow = TestPurchaseRules.Ratio("Butter", MeasureUnit.Tablespoon, 40, MeasureUnit.Piece, 3);
        var rules = TestPurchaseRules.Rules([massRow, volumeRow]);
        var butter = TestShoppingNeeds.IdOf("Butter");

        // Act
        var inKilograms = rules.ConversionFor(butter, MeasureUnit.Kilogram);
        var inLiters = rules.ConversionFor(butter, MeasureUnit.Liter);

        // Assert
        inKilograms.Should().BeSameAs(massRow);
        inLiters.Should().BeSameAs(volumeRow);
    }

    [Fact]
    public void ConversionFor_IgnoresPolicyRows()
    {
        // Arrange
        var policy = TestPurchaseRules.Policy("Ham", MeasureUnit.Gram, "ToStep", 100);
        var rules = TestPurchaseRules.Rules(policies: [policy]);

        // Act
        var result = rules.ConversionFor(TestShoppingNeeds.IdOf("Ham"), MeasureUnit.Gram);

        // Assert
        result.Should().BeNull();
    }

    [Theory]
    [MemberData(nameof(RowUnitAndAskedUnitTestData))]
    public void ConversionFor_ReturnsTheRowOnlyForTheUnitItselfOrItsFamily(MeasureUnit rowUnit, MeasureUnit askedUnit, bool expectsRow)
    {
        // Arrange
        var row = TestPurchaseRules.Conversion("Salt", rowUnit, AnyOtherUnit(rowUnit), "Ratio", 1, 1);
        var rules = TestPurchaseRules.Rules([row]);

        // Act
        var result = rules.ConversionFor(TestShoppingNeeds.IdOf("Salt"), askedUnit);

        // Assert
        result.Should().Be(expectsRow ? row : null);
    }

    [Fact]
    public void PolicyFor_RowStatedInThatUnit_IsReturned()
    {
        // Arrange
        var row = TestPurchaseRules.Policy("Ham", MeasureUnit.Gram, "ToStep", 100);
        var rules = TestPurchaseRules.Rules(policies: [row]);

        // Act
        var result = rules.PolicyFor(TestShoppingNeeds.IdOf("Ham"), MeasureUnit.Gram);

        // Assert
        result.Should().BeSameAs(row);
    }

    [Theory]
    [InlineData(MeasureUnit.Tablespoon)]
    [InlineData(MeasureUnit.Liter)]
    [InlineData(MeasureUnit.Teaspoon)]
    [InlineData(MeasureUnit.GlassCup)]
    public void PolicyFor_RowStatedInAnotherUnitOfTheVolumeFamily_IsReturned(MeasureUnit asked)
    {
        // Arrange
        var row = TestPurchaseRules.Policy("Water", MeasureUnit.Milliliter, "Ignore");
        var rules = TestPurchaseRules.Rules(policies: [row]);

        // Act
        var result = rules.PolicyFor(TestShoppingNeeds.IdOf("Water"), asked);

        // Assert
        result.Should().BeSameAs(row);
    }

    [Theory]
    [InlineData(MeasureUnit.Milligram)]
    [InlineData(MeasureUnit.Kilogram)]
    public void PolicyFor_RowStatedInAnotherUnitOfTheMassFamily_IsReturned(MeasureUnit asked)
    {
        // Arrange
        var row = TestPurchaseRules.Policy("Ham", MeasureUnit.Gram, "ToStep", 100);
        var rules = TestPurchaseRules.Rules(policies: [row]);

        // Act
        var result = rules.PolicyFor(TestShoppingNeeds.IdOf("Ham"), asked);

        // Assert
        result.Should().BeSameAs(row);
    }

    [Fact]
    public void PolicyFor_UnitOfAnotherFamily_ReturnsNull()
    {
        // Arrange
        var row = TestPurchaseRules.Policy("Ham", MeasureUnit.Gram, "ToStep", 100);
        var rules = TestPurchaseRules.Rules(policies: [row]);

        // Act
        var result = rules.PolicyFor(TestShoppingNeeds.IdOf("Ham"), MeasureUnit.Milliliter);

        // Assert
        result.Should().BeNull();
    }

    [Theory]
    [InlineData(MeasureUnit.Package)]
    [InlineData(MeasureUnit.Teaspoon)]
    [InlineData(MeasureUnit.Gram)]
    public void PolicyFor_UnitWithoutAFamily_NeedsTheExactUnit(MeasureUnit asked)
    {
        // Arrange
        var row = TestPurchaseRules.Policy("Eggs", MeasureUnit.Piece, "WholeUnits");
        var rules = TestPurchaseRules.Rules(policies: [row]);

        // Act
        var result = rules.PolicyFor(TestShoppingNeeds.IdOf("Eggs"), asked);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public void PolicyFor_OtherIngredient_ReturnsNull()
    {
        // Arrange
        var row = TestPurchaseRules.Policy("Ham", MeasureUnit.Gram, "ToStep", 100);
        var rules = TestPurchaseRules.Rules(policies: [row]);

        // Act
        var result = rules.PolicyFor(TestShoppingNeeds.IdOf("Cheese"), MeasureUnit.Gram);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public void PolicyFor_TwoIngredientsOnTheSameUnit_EachGetsItsOwnRow()
    {
        // Arrange
        var hamRow = TestPurchaseRules.Policy("Ham", MeasureUnit.Gram, "ToStep", 100);
        var chickenRow = TestPurchaseRules.Policy("Chicken", MeasureUnit.Gram, "WholeUnits");
        var rules = TestPurchaseRules.Rules(policies: [hamRow, chickenRow]);

        // Act
        var ham = rules.PolicyFor(TestShoppingNeeds.IdOf("Ham"), MeasureUnit.Gram);
        var chicken = rules.PolicyFor(TestShoppingNeeds.IdOf("Chicken"), MeasureUnit.Gram);

        // Assert
        ham.Should().BeSameAs(hamRow);
        chicken.Should().BeSameAs(chickenRow);
    }

    [Fact]
    public void PolicyFor_OneIngredientWithRowsOfTwoFamilies_ReturnsTheRowOfTheAskedFamily()
    {
        // Arrange
        var massRow = TestPurchaseRules.Policy("Butter", MeasureUnit.Gram, "ToStep", 100);
        var volumeRow = TestPurchaseRules.Policy("Butter", MeasureUnit.Tablespoon, "WholeUnits");
        var rules = TestPurchaseRules.Rules(policies: [massRow, volumeRow]);
        var butter = TestShoppingNeeds.IdOf("Butter");

        // Act
        var inKilograms = rules.PolicyFor(butter, MeasureUnit.Kilogram);
        var inLiters = rules.PolicyFor(butter, MeasureUnit.Liter);

        // Assert
        inKilograms.Should().BeSameAs(massRow);
        inLiters.Should().BeSameAs(volumeRow);
    }

    [Fact]
    public void PolicyFor_IgnoresConversionRows()
    {
        // Arrange
        var conversion = TestPurchaseRules.Ratio("Pasta", MeasureUnit.Gram, 500, MeasureUnit.Package, 1);
        var rules = TestPurchaseRules.Rules([conversion]);

        // Act
        var result = rules.PolicyFor(TestShoppingNeeds.IdOf("Pasta"), MeasureUnit.Gram);

        // Assert
        result.Should().BeNull();
    }

    [Theory]
    [MemberData(nameof(RowUnitAndAskedUnitTestData))]
    public void PolicyFor_ReturnsTheRowOnlyForTheUnitItselfOrItsFamily(MeasureUnit rowUnit, MeasureUnit askedUnit, bool expectsRow)
    {
        // Arrange
        var row = TestPurchaseRules.Policy("Salt", rowUnit, "WholeUnits");
        var rules = TestPurchaseRules.Rules(policies: [row]);

        // Act
        var result = rules.PolicyFor(TestShoppingNeeds.IdOf("Salt"), askedUnit);

        // Assert
        result.Should().Be(expectsRow ? row : null);
    }

    [Theory]
    [MemberData(nameof(AllUnitsTestData))]
    public void Empty_HasNoRows(MeasureUnit unit)
    {
        // Arrange
        var ingredientId = TestShoppingNeeds.IdOf("Bread");

        // Act
        var conversion = PurchaseRules.Empty.ConversionFor(ingredientId, unit);
        var policy = PurchaseRules.Empty.PolicyFor(ingredientId, unit);

        // Assert
        conversion.Should().BeNull();
        policy.Should().BeNull();
    }

    public static IEnumerable<object[]> AllUnitsTestData() =>
        Enum.GetValues<MeasureUnit>().Select(unit => new object[] { unit });

    public static IEnumerable<object[]> RowUnitAndAskedUnitTestData()
    {
        var units = Enum.GetValues<MeasureUnit>();

        foreach (var rowUnit in units)
        foreach (var askedUnit in units)
        {
            var expectsRow = rowUnit == askedUnit || UnitFamilies.AreSameFamily(rowUnit, askedUnit);

            yield return [rowUnit, askedUnit, expectsRow];
        }
    }

    private static MeasureUnit AnyOtherUnit(MeasureUnit unit) =>
        unit == MeasureUnit.Piece ? MeasureUnit.Package : MeasureUnit.Piece;
}
