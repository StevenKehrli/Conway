using Conway.Services;

namespace Conway.UnitTests.Services;

public partial class GenerationTests
{
    [Theory]
    [InlineData(5, 0)]
    [InlineData(0, 5)]
    [InlineData(-1, 3)]
    [InlineData(3, -1)]
    [InlineData(10, 5)]
    [InlineData(5, 10)]
    public void Generation_Constructor_CellOutOfBounds_ThrowsArgumentOutOfRangeException(int cellX, int cellY)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Generation(
                width: 5,
                height: 5,
                liveCells: [new Cell { X = cellX, Y = cellY }]));
    }

    [Fact]
    public void Generation_Constructor_InvalidHeight_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Generation(
                width: 1,
                height: 0));
    }

    [Fact]
    public void Generation_Constructor_InvalidWidth_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Generation(
                width: 0,
                height: 1));
    }
}
