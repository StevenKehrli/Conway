using Conway.Features.v1.Boards;
using Conway.Models;
using Conway.Services;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Conway.UnitTests.Features.v1.Boards;

public partial class GetBoardTests
{
    [Fact]
    public async Task GetBoard_HandleAsync_NullSteps_ReturnsBoardAsStored()
    {
        var entity = await fixture.SaveBoardAsync(
            width: 3,
            height: 3);

        var result = await GetBoard.HandleAsync(
            id: entity.Id,
            steps: null,
            repository: fixture.BoardRepository,
            cancellationToken: CancellationToken.None);

        var ok = Assert.IsType<Ok<BoardResponse>>(result);
        Assert.NotNull(ok.Value);
        Assert.Equal(entity.Id, ok.Value.Id);
        Assert.Equal(entity.Width, ok.Value.Width);
        Assert.Equal(entity.Height, ok.Value.Height);
        Assert.Equal(entity.Pattern, ok.Value.Pattern);
        Assert.Null(ok.Value.StepCount);
        Assert.Null(ok.Value.Outcome);
    }

    [Fact]
    public async Task GetBoard_HandleAsync_ZeroSteps_ReturnsBoardAsStored()
    {
        // block at positions (3,3)-(4,4)
        Cell[] seedCells =
        [
            new Cell { X = 3, Y = 3 },
            new Cell { X = 4, Y = 3 },
            new Cell { X = 3, Y = 4 },
            new Cell { X = 4, Y = 4 },
        ];

        var entity = await fixture.SaveBoardAsync(
            width: 8,
            height: 8,
            liveCells: seedCells);

        var result = await GetBoard.HandleAsync(
            id: entity.Id,
            steps: 0,
            repository: fixture.BoardRepository,
            cancellationToken: CancellationToken.None);

        var ok = Assert.IsType<Ok<BoardResponse>>(result);
        Assert.NotNull(ok.Value);
        Assert.Equal(entity.Id, ok.Value.Id);
        Assert.Equal(entity.Pattern, ok.Value.Pattern);
        Assert.Null(ok.Value.StepCount);
        Assert.Null(ok.Value.Outcome);
    }

    [Fact]
    public async Task GetBoard_HandleAsync_Block_ReturnsStillLife()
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
        var entity = await fixture.SaveBoardAsync(
            width: 8,
            height: 8,
            liveCells: seedCells);

        var result = await GetBoard.HandleAsync(
            id: entity.Id,
            steps: 10,
            repository: fixture.BoardRepository,
            cancellationToken: CancellationToken.None);

        var ok = Assert.IsType<Ok<BoardResponse>>(result);
        Assert.NotNull(ok.Value);
        Assert.Equal(BoardOutcome.StillLife, ok.Value.Outcome);
        Assert.Equal(1, ok.Value.StepCount);
    }

    [Fact]
    public async Task GetBoard_HandleAsync_Blinker_MaxStepsLessThanPeriod_ReturnsNullOutcome()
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
        var entity = await fixture.SaveBoardAsync(
            width: 9,
            height: 7,
            liveCells: seedCells);

        var result = await GetBoard.HandleAsync(
            id: entity.Id,
            steps: 1,
            repository: fixture.BoardRepository,
            cancellationToken: CancellationToken.None);

        var ok = Assert.IsType<Ok<BoardResponse>>(result);
        Assert.NotNull(ok.Value);
        Assert.Null(ok.Value.Outcome);
        Assert.Equal(1, ok.Value.StepCount);
    }

    [Fact]
    public async Task GetBoard_HandleAsync_Blinker_MaxStepsExceedPeriod_ReturnsOscillator()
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
        var entity = await fixture.SaveBoardAsync(
            width: 9,
            height: 7,
            liveCells: seedCells);

        var result = await GetBoard.HandleAsync(
            id: entity.Id,
            steps: 4,
            repository: fixture.BoardRepository,
            cancellationToken: CancellationToken.None);

        var ok = Assert.IsType<Ok<BoardResponse>>(result);
        Assert.NotNull(ok.Value);
        Assert.Equal(BoardOutcome.Oscillator, ok.Value.Outcome);
        Assert.Equal(2, ok.Value.StepCount);
    }

    [Fact]
    public async Task GetBoard_HandleAsync_Glider_MaxStepsLessThanPeriod_ReturnsNullOutcome()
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
        var entity = await fixture.SaveBoardAsync(
            width: 10,
            height: 10,
            liveCells: seedCells);

        var result = await GetBoard.HandleAsync(
            id: entity.Id,
            steps: 5,
            repository: fixture.BoardRepository,
            cancellationToken: CancellationToken.None);

        var ok = Assert.IsType<Ok<BoardResponse>>(result);
        Assert.NotNull(ok.Value);
        Assert.Null(ok.Value.Outcome);
        Assert.Equal(5, ok.Value.StepCount);
    }

    [Fact]
    public async Task GetBoard_HandleAsync_Glider_MaxStepsExceedPeriod_ReturnsOscillator()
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
        var entity = await fixture.SaveBoardAsync(
            width: 10,
            height: 10,
            liveCells: seedCells);

        var result = await GetBoard.HandleAsync(
            id: entity.Id,
            steps: 80,
            repository: fixture.BoardRepository,
            cancellationToken: CancellationToken.None);

        var ok = Assert.IsType<Ok<BoardResponse>>(result);
        Assert.NotNull(ok.Value);
        Assert.Equal(BoardOutcome.Oscillator, ok.Value.Outcome);
        Assert.Equal(40, ok.Value.StepCount);
    }

}
