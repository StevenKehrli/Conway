using System.Net;
using System.Net.Http.Json;
using Conway.Features.v1.Boards;
using Conway.Services;

namespace Conway.IntegrationTests.Features.v1.Boards;

public partial class GetBoardFinalTests
{
    [Fact]
    public async Task GetBoardFinal_Get_Blinker_ReturnsOscillator()
    {
        // https://conwaylife.com/patterns/blinker.rle
        // #N Blinker
        // #O John Conway
        // #C The smallest and most common oscillator.
        // x = 3, y = 1, rule = B3/S23
        // 3o!
        // period = 2; MaxSteps = 10_000 >> period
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
        var response = await client.GetAsync($"/v1/boards/{board.Id}/final");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<BoardResponse>();
        Assert.NotNull(result);
        Assert.Equal(BoardOutcome.Oscillator, result.Outcome);
        Assert.Equal(2, result.StepCount);
    }

    [Fact]
    public async Task GetBoardFinal_Get_Block_ReturnsStillLife()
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
        var response = await client.GetAsync($"/v1/boards/{board.Id}/final");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<BoardResponse>();
        Assert.NotNull(result);
        Assert.Equal(BoardOutcome.StillLife, result.Outcome);
        Assert.Equal(1, result.StepCount);
    }

    [Fact]
    public async Task GetBoardFinal_Get_Glider_ReturnsOscillator()
    {
        // https://conwaylife.com/patterns/glider.rle
        // #N Glider
        // #O Richard K. Guy
        // #C The smallest, most common spaceship.
        // x = 3, y = 3, rule = B3/S23
        // bob$2bo$3o!
        // on a 10x10 toroidal board, the glider moves (+1,+1) every 4 steps and returns
        // to its initial position after 10 diagonal moves = 40 steps; MaxSteps = 10_000 >> period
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
        var response = await client.GetAsync($"/v1/boards/{board.Id}/final");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<BoardResponse>();
        Assert.NotNull(result);
        Assert.Equal(BoardOutcome.Oscillator, result.Outcome);
        Assert.Equal(40, result.StepCount);
    }
}
