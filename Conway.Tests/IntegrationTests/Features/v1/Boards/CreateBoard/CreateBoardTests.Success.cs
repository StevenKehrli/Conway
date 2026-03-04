using System.Net;
using System.Net.Http.Json;
using Conway.Features.v1.Boards;

namespace Conway.IntegrationTests.Features.v1.Boards;

public partial class CreateBoardTests
{
    [Fact]
    public async Task CreateBoard_Post_ReturnsCreated_AllProperties()
    {
        var client = fixture.CreateClient();
        var request = new CreateBoardRequest(
            Width: 3,
            Height: 3,
            Pattern: "bob$2bo$3o!",
            Name: "Glider",
            Origin: "Richard K. Guy",
            Comments: "The most common spaceship.");

        var response = await client.PostAsJsonAsync("/v1/boards", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var board = await response.Content.ReadFromJsonAsync<BoardResponse>();
        Assert.NotNull(board);
        Assert.Equal(3, board.Width);
        Assert.Equal(3, board.Height);
        Assert.Equal("bob$2bo$3o!", board.Pattern);
        Assert.Equal("Glider", board.Name);
        Assert.Equal("Richard K. Guy", board.Origin);
        Assert.Equal("The most common spaceship.", board.Comments);
        Assert.Null(board.StepCount);
        Assert.Null(board.Outcome);
    }

    [Fact]
    public async Task CreateBoard_Post_ReturnsCreated_MinimalProperties()
    {
        var client = fixture.CreateClient();
        var request = new CreateBoardRequest(
            Width: 3,
            Height: 3,
            Pattern: null);

        var response = await client.PostAsJsonAsync("/v1/boards", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var board = await response.Content.ReadFromJsonAsync<BoardResponse>();
        Assert.NotNull(board);
        Assert.Equal(3, board.Width);
        Assert.Equal(3, board.Height);
        Assert.Null(board.Pattern);
        Assert.Null(board.Name);
        Assert.Null(board.Origin);
        Assert.Null(board.Comments);
        Assert.Null(board.StepCount);
        Assert.Null(board.Outcome);
    }

    [Fact]
    public async Task CreateBoard_Post_ReturnsCreated_NullPattern()
    {
        var client = fixture.CreateClient();
        var request = new CreateBoardRequest(
            Width: 4,
            Height: 4,
            Pattern: null);

        var response = await client.PostAsJsonAsync("/v1/boards", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var board = await response.Content.ReadFromJsonAsync<BoardResponse>();
        Assert.NotNull(board);
        Assert.Null(board.Pattern);
    }

    [Fact]
    public async Task CreateBoard_Post_ReturnsCreated_TrailingBlankRows()
    {
        // trailing blank rows are implicit — a pattern shorter than the board height is valid
        var client = fixture.CreateClient();
        var request = new CreateBoardRequest(Width: 3, Height: 3, Pattern: "3o!");

        var response = await client.PostAsJsonAsync("/v1/boards", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }
}
