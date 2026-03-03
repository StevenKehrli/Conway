using Conway.Services;
using Snapshooter;
using Snapshooter.Xunit;

namespace Conway.UnitTests.Services;

public partial class GenerationTests
{
    [Fact]
    public void Generation_Wrap_Beacon_Corner_Creation()
    {
        // Beacon at the corner: two 2x2 blocks whose shared diagonal crosses
        // the board corner, connecting (5,5) to (0,0) via corner wrap.
        //
        // . X . . . .
        // X X . . . .
        // . . . . . .
        // . . . . . .
        // . . . . X X
        // . . . . X .
        //
        // (0,0)↔(5,5) missing inner corners, adjacent via corner wrap
        Cell[] seedCells =
        [
            new Cell { X = 1, Y = 0 },
            new Cell { X = 0, Y = 1 },
            new Cell { X = 1, Y = 1 },
            new Cell { X = 4, Y = 4 },
            new Cell { X = 5, Y = 4 },
            new Cell { X = 4, Y = 5 },
        ];

        var generation = new Generation(
            width: 6,
            height: 6,
            liveCells: seedCells);

        var result = GenerationHelper.GetLiveCells(generation);

        Snapshot.Match(result);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void Generation_Wrap_Beacon_Corner_Step(int stepCount)
    {
        // Beacon at the corner: two 2x2 blocks whose shared diagonal crosses
        // the board corner, connecting (5,5) to (0,0) via corner wrap.
        //
        // . X . . . .
        // X X . . . .
        // . . . . . .
        // . . . . . .
        // . . . . X X
        // . . . . X .
        //
        // (0,0)↔(5,5) missing inner corners, adjacent via corner wrap
        Cell[] seedCells =
        [
            new Cell { X = 1, Y = 0 },
            new Cell { X = 0, Y = 1 },
            new Cell { X = 1, Y = 1 },
            new Cell { X = 4, Y = 4 },
            new Cell { X = 5, Y = 4 },
            new Cell { X = 4, Y = 5 },
        ];

        var generation = new Generation(
            width: 6,
            height: 6,
            liveCells: seedCells);

        var next = generation.Step(stepCount: stepCount);

        var result = GenerationHelper.GetLiveCells(next);

        Snapshot.Match(result, SnapshotNameExtension.Create(stepCount.ToString("D2")));
    }

    [Fact]
    public void Generation_Wrap_Block_Corner_Creation()
    {
        // Block placed at all four corners simultaneously via toroidal wrap.
        // Each cell has exactly 3 live neighbours through horizontal, vertical,
        // and diagonal corner wrapping — forming a valid still life.
        //
        // X . . X
        // . . . .
        // . . . .
        // X . . X
        //
        // (0,0)↔(3,0) adjacent via horizontal wrap
        // (0,3)↔(3,3) adjacent via horizontal wrap
        // (0,0)↔(0,3) adjacent via vertical wrap
        // (3,0)↔(3,3) adjacent via vertical wrap
        Cell[] seedCells =
        [
            new Cell { X = 0, Y = 0 },
            new Cell { X = 3, Y = 0 },
            new Cell { X = 0, Y = 3 },
            new Cell { X = 3, Y = 3 },
        ];

        var generation = new Generation(
            width: 4,
            height: 4,
            liveCells: seedCells);

        var result = GenerationHelper.GetLiveCells(generation);

        Snapshot.Match(result);
    }

    [Theory]
    [InlineData(1)]
    public void Generation_Wrap_Block_Corner_Step(int stepCount)
    {
        // Block placed at all four corners simultaneously via toroidal wrap.
        // Each cell has exactly 3 live neighbours through horizontal, vertical,
        // and diagonal corner wrapping — forming a valid still life.
        //
        // X . . X
        // . . . .
        // . . . .
        // X . . X
        //
        // (0,0)↔(3,0) adjacent via horizontal wrap
        // (0,3)↔(3,3) adjacent via horizontal wrap
        // (0,0)↔(0,3) adjacent via vertical wrap
        // (3,0)↔(3,3) adjacent via vertical wrap
        Cell[] seedCells =
        [
            new Cell { X = 0, Y = 0 },
            new Cell { X = 3, Y = 0 },
            new Cell { X = 0, Y = 3 },
            new Cell { X = 3, Y = 3 },
        ];

        var generation = new Generation(
            width: 4,
            height: 4,
            liveCells: seedCells);

        var next = generation.Step(stepCount: stepCount);

        var result = GenerationHelper.GetLiveCells(next);

        Snapshot.Match(result, SnapshotNameExtension.Create(stepCount.ToString("D2")));
    }

    [Fact]
    public void Generation_Wrap_Glider_Creation()
    {
        // Glider on a 5×5 toroidal board.
        // Moves (+1,+1) every 4 steps; returns to exact starting position after 20 steps.
        //
        // . X . . .
        // . . X . .
        // X X X . .
        // . . . . .
        // . . . . .
        Cell[] seedCells =
        [
            new Cell { X = 1, Y = 0 },
            new Cell { X = 2, Y = 1 },
            new Cell { X = 0, Y = 2 },
            new Cell { X = 1, Y = 2 },
            new Cell { X = 2, Y = 2 },
        ];

        var generation = new Generation(
            width: 5,
            height: 5,
            liveCells: seedCells);

        var result = GenerationHelper.GetLiveCells(generation);

        Snapshot.Match(result);
    }

    [Theory]
    [InlineData(4)]
    [InlineData(8)]
    [InlineData(12)]
    [InlineData(16)]
    [InlineData(20)]
    public void Generation_Wrap_Glider_Step(int stepCount)
    {
        // Glider on a 5×5 toroidal board.
        // Moves (+1,+1) every 4 steps; returns to exact starting position after 20 steps.
        //
        // Step 00:          Step 12 (corner straddle):
        // . X . . .         X . . X X
        // . . X . .         . . . . .
        // X X X . .         . . . . .
        // . . . . .         . . . . X
        // . . . . .         X . . . .
        Cell[] seedCells =
        [
            new Cell { X = 1, Y = 0 },
            new Cell { X = 2, Y = 1 },
            new Cell { X = 0, Y = 2 },
            new Cell { X = 1, Y = 2 },
            new Cell { X = 2, Y = 2 },
        ];

        var generation = new Generation(
            width: 5,
            height: 5,
            liveCells: seedCells);

        var next = generation.Step(stepCount: stepCount);

        var result = GenerationHelper.GetLiveCells(next);

        Snapshot.Match(result, SnapshotNameExtension.Create(stepCount.ToString("D2")));
    }
}
