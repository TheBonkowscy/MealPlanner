using AwesomeAssertions;
using MealPlanner.Domain.Ingredients;
using MealPlanner.Domain.Shopping.Conversion;

namespace MealPlanner.Domain.Tests.Shopping.Conversion;

public class UnitFamiliesTests
{
    private const decimal Tolerance = 0.000001m;
    private const MeasureUnit UndefinedUnit = (MeasureUnit)999;

    private static readonly MeasureUnit[] MassUnits =
        [MeasureUnit.Milligram, MeasureUnit.Gram, MeasureUnit.Kilogram];

    private static readonly MeasureUnit[] VolumeUnits =
        [MeasureUnit.Milliliter, MeasureUnit.Liter, MeasureUnit.Teaspoon, MeasureUnit.Tablespoon, MeasureUnit.GlassCup];

    private static readonly MeasureUnit[] UnitsWithoutFamily =
    [
        MeasureUnit.Piece, MeasureUnit.Package, MeasureUnit.Can, MeasureUnit.Bottle,
        MeasureUnit.Pinch, MeasureUnit.Slice1, MeasureUnit.Slice2
    ];

    private static readonly MeasureUnit[][] Families = [MassUnits, VolumeUnits];

    [Theory]
    [MemberData(nameof(FamilyOfTestData))]
    public void FamilyOf_ReturnsTheFamily(MeasureUnit unit, UnitFamily? expected)
    {
        // Act
        var result = UnitFamilies.FamilyOf(unit);

        // Assert
        result.Should().Be(expected);
    }

    public static IEnumerable<object?[]> FamilyOfTestData()
    {
        yield return [MeasureUnit.Milligram, UnitFamily.Mass];
        yield return [MeasureUnit.Gram, UnitFamily.Mass];
        yield return [MeasureUnit.Kilogram, UnitFamily.Mass];
        yield return [MeasureUnit.Milliliter, UnitFamily.Volume];
        yield return [MeasureUnit.Liter, UnitFamily.Volume];
        yield return [MeasureUnit.Teaspoon, UnitFamily.Volume];
        yield return [MeasureUnit.Tablespoon, UnitFamily.Volume];
        yield return [MeasureUnit.GlassCup, UnitFamily.Volume];
        yield return [MeasureUnit.Piece, null];
        yield return [MeasureUnit.Package, null];
        yield return [MeasureUnit.Can, null];
        yield return [MeasureUnit.Bottle, null];
        yield return [MeasureUnit.Pinch, null];
        yield return [MeasureUnit.Slice1, null];
        yield return [MeasureUnit.Slice2, null];
    }

    [Fact]
    public void FamilyOf_EveryUnitWithoutAFamily_IsListedExplicitly()
    {
        // Act
        var withoutFamily = Enum.GetValues<MeasureUnit>().Where(unit => UnitFamilies.FamilyOf(unit) is null);

        // Assert
        withoutFamily.Should().BeEquivalentTo(UnitsWithoutFamily);
    }

    [Fact]
    public void FamilyOf_UndefinedUnit_ReturnsNull()
    {
        // Act
        var result = UnitFamilies.FamilyOf(UndefinedUnit);

        // Assert
        result.Should().BeNull();
    }

    [Theory]
    [MemberData(nameof(TryConvertWithinFamilyTestData))]
    public void TryConvert_BetweenUnitsOfOneFamily(decimal quantity, MeasureUnit from, MeasureUnit to, decimal expected)
    {
        // Act
        var result = UnitFamilies.TryConvert(quantity, from, to, out var convertedValue);

        // Assert
        result.Should().BeTrue();
        convertedValue.Should().Be(expected);
    }

    public static IEnumerable<object[]> TryConvertWithinFamilyTestData()
    {
        yield return [1m, MeasureUnit.Kilogram, MeasureUnit.Gram, 1000m];
        yield return [500m, MeasureUnit.Gram, MeasureUnit.Kilogram, 0.5m];
        yield return [1000m, MeasureUnit.Milligram, MeasureUnit.Gram, 1m];
        yield return [1m, MeasureUnit.Liter, MeasureUnit.Milliliter, 1000m];
        yield return [1m, MeasureUnit.Tablespoon, MeasureUnit.Teaspoon, 3m];
        yield return [3m, MeasureUnit.Tablespoon, MeasureUnit.Milliliter, 45m];
        yield return [2m, MeasureUnit.Teaspoon, MeasureUnit.Milliliter, 10m];
        yield return [1m, MeasureUnit.GlassCup, MeasureUnit.Milliliter, 250m];
        yield return [250m, MeasureUnit.Milliliter, MeasureUnit.GlassCup, 1m];
        yield return [1000m, MeasureUnit.Milliliter, MeasureUnit.Liter, 1m];
        yield return [1m, MeasureUnit.Liter, MeasureUnit.GlassCup, 4m];
        yield return [4m, MeasureUnit.GlassCup, MeasureUnit.Liter, 1m];
        yield return [3m, MeasureUnit.Teaspoon, MeasureUnit.Tablespoon, 1m];
        yield return [15m, MeasureUnit.Milliliter, MeasureUnit.Tablespoon, 1m];
        yield return [5m, MeasureUnit.Milliliter, MeasureUnit.Teaspoon, 1m];
        yield return [1m, MeasureUnit.Tablespoon, MeasureUnit.Liter, 0.015m];
        yield return [1m, MeasureUnit.Gram, MeasureUnit.Milligram, 1000m];
        yield return [1m, MeasureUnit.Kilogram, MeasureUnit.Milligram, 1000000m];
        yield return [1000000m, MeasureUnit.Milligram, MeasureUnit.Kilogram, 1m];
        yield return [1m, MeasureUnit.Liter, MeasureUnit.Teaspoon, 200m];
        yield return [3m, MeasureUnit.Liter, MeasureUnit.Tablespoon, 200m];
        yield return [200m, MeasureUnit.Teaspoon, MeasureUnit.Liter, 1m];
        yield return [50m, MeasureUnit.Teaspoon, MeasureUnit.GlassCup, 1m];
        yield return [50m, MeasureUnit.Tablespoon, MeasureUnit.GlassCup, 3m];
        yield return [1m, MeasureUnit.GlassCup, MeasureUnit.Teaspoon, 50m];
        yield return [3m, MeasureUnit.GlassCup, MeasureUnit.Tablespoon, 50m];
        yield return [0m, MeasureUnit.Kilogram, MeasureUnit.Gram, 0m];
        yield return [0m, MeasureUnit.Tablespoon, MeasureUnit.GlassCup, 0m];
        yield return [0.5m, MeasureUnit.Kilogram, MeasureUnit.Gram, 500m];
        yield return [0.25m, MeasureUnit.Liter, MeasureUnit.GlassCup, 1m];
        yield return [2.5m, MeasureUnit.Tablespoon, MeasureUnit.Teaspoon, 7.5m];
        yield return [4.5m, MeasureUnit.Gram, MeasureUnit.Kilogram, 0.0045m];
        yield return [0.001m, MeasureUnit.Gram, MeasureUnit.Milligram, 1m];
        yield return [1m, MeasureUnit.Milligram, MeasureUnit.Kilogram, 0.000001m];
        yield return [1m, MeasureUnit.Teaspoon, MeasureUnit.Liter, 0.005m];
        yield return [1000000m, MeasureUnit.Kilogram, MeasureUnit.Milligram, 1000000000000m];
    }

    [Theory]
    [MemberData(nameof(TryConvertInexactTestData))]
    public void TryConvert_ToAnInexactResult_IsWithinTolerance(decimal quantity, MeasureUnit from, MeasureUnit to, decimal expected)
    {
        // Act
        var result = UnitFamilies.TryConvert(quantity, from, to, out var convertedValue);

        // Assert
        result.Should().BeTrue();
        convertedValue.Should().BeApproximately(expected, Tolerance);
    }

    public static IEnumerable<object[]> TryConvertInexactTestData()
    {
        yield return [1m, MeasureUnit.Teaspoon, MeasureUnit.Tablespoon, 1m / 3m];
        yield return [1m, MeasureUnit.GlassCup, MeasureUnit.Tablespoon, 250m / 15m];
        yield return [1m, MeasureUnit.Milliliter, MeasureUnit.Tablespoon, 1m / 15m];
        yield return [1m, MeasureUnit.Liter, MeasureUnit.Tablespoon, 1000m / 15m];
    }

    [Theory]
    [MemberData(nameof(DistinctUnitsOfOneFamilyTestData))]
    public void TryConvert_BetweenDifferentUnitsOfOneFamily_ChangesTheValue(MeasureUnit source, MeasureUnit target)
    {
        // Act
        var result = UnitFamilies.TryConvert(7m, source, target, out var convertedValue);

        // Assert
        result.Should().BeTrue();
        convertedValue.Should().NotBe(7m);
    }

    public static IEnumerable<object[]> DistinctUnitsOfOneFamilyTestData()
    {
        foreach (var family in Families)
        foreach (var source in family)
        foreach (var target in family)
        {
            if (source != target)
            {
                yield return [source, target];
            }
        }
    }

    [Theory]
    [MemberData(nameof(UnitTriplesOfOneFamilyTestData))]
    public void TryConvert_ThroughAMiddleUnit_MatchesTheDirectConversion(MeasureUnit first, MeasureUnit middle, MeasureUnit last)
    {
        // Arrange
        const decimal quantity = 12.5m;

        // Act
        UnitFamilies.TryConvert(quantity, first, last, out var direct);
        UnitFamilies.TryConvert(quantity, first, middle, out var inMiddleUnit);
        UnitFamilies.TryConvert(inMiddleUnit, middle, last, out var viaMiddleUnit);

        // Assert
        viaMiddleUnit.Should().BeApproximately(direct, Tolerance);
    }

    public static IEnumerable<object[]> UnitTriplesOfOneFamilyTestData()
    {
        foreach (var family in Families)
        foreach (var first in family)
        foreach (var middle in family)
        foreach (var last in family)
        {
            yield return [first, middle, last];
        }
    }

    [Theory]
    [MemberData(nameof(TryConvertSameUnitTestData))]
    public void TryConvert_SameUnit_ReturnsTheQuantity(decimal quantity, MeasureUnit unit, decimal expected)
    {
        // Act
        var result = UnitFamilies.TryConvert(quantity, unit, unit, out var convertedValue);

        // Assert
        result.Should().BeTrue();
        convertedValue.Should().Be(expected);
    }

    public static IEnumerable<object[]> TryConvertSameUnitTestData()
    {
        foreach (var unit in Enum.GetValues<MeasureUnit>())
        {
            yield return [4.5m, unit, 4.5m];
        }
    }

    [Fact]
    public void TryConvert_BetweenFamilies_ReturnsFalse()
    {
        // Act
        var result = UnitFamilies.TryConvert(1m, MeasureUnit.Gram, MeasureUnit.Milliliter, out _);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void TryConvert_FromAUnitWithoutAFamily_ReturnsFalse()
    {
        // Act
        var result = UnitFamilies.TryConvert(1m, MeasureUnit.Piece, MeasureUnit.Gram, out _);

        // Assert
        result.Should().BeFalse();
    }

    [Theory]
    [MemberData(nameof(UnitsOfDifferentFamiliesTestData))]
    public void TryConvert_BetweenUnitsNotOfOneFamily_ReturnsFalseAndZero(MeasureUnit source, MeasureUnit target)
    {
        // Act
        var result = UnitFamilies.TryConvert(1m, source, target, out var convertedValue);

        // Assert
        result.Should().BeFalse();
        convertedValue.Should().Be(0m);
    }

    public static IEnumerable<object[]> UnitsOfDifferentFamiliesTestData()
    {
        var units = Enum.GetValues<MeasureUnit>();

        foreach (var source in units)
        foreach (var target in units)
        {
            var inOneFamily = Families.Any(family => family.Contains(source) && family.Contains(target));

            if (source != target && !inOneFamily)
            {
                yield return [source, target];
            }
        }
    }

    [Theory]
    [InlineData(UndefinedUnit, MeasureUnit.Gram)]
    [InlineData(MeasureUnit.Gram, UndefinedUnit)]
    public void TryConvert_WithAnUndefinedUnit_ReturnsFalse(MeasureUnit source, MeasureUnit target)
    {
        // Act
        var result = UnitFamilies.TryConvert(1m, source, target, out _);

        // Assert
        result.Should().BeFalse();
    }

    [Theory]
    [MemberData(nameof(AreSameFamilyTestData))]
    public void AreSameFamily_ReturnsTrueOnlyWhenBothBelongToOneFamily(MeasureUnit source, MeasureUnit target, bool expected)
    {
        // Act
        var result = UnitFamilies.AreSameFamily(source, target);

        // Assert
        result.Should().Be(expected);
    }

    public static IEnumerable<object[]> AreSameFamilyTestData()
    {
        yield return [MeasureUnit.Gram, MeasureUnit.Kilogram, true];
        yield return [MeasureUnit.Kilogram, MeasureUnit.Gram, true];
        yield return [MeasureUnit.Gram, MeasureUnit.Gram, true];
        yield return [MeasureUnit.Tablespoon, MeasureUnit.Milliliter, true];
        yield return [MeasureUnit.Milliliter, MeasureUnit.Tablespoon, true];
        yield return [MeasureUnit.Teaspoon, MeasureUnit.GlassCup, true];
        yield return [MeasureUnit.Gram, MeasureUnit.Milliliter, false];
        yield return [MeasureUnit.Milligram, MeasureUnit.Liter, false];
        yield return [MeasureUnit.Piece, MeasureUnit.Piece, false];
        yield return [MeasureUnit.Slice1, MeasureUnit.Slice2, false];
        yield return [MeasureUnit.Piece, MeasureUnit.Gram, false];
        yield return [MeasureUnit.Gram, MeasureUnit.Piece, false];
        yield return [MeasureUnit.Pinch, MeasureUnit.Teaspoon, false];
        yield return [MeasureUnit.Teaspoon, MeasureUnit.Pinch, false];
        yield return [UndefinedUnit, MeasureUnit.Gram, false];
        yield return [MeasureUnit.Gram, UndefinedUnit, false];
    }
}
