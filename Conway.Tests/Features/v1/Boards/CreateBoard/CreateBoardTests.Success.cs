using Conway.Features.v1.Boards;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Conway.UnitTests.Features.v1.Boards;

public partial class CreateBoardTests
{
    [Fact]
    public async Task CreateBoard_HandleAsync_ReturnsCreated_AllProperties()
    {
        var request = new CreateBoardRequest(
            Width: 3,
            Height: 3,
            Pattern: "bob$2bo$3o!",
            Name: "Glider",
            Origin: "Richard K. Guy",
            Comments: "The most common spaceship.");

        var result = await CreateBoard.HandleAsync(
            repository: fixture.BoardRepository,
            request: request,
            cancellationToken: CancellationToken.None);

        var created = Assert.IsType<Created<BoardResponse>>(result);
        Assert.Equal(201, created.StatusCode);
        Assert.NotNull(created.Value);
        Assert.Equal(3, created.Value.Width);
        Assert.Equal(3, created.Value.Height);
        Assert.Equal("bob$2bo$3o!", created.Value.Pattern);
        Assert.Equal("Glider", created.Value.Name);
        Assert.Equal("Richard K. Guy", created.Value.Origin);
        Assert.Equal("The most common spaceship.", created.Value.Comments);
        Assert.Null(created.Value.StepCount);
        Assert.Null(created.Value.Outcome);
    }

    [Fact]
    public async Task CreateBoard_HandleAsync_ReturnsCreated_MinimalProperties()
    {
        var request = new CreateBoardRequest(
            Width: 3,
            Height: 3,
            Pattern: null);

        var result = await CreateBoard.HandleAsync(
            repository: fixture.BoardRepository,
            request: request,
            cancellationToken: CancellationToken.None);

        var created = Assert.IsType<Created<BoardResponse>>(result);
        Assert.Equal(201, created.StatusCode);
        Assert.NotNull(created.Value);
        Assert.Equal(3, created.Value.Width);
        Assert.Equal(3, created.Value.Height);
        Assert.Null(created.Value.Pattern);
        Assert.Null(created.Value.Name);
        Assert.Null(created.Value.Origin);
        Assert.Null(created.Value.Comments);
        Assert.Null(created.Value.StepCount);
        Assert.Null(created.Value.Outcome);
    }

    [Fact]
    public async Task CreateBoard_HandleAsync_ReturnsCreated_NullPattern()
    {
        var request = new CreateBoardRequest(
            Width: 4,
            Height: 4,
            Pattern: null);

        var result = await CreateBoard.HandleAsync(
            repository: fixture.BoardRepository,
            request: request,
            cancellationToken: CancellationToken.None);

        var created = Assert.IsType<Created<BoardResponse>>(result);
        Assert.NotNull(created.Value);
        Assert.Null(created.Value.Pattern);
    }

    [Fact]
    public async Task CreateBoard_HandleAsync_ReturnsCreated_TrailingBlankRows()
    {
        // trailing blank rows are implicit — a pattern shorter than the board height is valid
        var request = new CreateBoardRequest(
            Width: 3,
            Height: 3,
            Pattern: "3o!");

        var result = await CreateBoard.HandleAsync(
            repository: fixture.BoardRepository,
            request: request,
            cancellationToken: CancellationToken.None);

        Assert.IsType<Created<BoardResponse>>(result);
    }
}
