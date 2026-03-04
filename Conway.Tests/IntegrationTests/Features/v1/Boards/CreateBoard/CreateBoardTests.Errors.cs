using System.Net;
using System.Net.Http.Json;
using Conway.Features.v1.Boards;

namespace Conway.IntegrationTests.Features.v1.Boards;

public partial class CreateBoardTests
{
    [Fact]
    public async Task CreateBoard_Post_HeightAboveMaximum_ReturnsBadRequest()
    {
        var client = fixture.CreateClient();
        var request = new CreateBoardRequest(Width: 3, Height: 1025, Pattern: null);

        var response = await client.PostAsJsonAsync("/v1/boards", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateBoard_Post_HeightBelowMinimum_ReturnsBadRequest()
    {
        var client = fixture.CreateClient();
        var request = new CreateBoardRequest(Width: 3, Height: 2, Pattern: null);

        var response = await client.PostAsJsonAsync("/v1/boards", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateBoard_Post_LineExceedsWidth_ReturnsBadRequest()
    {
        var client = fixture.CreateClient();
        var request = new CreateBoardRequest(Width: 3, Height: 3, Pattern: "4o!");

        var response = await client.PostAsJsonAsync("/v1/boards", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateBoard_Post_MissingEndOfPattern_ReturnsBadRequest()
    {
        var client = fixture.CreateClient();
        var request = new CreateBoardRequest(Width: 3, Height: 3, Pattern: "3o$3o$");

        var response = await client.PostAsJsonAsync("/v1/boards", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateBoard_Post_TooFewLines_ReturnsBadRequest()
    {
        var client = fixture.CreateClient();
        var request = new CreateBoardRequest(Width: 3, Height: 3, Pattern: "3o!");

        var response = await client.PostAsJsonAsync("/v1/boards", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateBoard_Post_TooManyLines_ReturnsBadRequest()
    {
        var client = fixture.CreateClient();
        var request = new CreateBoardRequest(Width: 3, Height: 3, Pattern: "3o$3o$3o$3o!");

        var response = await client.PostAsJsonAsync("/v1/boards", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateBoard_Post_UnexpectedTag_ReturnsBadRequest()
    {
        var client = fixture.CreateClient();
        var request = new CreateBoardRequest(Width: 3, Height: 3, Pattern: "3o|3o!");

        var response = await client.PostAsJsonAsync("/v1/boards", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateBoard_Post_WidthAboveMaximum_ReturnsBadRequest()
    {
        var client = fixture.CreateClient();
        var request = new CreateBoardRequest(Width: 1025, Height: 3, Pattern: null);

        var response = await client.PostAsJsonAsync("/v1/boards", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateBoard_Post_WidthBelowMinimum_ReturnsBadRequest()
    {
        var client = fixture.CreateClient();
        var request = new CreateBoardRequest(Width: 2, Height: 3, Pattern: null);

        var response = await client.PostAsJsonAsync("/v1/boards", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
