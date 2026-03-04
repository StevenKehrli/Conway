using System.Net;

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
    }
}
