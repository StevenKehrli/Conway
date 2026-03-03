using Conway.Services;

namespace Conway.UnitTests.Services.Generations;

public abstract partial class IGenerationTests
{
    [Theory]
    [InlineData(5, 0)]
    [InlineData(0, 5)]
    [InlineData(-1, 3)]
    [InlineData(3, -1)]
    [InlineData(10, 5)]
    [InlineData(5, 10)]
    public void Constructor_CellOutOfBounds_ThrowsArgumentOutOfRangeException(int cellX, int cellY)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            Create(
                width: 5,
                height: 5,
                liveCells: [new Cell { X = cellX, Y = cellY }]));
    }

    [Fact]
    public void Constructor_InvalidHeight_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            Create(
                width: 1,
                height: 0));
    }

    [Fact]
    public void Constructor_InvalidWidth_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            Create(
                width: 0,
                height: 1));
    }
}
