using Conway.Services;

namespace Conway.UnitTests.Services;

public class SimulatorTests
{
    [Fact]
    public void Simulator_Run_CancelledToken_ThrowsOperationCanceledException()
    {
        var generation = BoolArrayGeneration.Create(
            width: 3,
            height: 3,
            liveCells: [new Cell { X = 1, Y = 1 }]);

        using var cts = new CancellationTokenSource();
        cts.Cancel();

        Assert.Throws<OperationCanceledException>(() =>
            Simulator.Run(generation: generation, maxSteps: 100, cancellationToken: cts.Token));
    }


    [Fact]
    public void Simulator_Run_Blinker_MaxStepsExceedPeriod_ReturnsOscillator()
    {
        // https://conwaylife.com/patterns/blinker.rle
        // #N Blinker
        // #O John Conway
        // #C The smallest and most common oscillator.
        // x = 3, y = 1, rule = B3/S23
        // 3o!
        // period = 2; maxSteps = 4 (2x period); detected at step 2 when pattern matches step 0
        Cell[] seedCells =
        [
            new Cell { X = 3, Y = 3 },
            new Cell { X = 4, Y = 3 },
            new Cell { X = 5, Y = 3 },
        ];

        // pattern is 3 wide and 1 tall
        // pad 3 cells on all sides to avoid wrap-around
        // width = 3 + 3 + 3 = 9, height = 3 + 1 + 3 = 7
        var generation = BoolArrayGeneration.Create(
            width: 9,
            height: 7,
            liveCells: seedCells);

        var result = Simulator.Run(
            generation: generation,
            maxSteps: 4);

        Assert.Equal(2, result.Period);
        Assert.Equal(2, result.FinalStepCount);
    }

    [Fact]
    public void Simulator_Run_Blinker_MaxStepsLessThanPeriod_ReturnsNullOutcome()
    {
        // https://conwaylife.com/patterns/blinker.rle
        // #N Blinker
        // #O John Conway
        // #C The smallest and most common oscillator.
        // x = 3, y = 1, rule = B3/S23
        // 3o!
        // period = 2; maxSteps = 1 exits before the pattern repeats
        Cell[] seedCells =
        [
            new Cell { X = 3, Y = 3 },
            new Cell { X = 4, Y = 3 },
            new Cell { X = 5, Y = 3 },
        ];

        // pattern is 3 wide and 1 tall
        // pad 3 cells on all sides to avoid wrap-around
        // width = 3 + 3 + 3 = 9, height = 3 + 1 + 3 = 7
        var generation = BoolArrayGeneration.Create(
            width: 9,
            height: 7,
            liveCells: seedCells);

        var result = Simulator.Run(
            generation: generation,
            maxSteps: 1);

        Assert.Null(result.Period);
        Assert.Equal(1, result.FinalStepCount);
    }

    [Fact]
    public void Simulator_Run_Block_ReturnsStillLife()
    {
        // https://conwaylife.com/patterns/block.rle
        // #N Block
        // #C An extremely common 4-cell still life.
        // x = 2, y = 2, rule = B3/S23
        // 2o$2o!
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
        var generation = BoolArrayGeneration.Create(
            width: 8,
            height: 8,
            liveCells: seedCells);

        var result = Simulator.Run(
            generation: generation,
            maxSteps: 10);

        Assert.Equal(1, result.Period);
        Assert.Equal(1, result.FinalStepCount);
    }

    [Fact]
    public void Simulator_Run_EmptyBoard_ReturnsExtinct()
    {
        // an empty board is already extinct before any steps are taken
        var generation = BoolArrayGeneration.Create(
            width: 3,
            height: 3,
            liveCells: []);

        var result = Simulator.Run(
            generation: generation,
            maxSteps: 10);

        Assert.True(result.IsExtinct);
        Assert.Null(result.Period);
        Assert.Equal(0, result.FinalStepCount);
    }

    [Fact]
    public void Simulator_Run_Glider_MaxStepsExceedPeriod_ReturnsOscillator()
    {
        // https://conwaylife.com/patterns/glider.rle
        // #N Glider
        // #O Richard K. Guy
        // #C The smallest, most common spaceship.
        // x = 3, y = 3, rule = B3/S23
        // bob$2bo$3o!
        // on a 10x10 toroidal board, the glider moves (+1,+1) every 4 steps and returns
        // to its initial position after 10 diagonal moves = 40 steps; maxSteps = 80 (2x period)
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
        var generation = BoolArrayGeneration.Create(
            width: 10,
            height: 10,
            liveCells: seedCells);

        var result = Simulator.Run(
            generation: generation,
            maxSteps: 80);

        Assert.Equal(40, result.Period);
        Assert.Equal(40, result.FinalStepCount);
    }

    [Fact]
    public void Simulator_Run_Glider_MaxStepsLessThanPeriod_ReturnsNullOutcome()
    {
        // https://conwaylife.com/patterns/glider.rle
        // #N Glider
        // #O Richard K. Guy
        // #C The smallest, most common spaceship.
        // x = 3, y = 3, rule = B3/S23
        // bob$2bo$3o!
        // on a 10x10 toroidal board, the glider returns to its initial position after 40 steps;
        // maxSteps = 5 exits before the pattern repeats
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
        var generation = BoolArrayGeneration.Create(
            width: 10,
            height: 10,
            liveCells: seedCells);

        var result = Simulator.Run(
            generation: generation,
            maxSteps: 5);

        Assert.Null(result.Period);
        Assert.Equal(5, result.FinalStepCount);
    }

    [Fact]
    public void Simulator_Run_SingleCell_ReturnsExtinct()
    {
        // a single live cell has no live neighbors and dies after one step
        var generation = BoolArrayGeneration.Create(
            width: 3,
            height: 3,
            liveCells: [new Cell { X = 1, Y = 1 }]);

        var result = Simulator.Run(
            generation: generation,
            maxSteps: 10);

        Assert.True(result.IsExtinct);
        Assert.Null(result.Period);
        Assert.Equal(1, result.FinalStepCount);
    }
}
