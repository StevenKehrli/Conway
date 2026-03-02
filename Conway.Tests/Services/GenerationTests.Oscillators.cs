using Conway.Services;
using Snapshooter;
using Snapshooter.Xunit;

namespace Conway.UnitTests.Services;

public partial class GenerationTests
{
    [Fact]
    public void Generation_Oscillator_Beacon_Creation()
    {
        // https://conwaylife.com/patterns/beacon.rle
        // #N Beacon
        // #O John Conway
        // #C A common period 2 oscillator.
        // x = 4, y = 4, rule = B3/S23
        // 2o2b$o3b$3bo$2b2o!
        //
        // . . . . . . . . . .
        // . . . . . . . . . .
        // . . . . . . . . . .
        // . . . X X . . . . .
        // . . . X . . . . . .
        // . . . . . . X . . .
        // . . . . . X X . . .
        // . . . . . . . . . .
        // . . . . . . . . . .
        // . . . . . . . . . .
        Cell[] seedCells =
        [
            new Cell { X = 3, Y = 3 },
            new Cell { X = 4, Y = 3 },
            new Cell { X = 3, Y = 4 },
            new Cell { X = 6, Y = 5 },
            new Cell { X = 5, Y = 6 },
            new Cell { X = 6, Y = 6 },
        ];

        // pattern is 4 wide and 4 tall
        // pad 3 cells on all sides to avoid wrap-around
        // width = 3 + 4 + 3 = 10, height = 3 + 4 + 3 = 10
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
    public void Generation_Oscillator_Beacon_Step(int stepCount)
    {
        // https://conwaylife.com/patterns/beacon.rle
        // #N Beacon
        // #O John Conway
        // #C A common period 2 oscillator.
        // x = 4, y = 4, rule = B3/S23
        // 2o2b$o3b$3bo$2b2o!
        //
        // . . . . . . . . . .
        // . . . . . . . . . .
        // . . . . . . . . . .
        // . . . X X . . . . .
        // . . . X . . . . . .
        // . . . . . . X . . .
        // . . . . . X X . . .
        // . . . . . . . . . .
        // . . . . . . . . . .
        // . . . . . . . . . .
        Cell[] seedCells =
        [
            new Cell { X = 3, Y = 3 },
            new Cell { X = 4, Y = 3 },
            new Cell { X = 3, Y = 4 },
            new Cell { X = 6, Y = 5 },
            new Cell { X = 5, Y = 6 },
            new Cell { X = 6, Y = 6 },
        ];

        // pattern is 4 wide and 4 tall
        // pad 3 cells on all sides to avoid wrap-around
        // width = 3 + 4 + 3 = 10, height = 3 + 4 + 3 = 10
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
    public void Generation_Oscillator_Blinker_Creation()
    {
        // https://conwaylife.com/patterns/blinker.rle
        // #N Blinker
        // #O John Conway
        // #C The smallest and most common oscillator.
        // x = 3, y = 1, rule = B3/S23
        // 3o!
        //
        // . . . . . . . . .
        // . . . . . . . . .
        // . . . . . . . . .
        // . . . X X X . . .
        // . . . . . . . . .
        // . . . . . . . . .
        // . . . . . . . . .
        Cell[] seedCells =
        [
            new Cell { X = 3, Y = 3 },
            new Cell { X = 4, Y = 3 },
            new Cell { X = 5, Y = 3 },
        ];

        // pattern is 3 wide and 1 tall
        // pad 3 cells on all sides to avoid wrap-around
        // width = 3 + 3 + 3 = 9, height = 3 + 1 + 3 = 7
        // pattern offset = (3, 3)
        var generation = new Generation(
            width: 9,
            height: 7,
            liveCells: seedCells);

        var result = GenerationHelper.GetLiveCells(generation);

        Snapshot.Match(result);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void Generation_Oscillator_Blinker_Step(int stepCount)
    {
        // https://conwaylife.com/patterns/blinker.rle
        // #N Blinker
        // #O John Conway
        // #C The smallest and most common oscillator.
        // x = 3, y = 1, rule = B3/S23
        // 3o!
        //
        // . . . . . . . . .
        // . . . . . . . . .
        // . . . . . . . . .
        // . . . X X X . . .
        // . . . . . . . . .
        // . . . . . . . . .
        // . . . . . . . . .
        Cell[] seedCells =
        [
            new Cell { X = 3, Y = 3 },
            new Cell { X = 4, Y = 3 },
            new Cell { X = 5, Y = 3 },
        ];

        // pattern is 3 wide and 1 tall
        // pad 3 cells on all sides to avoid wrap-around
        // width = 3 + 3 + 3 = 9, height = 3 + 1 + 3 = 7
        // pattern offset = (3, 3)
        var generation = new Generation(
            width: 9,
            height: 7,
            liveCells: seedCells);

        var next = generation.Step(stepCount: stepCount);

        var result = GenerationHelper.GetLiveCells(next);

        Snapshot.Match(result, SnapshotNameExtension.Create(stepCount.ToString("D2")));
    }

    [Fact]
    public void Generation_Oscillator_Pentadecathlon_Creation()
    {
        // https://conwaylife.com/patterns/pentadecathlon.rle
        // #N Pentadecathlon
        // #O John Conway
        // #C A period-15 oscillator.
        // x = 10, y = 3, rule = B3/S23
        // 2bo4bo2b$2ob4ob2o$2bo4bo!
        //
        // . . . . . . . . . . . . . . . . . . . . . .
        // . . . . . . . . . . . . . . . . . . . . . .
        // . . . . . . . . . . . . . . . . . . . . . .
        // . . . . . . . . . . . . . . . . . . . . . .
        // . . . . . . . . . . . . . . . . . . . . . .
        // . . . . . . . . . . . . . . . . . . . . . .
        // . . . . . . . . X . . . . X . . . . . . . .
        // . . . . . . X X . X X X X . X X . . . . . .
        // . . . . . . . . X . . . . X . . . . . . . .
        // . . . . . . . . . . . . . . . . . . . . . .
        // . . . . . . . . . . . . . . . . . . . . . .
        // . . . . . . . . . . . . . . . . . . . . . .
        // . . . . . . . . . . . . . . . . . . . . . .
        // . . . . . . . . . . . . . . . . . . . . . .
        // . . . . . . . . . . . . . . . . . . . . . .
        Cell[] seedCells =
        [
            new Cell { X = 8, Y = 6 },
            new Cell { X = 13, Y = 6 },
            new Cell { X = 6, Y = 7 },
            new Cell { X = 7, Y = 7 },
            new Cell { X = 9, Y = 7 },
            new Cell { X = 10, Y = 7 },
            new Cell { X = 11, Y = 7 },
            new Cell { X = 12, Y = 7 },
            new Cell { X = 14, Y = 7 },
            new Cell { X = 15, Y = 7 },
            new Cell { X = 8, Y = 8 },
            new Cell { X = 13, Y = 8 },
        ];

        // pattern is 10 wide and 3 tall; expands to 16 x 9 during oscillation (3-cell horizontal extension each side)
        // width = 3 + 3 (extension) + 10 + 3 (extension) + 3 = 22, height = 3 + 9 + 3 = 15
        // pattern offset = (6, 6)
        var generation = new Generation(
            width: 22,
            height: 15,
            liveCells: seedCells);

        var result = GenerationHelper.GetLiveCells(generation);

        Snapshot.Match(result);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    [InlineData(7)]
    [InlineData(8)]
    [InlineData(9)]
    [InlineData(10)]
    [InlineData(11)]
    [InlineData(12)]
    [InlineData(13)]
    [InlineData(14)]
    [InlineData(15)]
    public void Generation_Oscillator_Pentadecathlon_Step(int stepCount)
    {
        // https://conwaylife.com/patterns/pentadecathlon.rle
        // #N Pentadecathlon
        // #O John Conway
        // #C A period-15 oscillator.
        // x = 10, y = 3, rule = B3/S23
        // 2bo4bo2b$2ob4ob2o$2bo4bo!
        //
        // . . . . . . . . . . . . . . . . . . . . . .
        // . . . . . . . . . . . . . . . . . . . . . .
        // . . . . . . . . . . . . . . . . . . . . . .
        // . . . . . . . . . . . . . . . . . . . . . .
        // . . . . . . . . . . . . . . . . . . . . . .
        // . . . . . . . . . . . . . . . . . . . . . .
        // . . . . . . . . X . . . . X . . . . . . . .
        // . . . . . . X X . X X X X . X X . . . . . .
        // . . . . . . . . X . . . . X . . . . . . . .
        // . . . . . . . . . . . . . . . . . . . . . .
        // . . . . . . . . . . . . . . . . . . . . . .
        // . . . . . . . . . . . . . . . . . . . . . .
        // . . . . . . . . . . . . . . . . . . . . . .
        // . . . . . . . . . . . . . . . . . . . . . .
        // . . . . . . . . . . . . . . . . . . . . . .
        Cell[] seedCells =
        [
            new Cell { X = 8, Y = 6 },
            new Cell { X = 13, Y = 6 },
            new Cell { X = 6, Y = 7 },
            new Cell { X = 7, Y = 7 },
            new Cell { X = 9, Y = 7 },
            new Cell { X = 10, Y = 7 },
            new Cell { X = 11, Y = 7 },
            new Cell { X = 12, Y = 7 },
            new Cell { X = 14, Y = 7 },
            new Cell { X = 15, Y = 7 },
            new Cell { X = 8, Y = 8 },
            new Cell { X = 13, Y = 8 },
        ];

        // pattern is 10 wide and 3 tall; expands to 16 x 9 during oscillation (3-cell horizontal extension each side)
        // width = 3 + 3 (extension) + 10 + 3 (extension) + 3 = 22, height = 3 + 9 + 3 = 15
        // pattern offset = (6, 6)
        var generation = new Generation(
            width: 22,
            height: 15,
            liveCells: seedCells);

        var next = generation.Step(stepCount: stepCount);

        var result = GenerationHelper.GetLiveCells(next);

        Snapshot.Match(result, SnapshotNameExtension.Create(stepCount.ToString("D2")));
    }

    [Fact]
    public void Generation_Oscillator_Pulsar_Creation()
    {
        // https://conwaylife.com/patterns/pulsar.rle
        // #N Pulsar
        // #O John Conway
        // #C A common period-3 oscillator.
        // x = 13, y = 13, rule = B3/S23
        // 2b3o3b3o2b$4b2ob2ob2o$o4bobo4bo$o4bobo4bo$o4bobo4bo$2b3o3b3o2b$7b7b$2b3o3b3o2b$o4bobo4bo$o4bobo4bo$o4bobo4bo$4b2ob2ob2o$2b3o3b3o!
        //
        // . . . . . . . . . . . . . . . . . . .
        // . . . . . . . . . . . . . . . . . . .
        // . . . . . . . . . . . . . . . . . . .
        // . . . . . X X X . . . X X X . . . . .
        // . . . . . . . . . . . . . . . . . . .
        // . . . X . . . . X . X . . . . X . . .
        // . . . X . . . . X . X . . . . X . . .
        // . . . X . . . . X . X . . . . X . . .
        // . . . . . X X X . . . X X X . . . . .
        // . . . . . . . . . . . . . . . . . . .
        // . . . . . X X X . . . X X X . . . . .
        // . . . X . . . . X . X . . . . X . . .
        // . . . X . . . . X . X . . . . X . . .
        // . . . X . . . . X . X . . . . X . . .
        // . . . . . . . . . . . . . . . . . . .
        // . . . . . X X X . . . X X X . . . . .
        // . . . . . . . . . . . . . . . . . . .
        // . . . . . . . . . . . . . . . . . . .
        // . . . . . . . . . . . . . . . . . . .
        Cell[] seedCells =
        [
            new Cell { X = 5, Y = 3 },
            new Cell { X = 6, Y = 3 },
            new Cell { X = 7, Y = 3 },
            new Cell { X = 11, Y = 3 },
            new Cell { X = 12, Y = 3 },
            new Cell { X = 13, Y = 3 },
            new Cell { X = 3, Y = 5 },
            new Cell { X = 8, Y = 5 },
            new Cell { X = 10, Y = 5 },
            new Cell { X = 15, Y = 5 },
            new Cell { X = 3, Y = 6 },
            new Cell { X = 8, Y = 6 },
            new Cell { X = 10, Y = 6 },
            new Cell { X = 15, Y = 6 },
            new Cell { X = 3, Y = 7 },
            new Cell { X = 8, Y = 7 },
            new Cell { X = 10, Y = 7 },
            new Cell { X = 15, Y = 7 },
            new Cell { X = 5, Y = 8 },
            new Cell { X = 6, Y = 8 },
            new Cell { X = 7, Y = 8 },
            new Cell { X = 11, Y = 8 },
            new Cell { X = 12, Y = 8 },
            new Cell { X = 13, Y = 8 },
            new Cell { X = 5, Y = 10 },
            new Cell { X = 6, Y = 10 },
            new Cell { X = 7, Y = 10 },
            new Cell { X = 11, Y = 10 },
            new Cell { X = 12, Y = 10 },
            new Cell { X = 13, Y = 10 },
            new Cell { X = 3, Y = 11 },
            new Cell { X = 8, Y = 11 },
            new Cell { X = 10, Y = 11 },
            new Cell { X = 15, Y = 11 },
            new Cell { X = 3, Y = 12 },
            new Cell { X = 8, Y = 12 },
            new Cell { X = 10, Y = 12 },
            new Cell { X = 15, Y = 12 },
            new Cell { X = 3, Y = 13 },
            new Cell { X = 8, Y = 13 },
            new Cell { X = 10, Y = 13 },
            new Cell { X = 15, Y = 13 },
            new Cell { X = 5, Y = 15 },
            new Cell { X = 6, Y = 15 },
            new Cell { X = 7, Y = 15 },
            new Cell { X = 11, Y = 15 },
            new Cell { X = 12, Y = 15 },
            new Cell { X = 13, Y = 15 },
        ];

        // pattern is 13 wide and 13 tall
        // pad 3 cells on all sides to avoid wrap-around
        // width = 3 + 13 + 3 = 19, height = 3 + 13 + 3 = 19
        // pattern offset = (3, 3)
        var generation = new Generation(
            width: 19,
            height: 19,
            liveCells: seedCells);

        var result = GenerationHelper.GetLiveCells(generation);

        Snapshot.Match(result);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void Generation_Oscillator_Pulsar_Step(int stepCount)
    {
        // https://conwaylife.com/patterns/pulsar.rle
        // #N Pulsar
        // #O John Conway
        // #C A common period-3 oscillator.
        // x = 13, y = 13, rule = B3/S23
        // 2b3o3b3o2b$4b2ob2ob2o$o4bobo4bo$o4bobo4bo$o4bobo4bo$2b3o3b3o2b$7b7b$2b3o3b3o2b$o4bobo4bo$o4bobo4bo$o4bobo4bo$4b2ob2ob2o$2b3o3b3o!
        //
        // . . . . . . . . . . . . . . . . . . .
        // . . . . . . . . . . . . . . . . . . .
        // . . . . . . . . . . . . . . . . . . .
        // . . . . . X X X . . . X X X . . . . .
        // . . . . . . . . . . . . . . . . . . .
        // . . . X . . . . X . X . . . . X . . .
        // . . . X . . . . X . X . . . . X . . .
        // . . . X . . . . X . X . . . . X . . .
        // . . . . . X X X . . . X X X . . . . .
        // . . . . . . . . . . . . . . . . . . .
        // . . . . . X X X . . . X X X . . . . .
        // . . . X . . . . X . X . . . . X . . .
        // . . . X . . . . X . X . . . . X . . .
        // . . . X . . . . X . X . . . . X . . .
        // . . . . . . . . . . . . . . . . . . .
        // . . . . . X X X . . . X X X . . . . .
        // . . . . . . . . . . . . . . . . . . .
        // . . . . . . . . . . . . . . . . . . .
        // . . . . . . . . . . . . . . . . . . .
        Cell[] seedCells =
        [
            new Cell { X = 5, Y = 3 },
            new Cell { X = 6, Y = 3 },
            new Cell { X = 7, Y = 3 },
            new Cell { X = 11, Y = 3 },
            new Cell { X = 12, Y = 3 },
            new Cell { X = 13, Y = 3 },
            new Cell { X = 3, Y = 5 },
            new Cell { X = 8, Y = 5 },
            new Cell { X = 10, Y = 5 },
            new Cell { X = 15, Y = 5 },
            new Cell { X = 3, Y = 6 },
            new Cell { X = 8, Y = 6 },
            new Cell { X = 10, Y = 6 },
            new Cell { X = 15, Y = 6 },
            new Cell { X = 3, Y = 7 },
            new Cell { X = 8, Y = 7 },
            new Cell { X = 10, Y = 7 },
            new Cell { X = 15, Y = 7 },
            new Cell { X = 5, Y = 8 },
            new Cell { X = 6, Y = 8 },
            new Cell { X = 7, Y = 8 },
            new Cell { X = 11, Y = 8 },
            new Cell { X = 12, Y = 8 },
            new Cell { X = 13, Y = 8 },
            new Cell { X = 5, Y = 10 },
            new Cell { X = 6, Y = 10 },
            new Cell { X = 7, Y = 10 },
            new Cell { X = 11, Y = 10 },
            new Cell { X = 12, Y = 10 },
            new Cell { X = 13, Y = 10 },
            new Cell { X = 3, Y = 11 },
            new Cell { X = 8, Y = 11 },
            new Cell { X = 10, Y = 11 },
            new Cell { X = 15, Y = 11 },
            new Cell { X = 3, Y = 12 },
            new Cell { X = 8, Y = 12 },
            new Cell { X = 10, Y = 12 },
            new Cell { X = 15, Y = 12 },
            new Cell { X = 3, Y = 13 },
            new Cell { X = 8, Y = 13 },
            new Cell { X = 10, Y = 13 },
            new Cell { X = 15, Y = 13 },
            new Cell { X = 5, Y = 15 },
            new Cell { X = 6, Y = 15 },
            new Cell { X = 7, Y = 15 },
            new Cell { X = 11, Y = 15 },
            new Cell { X = 12, Y = 15 },
            new Cell { X = 13, Y = 15 },
        ];

        // pattern is 13 wide and 13 tall
        // pad 3 cells on all sides to avoid wrap-around
        // width = 3 + 13 + 3 = 19, height = 3 + 13 + 3 = 19
        // pattern offset = (3, 3)
        var generation = new Generation(
            width: 19,
            height: 19,
            liveCells: seedCells);

        var next = generation.Step(stepCount: stepCount);

        var result = GenerationHelper.GetLiveCells(next);

        Snapshot.Match(result, SnapshotNameExtension.Create(stepCount.ToString("D2")));
    }

    [Fact]
    public void Generation_Oscillator_Toad_Creation()
    {
        // https://conwaylife.com/patterns/toad.rle
        // #N Toad
        // #O John Conway
        // #C A common period-2 oscillator.
        // x = 4, y = 2, rule = B3/S23
        // b3o$3ob!
        //
        // . . . . . . . . . .
        // . . . . . . . . . .
        // . . . . . . . . . .
        // . . . . X X X . . .
        // . . . X X X . . . .
        // . . . . . . . . . .
        // . . . . . . . . . .
        // . . . . . . . . . .
        Cell[] seedCells =
        [
            new Cell { X = 4, Y = 3 },
            new Cell { X = 5, Y = 3 },
            new Cell { X = 6, Y = 3 },
            new Cell { X = 3, Y = 4 },
            new Cell { X = 4, Y = 4 },
            new Cell { X = 5, Y = 4 },
        ];

        // pattern is 4 wide and 2 tall
        // pad 3 cells on all sides to avoid wrap-around
        // width = 3 + 4 + 3 = 10, height = 3 + 2 + 3 = 8
        // pattern offset = (3, 3)
        var generation = new Generation(
            width: 10,
            height: 8,
            liveCells: seedCells);

        var result = GenerationHelper.GetLiveCells(generation);

        Snapshot.Match(result);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void Generation_Oscillator_Toad_Step(int stepCount)
    {
        // https://conwaylife.com/patterns/toad.rle
        // #N Toad
        // #O John Conway
        // #C A common period-2 oscillator.
        // x = 4, y = 2, rule = B3/S23
        // b3o$3ob!
        //
        // . . . . . . . . . .
        // . . . . . . . . . .
        // . . . . . . . . . .
        // . . . . X X X . . .
        // . . . X X X . . . .
        // . . . . . . . . . .
        // . . . . . . . . . .
        // . . . . . . . . . .
        Cell[] seedCells =
        [
            new Cell { X = 4, Y = 3 },
            new Cell { X = 5, Y = 3 },
            new Cell { X = 6, Y = 3 },
            new Cell { X = 3, Y = 4 },
            new Cell { X = 4, Y = 4 },
            new Cell { X = 5, Y = 4 },
        ];

        // pattern is 4 wide and 2 tall
        // pad 3 cells on all sides to avoid wrap-around
        // width = 3 + 4 + 3 = 10, height = 3 + 2 + 3 = 8
        // pattern offset = (3, 3)
        var generation = new Generation(
            width: 10,
            height: 8,
            liveCells: seedCells);

        var next = generation.Step(stepCount: stepCount);

        var result = GenerationHelper.GetLiveCells(next);

        Snapshot.Match(result, SnapshotNameExtension.Create(stepCount.ToString("D2")));
    }
}
