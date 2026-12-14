using System.Globalization;
using AwesomeAssertions;
using MealPlanner.Domain.Ingredients;
using MealPlanner.Domain.Shopping;
using MealPlanner.Domain.Shopping.Conversion;
using MealPlanner.Domain.Shopping.Conversion.Conversions;
using MealPlanner.Domain.Shopping.Conversion.Policies;
using MealPlanner.Tests.Shared.Factories;

namespace MealPlanner.Domain.Tests.Shopping.Conversion;

public class PurchaseUnitConverterTests
{
    [Fact]
    public void Convert_RatioRoundsToTheNearestWholeTargetUnit()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules([TestPurchaseRules.Ratio("Bread", MeasureUnit.Slice1, 10, MeasureUnit.Piece, 1)]);

        // Act
        var lines = Lines(rules, TestPlannedItems.Item("Bread", MeasureUnit.Slice1, 13));

        // Assert
        lines.Should().Equal("Bread=1 Piece(13 Slice1)");
    }

    [Theory]
    [MemberData(nameof(RoundingToWholeUnitsTestData))]
    public void Ratio_RoundsHalfAwayFromZeroToAWholeUnit(decimal slices, decimal expected)
    {
        // Arrange
        var rules = TestPurchaseRules.Rules([TestPurchaseRules.Ratio("Bread", MeasureUnit.Slice1, 10, MeasureUnit.Piece, 1)]);

        // Act
        var items = ConvertedItems(rules, TestPlannedItems.Item("Bread", MeasureUnit.Slice1, slices));

        // Assert
        items.Should().ContainSingle().Which.Quantity.Should().Be(expected);
    }

    [Fact]
    public void Ratio_ExactMultiple_AddsNoUnit()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules([TestPurchaseRules.Ratio("Bread", MeasureUnit.Slice1, 10, MeasureUnit.Piece, 1)]);

        // Act
        var lines = Lines(rules, TestPlannedItems.Item("Bread", MeasureUnit.Slice1, 10));

        // Assert
        lines.Should().Equal("Bread=1 Piece(10 Slice1)");
    }

    [Fact]
    public void Ratio_SingleSlice_BuysOnePiece()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules([TestPurchaseRules.Ratio("Bread", MeasureUnit.Slice1, 10, MeasureUnit.Piece, 1)]);

        // Act
        var lines = Lines(rules, TestPlannedItems.Item("Bread", MeasureUnit.Slice1, 1));

        // Assert
        lines.Should().Equal("Bread=1 Piece(1 Slice1)");
    }

    [Fact]
    public void Ratio_FractionalQuantity_BuysAtLeastOnePiece()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules([TestPurchaseRules.Ratio("Bread", MeasureUnit.Slice1, 10, MeasureUnit.Piece, 1)]);

        // Act
        var lines = Lines(rules, TestPlannedItems.Item("Bread", MeasureUnit.Slice1, 4.5m));

        // Assert
        lines.Should().Equal("Bread=1 Piece(4.5 Slice1)");
    }

    [Fact]
    public void Ratio_PlusDirectTargetUnit_AreOneLine()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules([TestPurchaseRules.Ratio("Bread", MeasureUnit.Slice1, 10, MeasureUnit.Piece, 1)]);

        // Act
        var lines = Lines(rules,
            TestPlannedItems.Item("Bread", MeasureUnit.Piece, 1),
            TestPlannedItems.Item("Bread", MeasureUnit.Slice1, 13));

        // Assert
        lines.Should().Equal("Bread=2 Piece(1 Piece, 13 Slice1)");
    }

    [Fact]
    public void Ratio_PieceToPackage()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules([TestPurchaseRules.Ratio("Eggs", MeasureUnit.Piece, 10, MeasureUnit.Package, 1)]);

        // Act
        var lines = Lines(rules, TestPlannedItems.Item("Eggs", MeasureUnit.Piece, 16));

        // Assert
        lines.Should().Equal("Eggs=2 Package(16 Piece)");
    }

    [Fact]
    public void Ratio_GramRow_CoversKilograms()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules([TestPurchaseRules.Ratio("Pasta", MeasureUnit.Gram, 500, MeasureUnit.Package, 1)]);

        // Act
        var lines = Lines(rules, TestPlannedItems.Item("Pasta", MeasureUnit.Kilogram, 1));

        // Assert
        lines.Should().Equal("Pasta=2 Package(1 Kilogram)");
    }

    [Fact]
    public void Ratio_MilliliterRow_CoversSpoons()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules([TestPurchaseRules.Ratio("Wine", MeasureUnit.Milliliter, 750, MeasureUnit.Bottle, 1)]);

        // Act
        var lines = Lines(rules, TestPlannedItems.Item("Wine", MeasureUnit.Tablespoon, 3));

        // Assert
        lines.Should().Equal("Wine=1 Bottle(3 Tablespoon)");
    }

    [Fact]
    public void Ratio_MilliliterRow_CoversLiters()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules([TestPurchaseRules.Ratio("Wine", MeasureUnit.Milliliter, 750, MeasureUnit.Bottle, 1)]);

        // Act
        var lines = Lines(rules, TestPlannedItems.Item("Wine", MeasureUnit.Liter, 3));

        // Assert
        lines.Should().Equal("Wine=4 Bottle(3 Liter)");
    }

    [Fact]
    public void Ratio_SeveralSourceUnits_SumBeforeRounding()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules([
            TestPurchaseRules.Ratio("Butter", MeasureUnit.Gram, 200, MeasureUnit.Piece, 1),
            TestPurchaseRules.Ratio("Butter", MeasureUnit.Tablespoon, 10, MeasureUnit.Piece, 1)
        ]);

        // Act
        var lines = Lines(rules,
            TestPlannedItems.Item("Butter", MeasureUnit.Tablespoon, 7),
            TestPlannedItems.Item("Butter", MeasureUnit.Gram, 140));

        // Assert
        lines.Should().Equal("Butter=1 Piece(7 Tablespoon, 140 Gram)");
    }

    [Fact]
    public void Ratio_ThreePartsOfFiveSixths_GiveThree()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules([
            TestPurchaseRules.Ratio("Mix", MeasureUnit.Pinch, 6, MeasureUnit.Package, 5),
            TestPurchaseRules.Ratio("Mix", MeasureUnit.Slice1, 6, MeasureUnit.Package, 5),
            TestPurchaseRules.Ratio("Mix", MeasureUnit.Slice2, 6, MeasureUnit.Package, 5)
        ]);

        // Act
        var lines = Lines(rules,
            TestPlannedItems.Item("Mix", MeasureUnit.Pinch, 1),
            TestPlannedItems.Item("Mix", MeasureUnit.Slice1, 1),
            TestPlannedItems.Item("Mix", MeasureUnit.Slice2, 1));

        // Assert
        lines.Should().Equal("Mix=3 Package(1 Pinch, 1 Slice1, 1 Slice2)");
    }

    [Fact]
    public void Ratio_IntoMass_MergesWithDirectKilograms()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules([TestPurchaseRules.Ratio("Tomato", MeasureUnit.Piece, 1, MeasureUnit.Gram, 150)]);

        // Act
        var lines = Lines(rules,
            TestPlannedItems.Item("Tomato", MeasureUnit.Piece, 3),
            TestPlannedItems.Item("Tomato", MeasureUnit.Kilogram, 1));

        // Assert
        lines.Should().Equal("Tomato=1.45 Kilogram(1 Kilogram, 3 Piece)");
    }

    [Fact]
    public void Ratio_IntoMass_IsExact()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules([TestPurchaseRules.Ratio("Ham", MeasureUnit.Slice2, 1, MeasureUnit.Gram, 15)]);

        // Act
        var lines = Lines(rules, TestPlannedItems.Item("Ham", MeasureUnit.Slice2, 7));

        // Assert
        lines.Should().Equal("Ham=105 Gram(7 Slice2)");
    }

    [Fact]
    public void Ratio_IntoVolume_IsExact()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules([TestPurchaseRules.Ratio("Cream", MeasureUnit.Package, 1, MeasureUnit.Milliliter, 200)]);

        // Act
        var lines = Lines(rules, TestPlannedItems.Item("Cream", MeasureUnit.Package, 3));

        // Assert
        lines.Should().Equal("Cream=600 Milliliter(3 Package)");
    }

    [Fact]
    public void Ratio_IsRoundedPerTrip()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules([TestPurchaseRules.Ratio("Bread", MeasureUnit.Slice1, 10, MeasureUnit.Piece, 1)]);
        var trips = TestPlannedItems.Trips(TestDates.Dec(1),
            TestPlannedItems.Trip(TestDates.Dec(2), TestPlannedItems.Item("Bread", MeasureUnit.Slice1, 7)),
            TestPlannedItems.Trip(TestDates.Dec(5), TestPlannedItems.Item("Bread", MeasureUnit.Slice1, 7)));

        // Act
        var result = CreateSut().Convert(trips, rules);

        // Assert
        result.Trips.Select(trip => string.Join(";", trip.Items.Select(Describe)))
            .Should().Equal("Bread=1 Piece(7 Slice1)", "Bread=1 Piece(7 Slice1)");
    }

    [Theory]
    [MemberData(nameof(RoundingBeforeTheWholeUnitsTestData))]
    public void Rounding_BeforeTheWholeUnits_IsToSixDecimals(decimal quantity, decimal expected)
    {
        // Arrange
        var rules = TestPurchaseRules.Rules([TestPurchaseRules.Ratio("Bread", MeasureUnit.Slice1, 1, MeasureUnit.Piece, 1)]);

        // Act
        var items = ConvertedItems(rules, TestPlannedItems.Item("Bread", MeasureUnit.Slice1, quantity));

        // Assert
        items.Should().ContainSingle().Which.Quantity.Should().Be(expected);
    }

    [Fact]
    public void AnyAmount_GivesOnePackage()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules([TestPurchaseRules.AnyAmount("Salt", MeasureUnit.Pinch, MeasureUnit.Package)]);

        // Act
        var lines = Lines(rules, TestPlannedItems.Item("Salt", MeasureUnit.Pinch, 3));

        // Assert
        lines.Should().Equal("Salt=1 Package(3 Pinch)");
    }

    [Fact]
    public void AnyAmount_SeveralSourceUnits_GiveOne()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules([
            TestPurchaseRules.AnyAmount("Salt", MeasureUnit.Pinch, MeasureUnit.Package),
            TestPurchaseRules.AnyAmount("Salt", MeasureUnit.Teaspoon, MeasureUnit.Package)
        ]);

        // Act
        var lines = Lines(rules,
            TestPlannedItems.Item("Salt", MeasureUnit.Pinch, 3),
            TestPlannedItems.Item("Salt", MeasureUnit.Teaspoon, 1));

        // Assert
        lines.Should().Equal("Salt=1 Package(1 Teaspoon, 3 Pinch)");
    }

    [Fact]
    public void AnyAmount_RowInTablespoons_CoversMilliliters()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules([TestPurchaseRules.AnyAmount("Oil", MeasureUnit.Tablespoon, MeasureUnit.Bottle)]);

        // Act
        var lines = Lines(rules,
            TestPlannedItems.Item("Oil", MeasureUnit.Tablespoon, 3),
            TestPlannedItems.Item("Oil", MeasureUnit.Milliliter, 100));

        // Assert
        lines.Should().Equal("Oil=1 Bottle(3 Tablespoon, 100 Milliliter)");
    }

    [Fact]
    public void AnyAmount_WithLargerDirectQuantity_KeepsIt()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules([TestPurchaseRules.AnyAmount("Salt", MeasureUnit.Pinch, MeasureUnit.Package)]);

        // Act
        var lines = Lines(rules,
            TestPlannedItems.Item("Salt", MeasureUnit.Package, 2),
            TestPlannedItems.Item("Salt", MeasureUnit.Pinch, 3));

        // Assert
        lines.Should().Equal("Salt=2 Package(2 Package, 3 Pinch)");
    }

    [Fact]
    public void AnyAmount_WithDirectOnePackage_StaysOne()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules([TestPurchaseRules.AnyAmount("Salt", MeasureUnit.Pinch, MeasureUnit.Package)]);

        // Act
        var lines = Lines(rules,
            TestPlannedItems.Item("Salt", MeasureUnit.Package, 1),
            TestPlannedItems.Item("Salt", MeasureUnit.Pinch, 3));

        // Assert
        lines.Should().Equal("Salt=1 Package(1 Package, 3 Pinch)");
    }

    [Fact]
    public void UnitsWithoutARow_StayOnTheirOwnLine()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules([TestPurchaseRules.AnyAmount("Salt", MeasureUnit.Pinch, MeasureUnit.Package)]);

        // Act
        var lines = Lines(rules,
            TestPlannedItems.Item("Salt", MeasureUnit.Pinch, 3),
            TestPlannedItems.Item("Salt", MeasureUnit.Gram, 100));

        // Assert
        lines.Should().Equal("Salt=100 Gram", "Salt=1 Package(3 Pinch)");
    }

    [Fact]
    public void MassUnits_MergeIntoTheLargestUnitAtLeastOne()
    {
        // Arrange
        // Act
        var lines = Lines(PurchaseRules.Empty,
            TestPlannedItems.Item("Chicken", MeasureUnit.Gram, 500),
            TestPlannedItems.Item("Chicken", MeasureUnit.Kilogram, 1));

        // Assert
        lines.Should().Equal("Chicken=1.5 Kilogram(500 Gram, 1 Kilogram)");
    }

    [Fact]
    public void MassUnits_BelowOneOfTheLargest_UseTheSmaller()
    {
        // Arrange
        // Act
        var lines = Lines(PurchaseRules.Empty,
            TestPlannedItems.Item("Chicken", MeasureUnit.Gram, 200),
            TestPlannedItems.Item("Chicken", MeasureUnit.Kilogram, 0.1m));

        // Assert
        lines.Should().Equal("Chicken=300 Gram(200 Gram, 0.1 Kilogram)");
    }

    [Fact]
    public void MassUnits_ExactlyOneOfTheLarger_UseTheLarger()
    {
        // Arrange
        // Act
        var lines = Lines(PurchaseRules.Empty,
            TestPlannedItems.Item("Chicken", MeasureUnit.Gram, 500),
            TestPlannedItems.Item("Chicken", MeasureUnit.Kilogram, 0.5m));

        // Assert
        lines.Should().Equal("Chicken=1 Kilogram(500 Gram, 0.5 Kilogram)");
    }

    [Fact]
    public void MassUnits_AllBelowOne_UseTheSmallest()
    {
        // Arrange
        // Act
        var lines = Lines(PurchaseRules.Empty,
            TestPlannedItems.Item("Chicken", MeasureUnit.Gram, 0.5m),
            TestPlannedItems.Item("Chicken", MeasureUnit.Kilogram, 0.0001m));

        // Assert
        lines.Should().Equal("Chicken=0.6 Gram(0.5 Gram, 0.0001 Kilogram)");
    }

    [Fact]
    public void VolumeUnits_Merge()
    {
        // Arrange
        // Act
        var lines = Lines(PurchaseRules.Empty,
            TestPlannedItems.Item("Water", MeasureUnit.Milliliter, 500),
            TestPlannedItems.Item("Water", MeasureUnit.Liter, 1));

        // Assert
        lines.Should().Equal("Water=1.5 Liter(500 Milliliter, 1 Liter)");
    }

    [Fact]
    public void VolumeUnits_LargestByVolumeNotByEnumOrder()
    {
        // Arrange
        // Act
        var lines = Lines(PurchaseRules.Empty,
            TestPlannedItems.Item("Water", MeasureUnit.GlassCup, 1),
            TestPlannedItems.Item("Water", MeasureUnit.Tablespoon, 2));

        // Assert
        lines.Should().Equal("Water=1.12 GlassCup(1 GlassCup, 2 Tablespoon)");
    }

    [Fact]
    public void VolumeUnits_AllBelowOne_UseTheSmallestByVolumeNotByEnumOrder()
    {
        // Arrange
        // Act
        var lines = Lines(PurchaseRules.Empty,
            TestPlannedItems.Item("Soy", MeasureUnit.Tablespoon, 0.1m),
            TestPlannedItems.Item("Soy", MeasureUnit.Teaspoon, 0.2m));

        // Assert
        lines.Should().Equal("Soy=0.5 Teaspoon(0.1 Tablespoon, 0.2 Teaspoon)");
    }

    [Fact]
    public void SpoonUnits_Merge()
    {
        // Arrange
        // Act
        var lines = Lines(PurchaseRules.Empty,
            TestPlannedItems.Item("Soy", MeasureUnit.Tablespoon, 2),
            TestPlannedItems.Item("Soy", MeasureUnit.Teaspoon, 3));

        // Assert
        lines.Should().Equal("Soy=3 Tablespoon(2 Tablespoon, 3 Teaspoon)");
    }

    [Fact]
    public void SingleFamilyItem_IsUntouched()
    {
        // Arrange
        // Act
        var lines = Lines(PurchaseRules.Empty, TestPlannedItems.Item("Water", MeasureUnit.Milliliter, 1500));

        // Assert
        lines.Should().Equal("Water=1500 Milliliter");
    }

    [Fact]
    public void MassAndVolume_StayOnSeparateLines()
    {
        // Arrange
        // Act
        var lines = Lines(PurchaseRules.Empty,
            TestPlannedItems.Item("Oil", MeasureUnit.Gram, 100),
            TestPlannedItems.Item("Oil", MeasureUnit.Milliliter, 100));

        // Assert
        lines.Should().Equal("Oil=100 Gram", "Oil=100 Milliliter");
    }

    [Fact]
    public void ItemsWithoutRules_AreUntouched()
    {
        // Arrange
        // Act
        var lines = Lines(PurchaseRules.Empty,
            TestPlannedItems.Item("Rice", MeasureUnit.Piece, 2),
            TestPlannedItems.Item("Avocado", MeasureUnit.Piece, 0.5m));

        // Assert
        lines.Should().Equal("Avocado=0.5 Piece", "Rice=2 Piece");
    }

    [Theory]
    [MemberData(nameof(UnroundedQuantityTestData))]
    public void ItemsWithoutRules_KeepTheirExactQuantity(MeasureUnit unit, decimal quantity)
    {
        // Arrange
        // Act
        var items = ConvertedItems(PurchaseRules.Empty, TestPlannedItems.Item("Avocado", unit, quantity));

        // Assert
        var line = items.Should().ContainSingle().Subject;
        line.Quantity.Should().Be(quantity);
        line.ConvertedFrom.Should().BeEmpty();
    }

    [Fact]
    public void Rules_OfAnotherIngredient_DoNotApply()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules([TestPurchaseRules.Ratio("Bread", MeasureUnit.Slice1, 10, MeasureUnit.Piece, 1)]);

        // Act
        var lines = Lines(rules, TestPlannedItems.Item("Cake", MeasureUnit.Slice1, 13));

        // Assert
        lines.Should().Equal("Cake=13 Slice1");
    }

    [Fact]
    public void Ingredients_AreConvertedIndependently()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules([
            TestPurchaseRules.AnyAmount("Salt", MeasureUnit.Pinch, MeasureUnit.Package),
            TestPurchaseRules.AnyAmount("Pepper", MeasureUnit.Pinch, MeasureUnit.Package)
        ]);

        // Act
        var lines = Lines(rules,
            TestPlannedItems.Item("Salt", MeasureUnit.Pinch, 3),
            TestPlannedItems.Item("Pepper", MeasureUnit.Pinch, 2));

        // Assert
        lines.Should().Equal("Pepper=1 Package(2 Pinch)", "Salt=1 Package(3 Pinch)");
    }

    [Fact]
    public void MassUnitsOfTwoIngredients_DoNotMerge()
    {
        // Arrange
        // Act
        var lines = Lines(PurchaseRules.Empty,
            TestPlannedItems.Item("Chicken", MeasureUnit.Gram, 500),
            TestPlannedItems.Item("Rice", MeasureUnit.Kilogram, 1));

        // Assert
        lines.Should().Equal("Chicken=500 Gram", "Rice=1 Kilogram");
    }

    [Fact]
    public void ToStep_RoundsToTheNearestStepInThePolicyUnit()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules(
            [TestPurchaseRules.Ratio("Ham", MeasureUnit.Slice2, 1, MeasureUnit.Gram, 15)],
            [TestPurchaseRules.Policy("Ham", MeasureUnit.Gram, PurchaseKinds.ToStep, 100)]);

        // Act
        var lines = Lines(rules,
            TestPlannedItems.Item("Ham", MeasureUnit.Slice2, 7),
            TestPlannedItems.Item("Ham", MeasureUnit.Gram, 100));

        // Assert
        lines.Should().Equal("Ham=200 Gram(100 Gram, 7 Slice2)");
    }

    [Fact]
    public void ToStep_OnADirectLine_ShowsOrigin()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules(policies: [TestPurchaseRules.Policy("Ham", MeasureUnit.Gram, PurchaseKinds.ToStep, 100)]);

        // Act
        var lines = Lines(rules, TestPlannedItems.Item("Ham", MeasureUnit.Gram, 105));

        // Assert
        lines.Should().Equal("Ham=100 Gram(105 Gram)");
    }

    [Fact]
    public void ToStep_DirectLineAlreadyOnAStep_HasNoOrigin()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules(policies: [TestPurchaseRules.Policy("Ham", MeasureUnit.Gram, PurchaseKinds.ToStep, 100)]);

        // Act
        var lines = Lines(rules, TestPlannedItems.Item("Ham", MeasureUnit.Gram, 100));

        // Assert
        lines.Should().Equal("Ham=100 Gram");
    }

    [Fact]
    public void ToStep_PolicyUnitDecidesTheUnitOfTheLine()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules(policies: [TestPurchaseRules.Policy("Ham", MeasureUnit.Gram, PurchaseKinds.ToStep, 100)]);

        // Act
        var lines = Lines(rules, TestPlannedItems.Item("Ham", MeasureUnit.Kilogram, 1.2m));

        // Assert
        lines.Should().Equal("Ham=1200 Gram(1.2 Kilogram)");
    }

    [Fact]
    public void ToStep_StepIsAppliedInThePolicyUnit()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules(policies: [TestPurchaseRules.Policy("Ham", MeasureUnit.Gram, PurchaseKinds.ToStep, 100)]);

        // Act
        var lines = Lines(rules, TestPlannedItems.Item("Ham", MeasureUnit.Kilogram, 1.05m));

        // Assert
        lines.Should().Equal("Ham=1100 Gram(1.05 Kilogram)");
    }

    [Fact]
    public void ToStep_OnAUnitWithoutAFamily_RoundsToTheNearestStep()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules(policies: [TestPurchaseRules.Policy("Eggs", MeasureUnit.Piece, PurchaseKinds.ToStep, 6)]);

        // Act
        var lines = Lines(rules, TestPlannedItems.Item("Eggs", MeasureUnit.Piece, 7));

        // Assert
        lines.Should().Equal("Eggs=6 Piece(7 Piece)");
    }

    [Theory]
    [MemberData(nameof(RoundingBeforeTheStepTestData))]
    public void ToStep_RoundsToSixDecimalsBeforeTheStep(decimal quantity, decimal expected)
    {
        // Arrange
        var rules = TestPurchaseRules.Rules(policies: [TestPurchaseRules.Policy("Ham", MeasureUnit.Gram, PurchaseKinds.ToStep, 100)]);

        // Act
        var items = ConvertedItems(rules, TestPlannedItems.Item("Ham", MeasureUnit.Gram, quantity));

        // Assert
        items.Should().ContainSingle().Which.Quantity.Should().Be(expected);
    }

    [Fact]
    public void Policy_OfAnotherIngredient_DoesNotApply()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules(policies: [TestPurchaseRules.Policy("Ham", MeasureUnit.Gram, PurchaseKinds.ToStep, 100)]);

        // Act
        var lines = Lines(rules, TestPlannedItems.Item("Beef", MeasureUnit.Gram, 105));

        // Assert
        lines.Should().Equal("Beef=105 Gram");
    }

    [Fact]
    public void WholeUnitsRow_OnAMassLine_RoundsToTheNearestWholeUnit()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules(policies: [TestPurchaseRules.Policy("Chicken", MeasureUnit.Kilogram, PurchaseKinds.WholeUnits)]);

        // Act
        var lines = Lines(rules, TestPlannedItems.Item("Chicken", MeasureUnit.Kilogram, 1.6m));

        // Assert
        lines.Should().Equal("Chicken=2 Kilogram(1.6 Kilogram)");
    }

    [Fact]
    public void WholeUnitsRow_InAnotherUnitOfTheFamily_AppliesToTheLine()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules(policies: [TestPurchaseRules.Policy("Chicken", MeasureUnit.Kilogram, PurchaseKinds.WholeUnits)]);

        // Act
        var lines = Lines(rules, TestPlannedItems.Item("Chicken", MeasureUnit.Gram, 1600));

        // Assert
        lines.Should().Equal("Chicken=2 Kilogram(1600 Gram)");
    }

    [Fact]
    public void WholeUnitsRow_OnAConvertedMassLine_RoundsInThePolicyUnit()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules(
            [TestPurchaseRules.Ratio("Tomato", MeasureUnit.Piece, 1, MeasureUnit.Gram, 150)],
            [TestPurchaseRules.Policy("Tomato", MeasureUnit.Kilogram, PurchaseKinds.WholeUnits)]);

        // Act
        var lines = Lines(rules, TestPlannedItems.Item("Tomato", MeasureUnit.Piece, 11));

        // Assert
        lines.Should().Equal("Tomato=2 Kilogram(11 Piece)");
    }

    [Fact]
    public void WholeUnitsRow_OnADirectLine_RoundsToAWholeUnit()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules(policies: [TestPurchaseRules.Policy("Avocado", MeasureUnit.Piece, PurchaseKinds.WholeUnits)]);

        // Act
        var lines = Lines(rules, TestPlannedItems.Item("Avocado", MeasureUnit.Piece, 2.5m));

        // Assert
        lines.Should().Equal("Avocado=3 Piece(2.5 Piece)");
    }

    [Fact]
    public void Ignore_RemovesTheLine()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules(policies: [TestPurchaseRules.Policy("Water", MeasureUnit.Milliliter, PurchaseKinds.Ignore)]);

        // Act
        var lines = Lines(rules,
            TestPlannedItems.Item("Water", MeasureUnit.Milliliter, 500),
            TestPlannedItems.Item("Rice", MeasureUnit.Piece, 1));

        // Assert
        lines.Should().Equal("Rice=1 Piece");
    }

    [Fact]
    public void Ignore_CoversTheWholeFamily()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules(policies: [TestPurchaseRules.Policy("Water", MeasureUnit.Milliliter, PurchaseKinds.Ignore)]);

        // Act
        var lines = Lines(rules,
            TestPlannedItems.Item("Water", MeasureUnit.Liter, 1),
            TestPlannedItems.Item("Water", MeasureUnit.Milliliter, 500));

        // Assert
        lines.Should().BeEmpty();
    }

    [Fact]
    public void Ignore_OnAConvertedLine_RemovesIt()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules(
            [TestPurchaseRules.Ratio("Bread", MeasureUnit.Slice1, 10, MeasureUnit.Piece, 1)],
            [TestPurchaseRules.Policy("Bread", MeasureUnit.Piece, PurchaseKinds.Ignore)]);

        // Act
        var lines = Lines(rules,
            TestPlannedItems.Item("Bread", MeasureUnit.Slice1, 13),
            TestPlannedItems.Item("Rice", MeasureUnit.Piece, 1));

        // Assert
        lines.Should().Equal("Rice=1 Piece");
    }

    [Fact]
    public void Ignore_RemovesATripWithNoLinesLeft()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules(policies: [TestPurchaseRules.Policy("Water", MeasureUnit.Milliliter, PurchaseKinds.Ignore)]);
        var start = TestDates.Dec(1);
        var trips = TestPlannedItems.Trips(start,
            TestPlannedItems.Trip(TestDates.Dec(2), TestPlannedItems.Item("Water", MeasureUnit.Milliliter, 500)));

        // Act
        var result = CreateSut().Convert(trips, rules);

        // Assert
        result.Trips.Should().BeEmpty();
        result.StartDate.Should().Be(start);
    }

    [Fact]
    public void Ignore_KeepsTheOtherTripsAndTheirDates()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules(policies: [TestPurchaseRules.Policy("Water", MeasureUnit.Milliliter, PurchaseKinds.Ignore)]);
        var trips = TestPlannedItems.Trips(TestDates.Dec(1),
            TestPlannedItems.Trip(TestDates.Dec(2), TestPlannedItems.Item("Water", MeasureUnit.Milliliter, 500)),
            TestPlannedItems.Trip(TestDates.Dec(5), TestPlannedItems.Item("Rice", MeasureUnit.Piece, 1)));

        // Act
        var result = CreateSut().Convert(trips, rules);

        // Assert
        result.Trips.Select(trip => trip.Date).Should().Equal(TestDates.Dec(5));
    }

    [Fact]
    public void UnknownConversionKind_PassesThrough()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules([
            TestPurchaseRules.Conversion("Bread", MeasureUnit.Slice1, MeasureUnit.Piece, "Bogus", 10, 1)
        ]);

        // Act
        var lines = Lines(rules, TestPlannedItems.Item("Bread", MeasureUnit.Slice1, 13));

        // Assert
        lines.Should().Equal("Bread=13 Slice1");
    }

    [Fact]
    public void UnknownConversionKind_DoesNotAffectOtherParts()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules([
            TestPurchaseRules.Conversion("Butter", MeasureUnit.Gram, MeasureUnit.Piece, "Bogus", 200, 1),
            TestPurchaseRules.Ratio("Butter", MeasureUnit.Tablespoon, 40, MeasureUnit.Piece, 3)
        ]);

        // Act
        var lines = Lines(rules,
            TestPlannedItems.Item("Butter", MeasureUnit.Gram, 100),
            TestPlannedItems.Item("Butter", MeasureUnit.Tablespoon, 3));

        // Assert
        lines.Should().Equal("Butter=100 Gram", "Butter=1 Piece(3 Tablespoon)");
    }

    [Fact]
    public void UnknownPolicyKind_FallsBackToTheDefault()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules(
            [TestPurchaseRules.Ratio("Bread", MeasureUnit.Slice1, 10, MeasureUnit.Piece, 1)],
            [TestPurchaseRules.Policy("Bread", MeasureUnit.Piece, "Bogus")]);

        // Act
        var lines = Lines(rules, TestPlannedItems.Item("Bread", MeasureUnit.Slice1, 13));

        // Assert
        lines.Should().Equal("Bread=1 Piece(13 Slice1)");
    }

    [Fact]
    public void Convert_UsesOnlyTheGivenConversionKinds()
    {
        // Arrange
        var sut = new PurchaseUnitConverter([], PurchaseKinds.Policies);
        var rules = TestPurchaseRules.Rules([TestPurchaseRules.Ratio("Bread", MeasureUnit.Slice1, 10, MeasureUnit.Piece, 1)]);

        // Act
        var lines = Lines(sut, rules, TestPlannedItems.Item("Bread", MeasureUnit.Slice1, 13));

        // Assert
        lines.Should().Equal("Bread=13 Slice1");
    }

    [Fact]
    public void Convert_UsesOnlyTheGivenPolicyKinds()
    {
        // Arrange
        var sut = new PurchaseUnitConverter(PurchaseKinds.Conversions, [new WholeUnitsPolicy()]);
        var rules = TestPurchaseRules.Rules(
            [TestPurchaseRules.Ratio("Bread", MeasureUnit.Slice1, 10, MeasureUnit.Piece, 1)],
            [TestPurchaseRules.Policy("Bread", MeasureUnit.Piece, PurchaseKinds.ToStep, 6)]);

        // Act
        var lines = Lines(sut, rules, TestPlannedItems.Item("Bread", MeasureUnit.Slice1, 13));

        // Assert
        lines.Should().Equal("Bread=1 Piece(13 Slice1)");
    }

    [Fact]
    public void Convert_KeepsTripDatesAndStartDate()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules([TestPurchaseRules.Ratio("Bread", MeasureUnit.Slice1, 10, MeasureUnit.Piece, 1)]);
        var start = TestDates.Dec(1);
        var trips = TestPlannedItems.Trips(start,
            TestPlannedItems.Trip(TestDates.Dec(2), TestPlannedItems.Item("Bread", MeasureUnit.Slice1, 4)),
            TestPlannedItems.Trip(TestDates.Dec(5), TestPlannedItems.Item("Rice", MeasureUnit.Piece, 2)));

        // Act
        var result = CreateSut().Convert(trips, rules);

        // Assert
        result.StartDate.Should().Be(start);
        result.Trips.Select(trip => trip.Date).Should().Equal(TestDates.Dec(2), TestDates.Dec(5));
    }

    [Fact]
    public void Convert_NoTrips_ReturnsNoTripsAndKeepsTheStartDate()
    {
        // Arrange
        var start = TestDates.Dec(1);
        var trips = TestPlannedItems.Trips(start);

        // Act
        var result = CreateSut().Convert(trips, PurchaseRules.Empty);

        // Assert
        result.Trips.Should().BeEmpty();
        result.StartDate.Should().Be(start);
    }

    [Fact]
    public void Convert_ConvertedLine_KeepsTheIngredientIdAndName()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules([TestPurchaseRules.Ratio("Bread", MeasureUnit.Slice1, 10, MeasureUnit.Piece, 1)]);

        // Act
        var items = ConvertedItems(rules, TestPlannedItems.Item("Bread", MeasureUnit.Slice1, 13));

        // Assert
        var line = items.Should().ContainSingle().Subject;
        line.IngredientId.Should().Be(TestShoppingNeeds.IdOf("Bread"));
        line.IngredientName.Should().Be("Bread");
    }

    [Theory]
    [InlineData(true, false, true)]
    [InlineData(false, true, true)]
    [InlineData(true, true, true)]
    [InlineData(false, false, false)]
    public void ShelfLifeWarning_IsTheOrOfTheParts(bool slicesWarn, bool piecesWarn, bool expected)
    {
        // Arrange
        var rules = TestPurchaseRules.Rules([TestPurchaseRules.Ratio("Bread", MeasureUnit.Slice1, 10, MeasureUnit.Piece, 1)]);

        // Act
        var items = ConvertedItems(rules,
            TestPlannedItems.Item("Bread", MeasureUnit.Slice1, 13, slicesWarn),
            TestPlannedItems.Item("Bread", MeasureUnit.Piece, 1, piecesWarn));

        // Assert
        items.Should().ContainSingle().Which.ShelfLifeWarning.Should().Be(expected);
    }

    [Fact]
    public void ShelfLifeWarning_OfAnUntouchedItem_IsKept()
    {
        // Arrange
        // Act
        var items = ConvertedItems(PurchaseRules.Empty, TestPlannedItems.Item("Rice", MeasureUnit.Piece, 2, true));

        // Assert
        items.Should().ContainSingle().Which.ShelfLifeWarning.Should().BeTrue();
    }

    [Fact]
    public void Lines_AreOrderedByNameThenUnit()
    {
        // Arrange
        var rules = TestPurchaseRules.Rules([TestPurchaseRules.Ratio("Bread", MeasureUnit.Slice1, 10, MeasureUnit.Piece, 1)]);

        // Act
        var lines = Lines(rules,
            TestPlannedItems.Item("Rice", MeasureUnit.Piece, 2),
            TestPlannedItems.Item("Apple", MeasureUnit.Piece, 1),
            TestPlannedItems.Item("Bread", MeasureUnit.Slice1, 13));

        // Assert
        lines.Should().Equal("Apple=1 Piece", "Bread=1 Piece(13 Slice1)", "Rice=2 Piece");
    }

    [Fact]
    public void Lines_AreOrderedByNameIgnoringCase()
    {
        // Arrange
        // Act
        var lines = Lines(PurchaseRules.Empty,
            TestPlannedItems.Item("cherry", MeasureUnit.Piece, 1),
            TestPlannedItems.Item("apple", MeasureUnit.Piece, 1),
            TestPlannedItems.Item("Banana", MeasureUnit.Piece, 1));

        // Assert
        lines.Should().Equal("apple=1 Piece", "Banana=1 Piece", "cherry=1 Piece");
    }

    public static IEnumerable<object[]> RoundingToWholeUnitsTestData()
    {
        yield return [1m, 1m];
        yield return [4m, 1m];
        yield return [5m, 1m];
        yield return [6m, 1m];
        yield return [14m, 1m];
        yield return [15m, 2m];
        yield return [16m, 2m];
        yield return [24m, 2m];
        yield return [25m, 3m];
        yield return [26m, 3m];
        yield return [34m, 3m];
        yield return [35m, 4m];
    }

    public static IEnumerable<object[]> RoundingBeforeTheWholeUnitsTestData()
    {
        yield return [1.4999994m, 1m];
        yield return [1.4999995m, 2m];
        yield return [1.4999996m, 2m];
        yield return [1.499999m, 1m];
        yield return [2.4999994m, 2m];
        yield return [2.4999995m, 3m];
    }

    public static IEnumerable<object[]> RoundingBeforeTheStepTestData()
    {
        yield return [149.9999994m, 100m];
        yield return [149.9999995m, 200m];
        yield return [149.9999996m, 200m];
        yield return [149.999999m, 100m];
        yield return [249.9999995m, 300m];
    }

    public static IEnumerable<object[]> UnroundedQuantityTestData()
    {
        yield return [MeasureUnit.Piece, 0.1234567m];
        yield return [MeasureUnit.Gram, 0.1234567m];
    }

    private static IConvertToPurchaseUnits CreateSut() =>
        new PurchaseUnitConverter(PurchaseKinds.Conversions, PurchaseKinds.Policies);

    private static IReadOnlyList<PlannedItem> ConvertedItems(IConvertToPurchaseUnits sut, PurchaseRules rules,
        params PlannedItem[] items)
    {
        var trips = TestPlannedItems.Trips(TestDates.Dec(1), TestPlannedItems.Trip(TestDates.Dec(2), items));

        return [.. sut.Convert(trips, rules).Trips.SelectMany(trip => trip.Items)];
    }

    private static IReadOnlyList<PlannedItem> ConvertedItems(PurchaseRules rules, params PlannedItem[] items) =>
        ConvertedItems(CreateSut(), rules, items);

    private static List<string> Lines(IConvertToPurchaseUnits sut, PurchaseRules rules, params PlannedItem[] items) =>
        [.. ConvertedItems(sut, rules, items).Select(Describe)];

    private static List<string> Lines(PurchaseRules rules, params PlannedItem[] items) =>
        Lines(CreateSut(), rules, items);

    private static string Describe(PlannedItem item)
    {
        var line = $"{item.IngredientName}={Format(item.Quantity)} {item.Unit}";
        if (item.ConvertedFrom.Count == 0)
        {
            return line;
        }

        var parts = string.Join(", ", item.ConvertedFrom.Select(part => $"{Format(part.Quantity)} {part.Unit}"));

        return $"{line}({parts})";
    }

    private static string Format(decimal value) => value.ToString("0.######", CultureInfo.InvariantCulture);
}
