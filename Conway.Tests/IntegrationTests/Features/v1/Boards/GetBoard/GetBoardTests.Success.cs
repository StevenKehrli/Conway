using System.Net;
using System.Net.Http.Json;
using Conway.Features.v1.Boards;
using Conway.Services;

namespace Conway.IntegrationTests.Features.v1.Boards;

public partial class GetBoardTests
{
    [Fact]
    public async Task GetBoard_Get_Blinker_MaxStepsExceedPeriod_ReturnsOscillator()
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
        var board = await fixture.SaveBoardAsync(
            width: 9,
            height: 7,
            liveCells: seedCells);

        var client = fixture.CreateClient();
        var response = await client.GetAsync($"/v1/boards/{board.Id}?steps=4");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<BoardResponse>();
        Assert.NotNull(result);
        Assert.Equal(BoardOutcome.Oscillator, result.Outcome);
        Assert.Equal(2, result.StepCount);
    }

    [Fact]
    public async Task GetBoard_Get_Blinker_MaxStepsLessThanPeriod_ReturnsNullOutcome()
    {
        // https://conwaylife.com/patterns/blinker.rle
        // period = 2; maxSteps = 1 exits before the pattern repeats
        Cell[] seedCells =
        [
            new Cell { X = 3, Y = 3 },
            new Cell { X = 4, Y = 3 },
            new Cell { X = 5, Y = 3 },
        ];

        var board = await fixture.SaveBoardAsync(
            width: 9,
            height: 7,
            liveCells: seedCells);

        var client = fixture.CreateClient();
        var response = await client.GetAsync($"/v1/boards/{board.Id}?steps=1");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<BoardResponse>();
        Assert.NotNull(result);
        Assert.Null(result.Outcome);
        Assert.Equal(1, result.StepCount);
    }

    [Fact]
    public async Task GetBoard_Get_Block_ReturnsStillLife()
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
        var board = await fixture.SaveBoardAsync(
            width: 8,
            height: 8,
            liveCells: seedCells);

        var client = fixture.CreateClient();
        var response = await client.GetAsync($"/v1/boards/{board.Id}?steps=10");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<BoardResponse>();
        Assert.NotNull(result);
        Assert.Equal(BoardOutcome.StillLife, result.Outcome);
        Assert.Equal(1, result.StepCount);
    }

    [Fact]
    public async Task GetBoard_Get_Glider_MaxStepsExceedPeriod_ReturnsOscillator()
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
        var board = await fixture.SaveBoardAsync(
            width: 10,
            height: 10,
            liveCells: seedCells);

        var client = fixture.CreateClient();
        var response = await client.GetAsync($"/v1/boards/{board.Id}?steps=80");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<BoardResponse>();
        Assert.NotNull(result);
        Assert.Equal(BoardOutcome.Oscillator, result.Outcome);
        Assert.Equal(40, result.StepCount);
    }

    [Fact]
    public async Task GetBoard_Get_Glider_MaxStepsLessThanPeriod_ReturnsNullOutcome()
    {
        // https://conwaylife.com/patterns/glider.rle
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

        var board = await fixture.SaveBoardAsync(
            width: 10,
            height: 10,
            liveCells: seedCells);

        var client = fixture.CreateClient();
        var response = await client.GetAsync($"/v1/boards/{board.Id}?steps=5");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<BoardResponse>();
        Assert.NotNull(result);
        Assert.Null(result.Outcome);
        Assert.Equal(5, result.StepCount);
    }

    [Fact]
    public async Task GetBoard_Get_NullSteps_ReturnsBoardAsStored()
    {
        var board = await fixture.SaveBoardAsync(
            width: 3,
            height: 3);

        var client = fixture.CreateClient();
        var response = await client.GetAsync($"/v1/boards/{board.Id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<BoardResponse>();
        Assert.NotNull(result);
        Assert.Equal(board.Id, result.Id);
        Assert.Equal(board.Width, result.Width);
        Assert.Equal(board.Height, result.Height);
        Assert.Equal(board.Pattern, result.Pattern);
        Assert.Null(result.StepCount);
        Assert.Null(result.Outcome);
    }

    [Fact]
    public async Task GetBoard_Get_ZeroSteps_ReturnsBoardAsStored()
    {
        // block at positions (3,3)-(4,4)
        Cell[] seedCells =
        [
            new Cell { X = 3, Y = 3 },
            new Cell { X = 4, Y = 3 },
            new Cell { X = 3, Y = 4 },
            new Cell { X = 4, Y = 4 },
        ];

        var board = await fixture.SaveBoardAsync(
            width: 8,
            height: 8,
            liveCells: seedCells);

        var client = fixture.CreateClient();
        var response = await client.GetAsync($"/v1/boards/{board.Id}?steps=0");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<BoardResponse>();
        Assert.NotNull(result);
        Assert.Equal(board.Id, result.Id);
        Assert.Equal(board.Pattern, result.Pattern);
        Assert.Null(result.StepCount);
        Assert.Null(result.Outcome);
    }
}
