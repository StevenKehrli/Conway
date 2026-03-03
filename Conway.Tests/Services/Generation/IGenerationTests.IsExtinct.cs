using Conway.Services;

namespace Conway.UnitTests.Services.Generations;

public abstract partial class IGenerationTests
{
    [Fact]
    public void IsExtinct_AfterExtinction_ReturnsTrue()
    {
        // a single cell has no neighbors — dies of underpopulation after one step
        var generation = Create(
            width: 3,
            height: 3,
            liveCells: [new Cell { X = 1, Y = 1 }]);

        var next = generation.Step();

        Assert.True(next.IsExtinct);
    }

    [Fact]
    public void IsExtinct_AfterSurvival_ReturnsFalse()
    {
        // a block is a still life — all four cells survive
        var generation = Create(
            width: 4,
            height: 4,
            liveCells:
            [
                new Cell { X = 1, Y = 1 },
                new Cell { X = 2, Y = 1 },
                new Cell { X = 1, Y = 2 },
                new Cell { X = 2, Y = 2 },
            ]);

        var next = generation.Step();

        Assert.False(next.IsExtinct);
    }

    [Fact]
    public void IsExtinct_EmptyBoard_ReturnsTrue()
    {
        var generation = Create(
            width: 3,
            height: 3);

        Assert.True(generation.IsExtinct);
    }

    [Fact]
    public void IsExtinct_WithLiveCells_ReturnsFalse()
    {
        var generation = Create(
            width: 3,
            height: 3,
            liveCells: [new Cell { X = 1, Y = 1 }]);

        Assert.False(generation.IsExtinct);
    }
}
