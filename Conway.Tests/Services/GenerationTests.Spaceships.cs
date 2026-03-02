using Conway.Services;
using Snapshooter;
using Snapshooter.Xunit;

namespace Conway.UnitTests.Services;

public partial class GenerationTests
{
    [Fact]
    public void Generation_Spaceship_Glider_Creation()
    {
        // https://conwaylife.com/patterns/glider.rle
        // #N Glider
        // #O Richard K. Guy
        // #C The smallest, most common spaceship.
        // x = 3, y = 3, rule = B3/S23
        // bob$2bo$3o!
        //
        // . . . . . . . . . .
        // . . . . . . . . . .
        // . . . . . . . . . .
        // . . . . X . . . . .
        // . . . . . X . . . .
        // . . . X X X . . . .
        // . . . . . . . . . .
        // . . . . . . . . . .
        // . . . . . . . . . .
        // . . . . . . . . . .
        Cell[] seedCells =
        [
            new Cell { X = 4, Y = 3 },
            new Cell { X = 5, Y = 4 },
            new Cell { X = 3, Y = 5 },
            new Cell { X = 4, Y = 5 },
            new Cell { X = 5, Y = 5 },
        ];

        // pattern is 3 wide and 3 tall
        // pad 3 cells on left/top and 4 cells on right/bottom to accommodate 4 steps of movement
        // width = 3 + 3 + 4 = 10, height = 3 + 3 + 4 = 10
        // pattern offset = (3, 3)
        var generation = new Generation(
            width: 10,
            height: 10,
            liveCells: seedCells);

        var result = GenerationHelper.GetLiveCells(generation);

        Snapshot.Match(result);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void Generation_Spaceship_Glider_Step(int stepCount)
    {
        // https://conwaylife.com/patterns/glider.rle
        // #N Glider
        // #O Richard K. Guy
        // #C The smallest, most common spaceship.
        // x = 3, y = 3, rule = B3/S23
        // bob$2bo$3o!
        //
        // . . . . . . . . . .
        // . . . . . . . . . .
        // . . . . . . . . . .
        // . . . . X . . . . .
        // . . . . . X . . . .
        // . . . X X X . . . .
        // . . . . . . . . . .
        // . . . . . . . . . .
        // . . . . . . . . . .
        // . . . . . . . . . .
        Cell[] seedCells =
        [
            new Cell { X = 4, Y = 3 },
            new Cell { X = 5, Y = 4 },
            new Cell { X = 3, Y = 5 },
            new Cell { X = 4, Y = 5 },
            new Cell { X = 5, Y = 5 },
        ];

        // pattern is 3 wide and 3 tall
        // pad 3 cells on left/top and 4 cells on right/bottom to accommodate 4 steps of movement
        // width = 3 + 3 + 4 = 10, height = 3 + 3 + 4 = 10
        // pattern offset = (3, 3)
        var generation = new Generation(
            width: 10,
            height: 10,
            liveCells: seedCells);

        var next = generation.Step(stepCount: stepCount);

        var result = GenerationHelper.GetLiveCells(next);

        Snapshot.Match(result, SnapshotNameExtension.Create(stepCount.ToString("D2")));
    }

    [Fact]
    public void Generation_Spaceship_HWSS_Creation()
    {
        // https://conwaylife.com/patterns/hwss.rle
        // #N Heavyweight spaceship (HWSS)
        // #O John Conway
        // #C The fourth most common spaceship.
        // x = 7, y = 5, rule = B3/S23
        // 3b2o2b$bo4bo$o6b$o5bo$6o!
        //
        // . . . . . . . . . . . . . . .
        // . . . . . . . . . . . . . . .
        // . . . . . . . . . . . . . . .
        // . . . . . . . . X X . . . . .
        // . . . . . . X . . . . X . . .
        // . . . . . X . . . . . . . . .
        // . . . . . X . . . . . X . . .
        // . . . . . X X X X X X . . . .
        // . . . . . . . . . . . . . . .
        // . . . . . . . . . . . . . . .
        // . . . . . . . . . . . . . . .
        Cell[] seedCells =
        [
            new Cell { X = 8, Y = 3 },
            new Cell { X = 9, Y = 3 },
            new Cell { X = 6, Y = 4 },
            new Cell { X = 11, Y = 4 },
            new Cell { X = 5, Y = 5 },
            new Cell { X = 5, Y = 6 },
            new Cell { X = 11, Y = 6 },
            new Cell { X = 5, Y = 7 },
            new Cell { X = 6, Y = 7 },
            new Cell { X = 7, Y = 7 },
            new Cell { X = 8, Y = 7 },
            new Cell { X = 9, Y = 7 },
            new Cell { X = 10, Y = 7 },
        ];

        // pattern is 7 wide and 5 tall; moves 2 left every 4 steps
        // width = 3 (left clearance) + 2 (movement) + 7 (pattern) + 3 (right clearance) = 15
        // height = 3 + 5 + 3 = 11
        // pattern offset = (5, 3)
        var generation = new Generation(
            width: 15,
            height: 11,
            liveCells: seedCells);

        var result = GenerationHelper.GetLiveCells(generation);

        Snapshot.Match(result);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void Generation_Spaceship_HWSS_Step(int stepCount)
    {
        // https://conwaylife.com/patterns/hwss.rle
        // #N Heavyweight spaceship (HWSS)
        // #O John Conway
        // #C The fourth most common spaceship.
        // x = 7, y = 5, rule = B3/S23
        // 3b2o2b$bo4bo$o6b$o5bo$6o!
        //
        // . . . . . . . . . . . . . . .
        // . . . . . . . . . . . . . . .
        // . . . . . . . . . . . . . . .
        // . . . . . . . . X X . . . . .
        // . . . . . . X . . . . X . . .
        // . . . . . X . . . . . . . . .
        // . . . . . X . . . . . X . . .
        // . . . . . X X X X X X . . . .
        // . . . . . . . . . . . . . . .
        // . . . . . . . . . . . . . . .
        // . . . . . . . . . . . . . . .
        Cell[] seedCells =
        [
            new Cell { X = 8, Y = 3 },
            new Cell { X = 9, Y = 3 },
            new Cell { X = 6, Y = 4 },
            new Cell { X = 11, Y = 4 },
            new Cell { X = 5, Y = 5 },
            new Cell { X = 5, Y = 6 },
            new Cell { X = 11, Y = 6 },
            new Cell { X = 5, Y = 7 },
            new Cell { X = 6, Y = 7 },
            new Cell { X = 7, Y = 7 },
            new Cell { X = 8, Y = 7 },
            new Cell { X = 9, Y = 7 },
            new Cell { X = 10, Y = 7 },
        ];

        // pattern is 7 wide and 5 tall; moves 2 left every 4 steps
        // width = 3 (left clearance) + 2 (movement) + 7 (pattern) + 3 (right clearance) = 15
        // height = 3 + 5 + 3 = 11
        // pattern offset = (5, 3)
        var generation = new Generation(
            width: 15,
            height: 11,
            liveCells: seedCells);

        var next = generation.Step(stepCount: stepCount);

        var result = GenerationHelper.GetLiveCells(next);

        Snapshot.Match(result, SnapshotNameExtension.Create(stepCount.ToString("D2")));
    }

    [Fact]
    public void Generation_Spaceship_LWSS_Creation()
    {
        // https://conwaylife.com/patterns/lwss.rle
        // #N Lightweight spaceship (LWSS)
        // #O John Conway
        // #C The most common spaceship.
        // x = 5, y = 4, rule = B3/S23
        // bo2bo$o$o3bo$4o!
        //
        // . . . . . . . . . . . . .
        // . . . . . . . . . . . . .
        // . . . . . . . . . . . . .
        // . . . . . . X . . X . . .
        // . . . . . X . . . . . . .
        // . . . . . X . . . X . . .
        // . . . . . X X X X . . . .
        // . . . . . . . . . . . . .
        // . . . . . . . . . . . . .
        // . . . . . . . . . . . . .
        Cell[] seedCells =
        [
            new Cell { X = 6, Y = 3 },
            new Cell { X = 9, Y = 3 },
            new Cell { X = 5, Y = 4 },
            new Cell { X = 5, Y = 5 },
            new Cell { X = 9, Y = 5 },
            new Cell { X = 5, Y = 6 },
            new Cell { X = 6, Y = 6 },
            new Cell { X = 7, Y = 6 },
            new Cell { X = 8, Y = 6 },
        ];

        // pattern is 5 wide and 4 tall; moves 2 left every 4 steps
        // width = 3 (left clearance) + 2 (movement) + 5 (pattern) + 3 (right clearance) = 13
        // height = 3 + 4 + 3 = 10
        // pattern offset = (5, 3)
        var generation = new Generation(
            width: 13,
            height: 10,
            liveCells: seedCells);

        var result = GenerationHelper.GetLiveCells(generation);

        Snapshot.Match(result);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void Generation_Spaceship_LWSS_Step(int stepCount)
    {
        // https://conwaylife.com/patterns/lwss.rle
        // #N Lightweight spaceship (LWSS)
        // #O John Conway
        // #C The most common spaceship.
        // x = 5, y = 4, rule = B3/S23
        // bo2bo$o$o3bo$4o!
        //
        // . . . . . . . . . . . . .
        // . . . . . . . . . . . . .
        // . . . . . . . . . . . . .
        // . . . . . . X . . X . . .
        // . . . . . X . . . . . . .
        // . . . . . X . . . X . . .
        // . . . . . X X X X . . . .
        // . . . . . . . . . . . . .
        // . . . . . . . . . . . . .
        // . . . . . . . . . . . . .
        Cell[] seedCells =
        [
            new Cell { X = 6, Y = 3 },
            new Cell { X = 9, Y = 3 },
            new Cell { X = 5, Y = 4 },
            new Cell { X = 5, Y = 5 },
            new Cell { X = 9, Y = 5 },
            new Cell { X = 5, Y = 6 },
            new Cell { X = 6, Y = 6 },
            new Cell { X = 7, Y = 6 },
            new Cell { X = 8, Y = 6 },
        ];

        // pattern is 5 wide and 4 tall; moves 2 left every 4 steps
        // width = 3 (left clearance) + 2 (movement) + 5 (pattern) + 3 (right clearance) = 13
        // height = 3 + 4 + 3 = 10
        // pattern offset = (5, 3)
        var generation = new Generation(
            width: 13,
            height: 10,
            liveCells: seedCells);

        var next = generation.Step(stepCount: stepCount);

        var result = GenerationHelper.GetLiveCells(next);

        Snapshot.Match(result, SnapshotNameExtension.Create(stepCount.ToString("D2")));
    }

    [Fact]
    public void Generation_Spaceship_MWSS_Creation()
    {
        // https://conwaylife.com/patterns/mwss.rle
        // #N Middleweight spaceship (MWSS)
        // #O John Conway
        // #C The third most common spaceship.
        // x = 6, y = 5, rule = B3/S23
        // 3bo2b$bo3bo$o5b$o4bo$5o!
        //
        // . . . . . . . . . . . . . .
        // . . . . . . . . . . . . . .
        // . . . . . . . . . . . . . .
        // . . . . . . . . X . . . . .
        // . . . . . . X . . . X . . .
        // . . . . . X . . . . . . . .
        // . . . . . X . . . . X . . .
        // . . . . . X X X X X . . . .
        // . . . . . . . . . . . . . .
        // . . . . . . . . . . . . . .
        // . . . . . . . . . . . . . .
        Cell[] seedCells =
        [
            new Cell { X = 8, Y = 3 },
            new Cell { X = 6, Y = 4 },
            new Cell { X = 10, Y = 4 },
            new Cell { X = 5, Y = 5 },
            new Cell { X = 5, Y = 6 },
            new Cell { X = 10, Y = 6 },
            new Cell { X = 5, Y = 7 },
            new Cell { X = 6, Y = 7 },
            new Cell { X = 7, Y = 7 },
            new Cell { X = 8, Y = 7 },
            new Cell { X = 9, Y = 7 },
        ];

        // pattern is 6 wide and 5 tall; moves 2 left every 4 steps
        // width = 3 (left clearance) + 2 (movement) + 6 (pattern) + 3 (right clearance) = 14
        // height = 3 + 5 + 3 = 11
        // pattern offset = (5, 3)
        var generation = new Generation(
            width: 14,
            height: 11,
            liveCells: seedCells);

        var result = GenerationHelper.GetLiveCells(generation);

        Snapshot.Match(result);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void Generation_Spaceship_MWSS_Step(int stepCount)
    {
        // https://conwaylife.com/patterns/mwss.rle
        // #N Middleweight spaceship (MWSS)
        // #O John Conway
        // #C The third most common spaceship.
        // x = 6, y = 5, rule = B3/S23
        // 3bo2b$bo3bo$o5b$o4bo$5o!
        //
        // . . . . . . . . . . . . . .
        // . . . . . . . . . . . . . .
        // . . . . . . . . . . . . . .
        // . . . . . . . . X . . . . .
        // . . . . . . X . . . X . . .
        // . . . . . X . . . . . . . .
        // . . . . . X . . . . X . . .
        // . . . . . X X X X X . . . .
        // . . . . . . . . . . . . . .
        // . . . . . . . . . . . . . .
        // . . . . . . . . . . . . . .
        Cell[] seedCells =
        [
            new Cell { X = 8, Y = 3 },
            new Cell { X = 6, Y = 4 },
            new Cell { X = 10, Y = 4 },
            new Cell { X = 5, Y = 5 },
            new Cell { X = 5, Y = 6 },
            new Cell { X = 10, Y = 6 },
            new Cell { X = 5, Y = 7 },
            new Cell { X = 6, Y = 7 },
            new Cell { X = 7, Y = 7 },
            new Cell { X = 8, Y = 7 },
            new Cell { X = 9, Y = 7 },
        ];

        // pattern is 6 wide and 5 tall; moves 2 left every 4 steps
        // width = 3 (left clearance) + 2 (movement) + 6 (pattern) + 3 (right clearance) = 14
        // height = 3 + 5 + 3 = 11
        // pattern offset = (5, 3)
        var generation = new Generation(
            width: 14,
            height: 11,
            liveCells: seedCells);

        var next = generation.Step(stepCount: stepCount);

        var result = GenerationHelper.GetLiveCells(next);

        Snapshot.Match(result, SnapshotNameExtension.Create(stepCount.ToString("D2")));
    }
}
