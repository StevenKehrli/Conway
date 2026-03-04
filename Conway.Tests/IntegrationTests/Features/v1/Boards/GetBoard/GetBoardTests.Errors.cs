using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;

namespace Conway.IntegrationTests.Features.v1.Boards;

public partial class GetBoardTests
{
    [Fact]
    public async Task GetBoard_Get_NegativeSteps_ReturnsBadRequest()
    {
        var board = await fixture.SaveBoardAsync(
            width: 3,
            height: 3);

        var client = fixture.CreateClient();
        var response = await client.GetAsync($"/v1/boards/{board.Id}?steps=-1");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetBoard_Get_ReturnsNotFound()
    {
        var client = fixture.CreateClient();
        var response = await client.GetAsync($"/v1/boards/{int.MaxValue}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problemDetails = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal($"Board {int.MaxValue} was not found.", problemDetails?.Detail);
    }
}
