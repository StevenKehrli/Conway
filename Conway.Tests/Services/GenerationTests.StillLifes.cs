using Conway.Services;
using Snapshooter.Xunit;

namespace Conway.UnitTests.Services;

public partial class GenerationTests
{
    [Fact]
    public void Generation_StillLife_Beehive_Creation()
    {
        // https://conwaylife.com/patterns/beehive.rle
        // #N Beehive
        // #O John Conway
        // #C An extremely common 6-cell still life.
        // x = 4, y = 3, rule = B3/S23
        // b2ob$o2bo$b2o!
        //
        // . . . . . . . . . .
        // . . . . . . . . . .
        // . . . . . . . . . .
        // . . . . X X . . . .
        // . . . X . . X . . .
        // . . . . X X . . . .
        // . . . . . . . . . .
        // . . . . . . . . . .
        // . . . . . . . . . .
        Cell[] seedCells =
        [
            new Cell { X = 4, Y = 3 },
            new Cell { X = 5, Y = 3 },
            new Cell { X = 3, Y = 4 },
            new Cell { X = 6, Y = 4 },
            new Cell { X = 4, Y = 5 },
            new Cell { X = 5, Y = 5 },
        ];

        // pattern is 4 wide and 3 tall
        // pad 3 cells on all sides to avoid wrap-around
        // width = 3 + 4 + 3 = 10, height = 3 + 3 + 3 = 9
        // pattern offset = (3, 3)
        var generation = new Generation(
            width: 10,
            height: 9,
            liveCells: seedCells);

        var result = GenerationHelper.GetLiveCells(generation);

        Snapshot.Match(result);
    }

    [Fact]
    public void Generation_StillLife_Beehive_Step()
    {
        // https://conwaylife.com/patterns/beehive.rle
        // #N Beehive
        // #O John Conway
        // #C An extremely common 6-cell still life.
        // x = 4, y = 3, rule = B3/S23
        // b2ob$o2bo$b2o!
        //
        // . . . . . . . . . .
        // . . . . . . . . . .
        // . . . . . . . . . .
        // . . . . X X . . . .
        // . . . X . . X . . .
        // . . . . X X . . . .
        // . . . . . . . . . .
        // . . . . . . . . . .
        // . . . . . . . . . .
        Cell[] seedCells =
        [
            new Cell { X = 4, Y = 3 },
            new Cell { X = 5, Y = 3 },
            new Cell { X = 3, Y = 4 },
            new Cell { X = 6, Y = 4 },
            new Cell { X = 4, Y = 5 },
            new Cell { X = 5, Y = 5 },
        ];

        // pattern is 4 wide and 3 tall
        // pad 3 cells on all sides to avoid wrap-around
        // width = 3 + 4 + 3 = 10, height = 3 + 3 + 3 = 9
        // pattern offset = (3, 3)
        var generation = new Generation(
            width: 10,
            height: 9,
            liveCells: seedCells);

        var next = generation.Step();

        var result = GenerationHelper.GetLiveCells(next);

        Snapshot.Match(result);
    }

    [Fact]
    public void Generation_StillLife_Block_Creation()
    {
        // https://conwaylife.com/patterns/block.rle
        // #N Block
        // #C An extremely common 4-cell still life.
        // x = 2, y = 2, rule = B3/S23
        // 2o$2o!
        //
        // . . . . . . . .
        // . . . . . . . .
        // . . . . . . . .
        // . . . X X . . .
        // . . . X X . . .
        // . . . . . . . .
        // . . . . . . . .
        // . . . . . . . .
        Cell[] seedCells =
        [
            new Cell { X = 3, Y = 3 },
            new Cell { X = 4, Y = 3 },
            new Cell { X = 3, Y = 4 },
            new Cell { X = 4, Y = 4 },
        ];

        // pattern is 2 wide and 2 tall
        // pad 3 cells on all sides to avoid wrap-around
        // width = 3 + 2 + 3 = 8, height = 3 + 2 + 3 = 8
        // pattern offset = (3, 3)
        var generation = new Generation(
            width: 8,
            height: 8,
            liveCells: seedCells);

        var result = GenerationHelper.GetLiveCells(generation);

        Snapshot.Match(result);
    }

    [Fact]
    public void Generation_StillLife_Block_Step()
    {
        // https://conwaylife.com/patterns/block.rle
        // #N Block
        // #C An extremely common 4-cell still life.
        // x = 2, y = 2, rule = B3/S23
        // 2o$2o!
        //
        // . . . . . . . .
        // . . . . . . . .
        // . . . . . . . .
        // . . . X X . . .
        // . . . X X . . .
        // . . . . . . . .
        // . . . . . . . .
        // . . . . . . . .
        Cell[] seedCells =
        [
            new Cell { X = 3, Y = 3 },
            new Cell { X = 4, Y = 3 },
            new Cell { X = 3, Y = 4 },
            new Cell { X = 4, Y = 4 },
        ];

        // pattern is 2 wide and 2 tall
        // pad 3 cells on all sides to avoid wrap-around
        // width = 3 + 2 + 3 = 8, height = 3 + 2 + 3 = 8
        // pattern offset = (3, 3)
        var generation = new Generation(
            width: 8,
            height: 8,
            liveCells: seedCells);

        var next = generation.Step();

        var result = GenerationHelper.GetLiveCells(next);

        Snapshot.Match(result);
    }

    [Fact]
    public void Generation_StillLife_Boat_Creation()
    {
        // https://conwaylife.com/patterns/boat.rle
        // #N Boat
        // #C The only 5-cell still life.
        // x = 3, y = 3, rule = B3/S23
        // 2ob$obo$bo!
        //
        // . . . . . . . . .
        // . . . . . . . . .
        // . . . . . . . . .
        // . . . X X . . . .
        // . . . X . X . . .
        // . . . . X . . . .
        // . . . . . . . . .
        // . . . . . . . . .
        // . . . . . . . . .
        Cell[] seedCells =
        [
            new Cell { X = 3, Y = 3 },
            new Cell { X = 4, Y = 3 },
            new Cell { X = 3, Y = 4 },
            new Cell { X = 5, Y = 4 },
            new Cell { X = 4, Y = 5 },
        ];

        // pattern is 3 wide and 3 tall
        // pad 3 cells on all sides to avoid wrap-around
        // width = 3 + 3 + 3 = 9, height = 3 + 3 + 3 = 9
        // pattern offset = (3, 3)
        var generation = new Generation(
            width: 9,
            height: 9,
            liveCells: seedCells);

        var result = GenerationHelper.GetLiveCells(generation);

        Snapshot.Match(result);
    }

    [Fact]
    public void Generation_StillLife_Boat_Step()
    {
        // https://conwaylife.com/patterns/boat.rle
        // #N Boat
        // #C The only 5-cell still life.
        // x = 3, y = 3, rule = B3/S23
        // 2ob$obo$bo!
        //
        // . . . . . . . . .
        // . . . . . . . . .
        // . . . . . . . . .
        // . . . X X . . . .
        // . . . X . X . . .
        // . . . . X . . . .
        // . . . . . . . . .
        // . . . . . . . . .
        // . . . . . . . . .
        Cell[] seedCells =
        [
            new Cell { X = 3, Y = 3 },
            new Cell { X = 4, Y = 3 },
            new Cell { X = 3, Y = 4 },
            new Cell { X = 5, Y = 4 },
            new Cell { X = 4, Y = 5 },
        ];

        // pattern is 3 wide and 3 tall
        // pad 3 cells on all sides to avoid wrap-around
        // width = 3 + 3 + 3 = 9, height = 3 + 3 + 3 = 9
        // pattern offset = (3, 3)
        var generation = new Generation(
            width: 9,
            height: 9,
            liveCells: seedCells);

        var next = generation.Step();

        var result = GenerationHelper.GetLiveCells(next);

        Snapshot.Match(result);
    }

    [Fact]
    public void Generation_StillLife_Loaf_Creation()
    {
        // https://conwaylife.com/patterns/loaf.rle
        // #N Loaf
        // #C A very common 7-cell still life.
        // x = 4, y = 4, rule = B3/S23
        // b2ob$o2bo$bobo$2bo!
        //
        // . . . . . . . . . .
        // . . . . . . . . . .
        // . . . . . . . . . .
        // . . . . X X . . . .
        // . . . X . . X . . .
        // . . . . X . X . . .
        // . . . . . X . . . .
        // . . . . . . . . . .
        // . . . . . . . . . .
        // . . . . . . . . . .
        Cell[] seedCells =
        [
            new Cell { X = 4, Y = 3 },
            new Cell { X = 5, Y = 3 },
            new Cell { X = 3, Y = 4 },
            new Cell { X = 6, Y = 4 },
            new Cell { X = 4, Y = 5 },
            new Cell { X = 6, Y = 5 },
            new Cell { X = 5, Y = 6 },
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

    [Fact]
    public void Generation_StillLife_Loaf_Step()
    {
        // https://conwaylife.com/patterns/loaf.rle
        // #N Loaf
        // #C A very common 7-cell still life.
        // x = 4, y = 4, rule = B3/S23
        // b2ob$o2bo$bobo$2bo!
        //
        // . . . . . . . . . .
        // . . . . . . . . . .
        // . . . . . . . . . .
        // . . . . X X . . . .
        // . . . X . . X . . .
        // . . . . X . X . . .
        // . . . . . X . . . .
        // . . . . . . . . . .
        // . . . . . . . . . .
        // . . . . . . . . . .
        Cell[] seedCells =
        [
            new Cell { X = 4, Y = 3 },
            new Cell { X = 5, Y = 3 },
            new Cell { X = 3, Y = 4 },
            new Cell { X = 6, Y = 4 },
            new Cell { X = 4, Y = 5 },
            new Cell { X = 6, Y = 5 },
            new Cell { X = 5, Y = 6 },
        ];

        // pattern is 4 wide and 4 tall
        // pad 3 cells on all sides to avoid wrap-around
        // width = 3 + 4 + 3 = 10, height = 3 + 4 + 3 = 10
        // pattern offset = (3, 3)
        var generation = new Generation(
            width: 10,
            height: 10,
            liveCells: seedCells);

        var next = generation.Step();

        var result = GenerationHelper.GetLiveCells(next);

        Snapshot.Match(result);
    }

    [Fact]
    public void Generation_StillLife_Tub_Creation()
    {
        // https://conwaylife.com/patterns/tub.rle
        // #N Tub
        // #C A very common 4-cell still life.
        // x = 3, y = 3, rule = B3/S23
        // bob$obo$bo!
        //
        // . . . . . . . . .
        // . . . . . . . . .
        // . . . . . . . . .
        // . . . . X . . . .
        // . . . X . X . . .
        // . . . . X . . . .
        // . . . . . . . . .
        // . . . . . . . . .
        // . . . . . . . . .
        Cell[] seedCells =
        [
            new Cell { X = 4, Y = 3 },
            new Cell { X = 3, Y = 4 },
            new Cell { X = 5, Y = 4 },
            new Cell { X = 4, Y = 5 },
        ];

        // pattern is 3 wide and 3 tall
        // pad 3 cells on all sides to avoid wrap-around
        // width = 3 + 3 + 3 = 9, height = 3 + 3 + 3 = 9
        // pattern offset = (3, 3)
        var generation = new Generation(
            width: 9,
            height: 9,
            liveCells: seedCells);

        var result = GenerationHelper.GetLiveCells(generation);

        Snapshot.Match(result);
    }

    [Fact]
    public void Generation_StillLife_Tub_Step()
    {
        // https://conwaylife.com/patterns/tub.rle
        // #N Tub
        // #C A very common 4-cell still life.
        // x = 3, y = 3, rule = B3/S23
        // bob$obo$bo!
        //
        // . . . . . . . . .
        // . . . . . . . . .
        // . . . . . . . . .
        // . . . . X . . . .
        // . . . X . X . . .
        // . . . . X . . . .
        // . . . . . . . . .
        // . . . . . . . . .
        // . . . . . . . . .
        Cell[] seedCells =
        [
            new Cell { X = 4, Y = 3 },
            new Cell { X = 3, Y = 4 },
            new Cell { X = 5, Y = 4 },
            new Cell { X = 4, Y = 5 },
        ];

        // pattern is 3 wide and 3 tall
        // pad 3 cells on all sides to avoid wrap-around
        // width = 3 + 3 + 3 = 9, height = 3 + 3 + 3 = 9
        // pattern offset = (3, 3)
        var generation = new Generation(
            width: 9,
            height: 9,
            liveCells: seedCells);

        var next = generation.Step();

        var result = GenerationHelper.GetLiveCells(next);

        Snapshot.Match(result);
    }
}
