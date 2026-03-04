using System.Net;
using System.Net.Http.Json;
using Conway.Services;
using Microsoft.AspNetCore.Mvc;

namespace Conway.IntegrationTests.Features.v1.Boards;

public partial class GetBoardFinalTests
{
    [Fact]
    public async Task GetBoardFinal_Get_ReturnsNotFound()
    {
        var client = fixture.CreateClient();
        var response = await client.GetAsync($"/v1/boards/{int.MaxValue}/final");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problemDetails = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal($"Board {int.MaxValue} was not found.", problemDetails?.Detail);
    }

    [Fact]
    public async Task GetBoardFinal_Get_NonConverging_ReturnsUnprocessableEntity()
    {
        // Random seed 2 produces a 1024x1024 board at ~50% density that does not
        // converge within MaxSteps (10,000) steps. Verified empirically.
        const int width = 1024;
        const int height = 1024;
        const int seed = 2;

        var rng = new Random(seed);
        var liveCells = Enumerable
            .Range(0, width * height)
            .Where(_ => rng.NextDouble() < 0.5)
            .Select(i => new Cell { X = i % width, Y = i / width })
            .ToArray();

        var board = await fixture.SaveBoardAsync(
            width: width,
            height: height,
            liveCells: liveCells);

        var client = fixture.CreateClient();
        var response = await client.GetAsync($"/v1/boards/{board.Id}/final");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
    }
}
