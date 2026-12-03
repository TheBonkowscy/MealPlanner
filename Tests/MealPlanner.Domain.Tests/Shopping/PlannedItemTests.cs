using AwesomeAssertions;
using MealPlanner.Domain.Ingredients;
using MealPlanner.Domain.Shopping;
using MealPlanner.Domain.Shopping.Conversion;

namespace MealPlanner.Domain.Tests.Shopping;

public class PlannedItemTests
{
    [Fact]
    public void ConvertedFrom_IsEmptyByDefault()
    {
        // Arrange
        // Act
        var item = new PlannedItem(1, "Bread", MeasureUnit.Piece, 2, false);

        // Assert
        item.ConvertedFrom.Should().BeEmpty();
    }

    [Fact]
    public void ItemsBuiltWithoutConvertedFrom_AreEqual()
    {
        // Arrange
        var first = new PlannedItem(1, "Bread", MeasureUnit.Piece, 2, false);

        // Act
        var second = new PlannedItem(1, "Bread", MeasureUnit.Piece, 2, false);

        // Assert
        second.Should().Be(first);
    }

    [Fact]
    public void ConvertedFrom_CanBeSetOnConstruction()
    {
        // Arrange
        var part = new ConvertedPart(MeasureUnit.Slice1, 13);

        // Act
        var item = new PlannedItem(1, "Bread", MeasureUnit.Piece, 2, false) { ConvertedFrom = [part] };

        // Assert
        item.ConvertedFrom.Should().Equal(part);
    }
}
