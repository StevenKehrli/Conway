using Conway.Features.v1.Boards;

namespace Conway.UnitTests.Features.v1.Boards;

public partial class CreateBoardTests
{
    [Fact]
    public async Task CreateBoard_HandleAsync_ThrowsFormatException_LineExceedsWidth()
    {
        var request = new CreateBoardRequest(
            Width: 2,
            Height: 1,
            Pattern: "3o!");

        await Assert.ThrowsAsync<FormatException>(() =>
            CreateBoard.HandleAsync(
                repository: fixture.BoardRepository,
                request: request,
                cancellationToken: CancellationToken.None));
    }

    [Fact]
    public async Task CreateBoard_HandleAsync_ThrowsFormatException_MissingEndOfPattern()
    {
        var request = new CreateBoardRequest(
            Width: 3,
            Height: 2,
            Pattern: "3o$3o$");

        await Assert.ThrowsAsync<FormatException>(() =>
            CreateBoard.HandleAsync(
                repository: fixture.BoardRepository,
                request: request,
                cancellationToken: CancellationToken.None));
    }

    [Fact]
    public async Task CreateBoard_HandleAsync_ThrowsFormatException_TooFewLines()
    {
        var request = new CreateBoardRequest(
            Width: 3,
            Height: 2,
            Pattern: "3o!");

        await Assert.ThrowsAsync<FormatException>(() =>
            CreateBoard.HandleAsync(
                repository: fixture.BoardRepository,
                request: request,
                cancellationToken: CancellationToken.None));
    }

    [Fact]
    public async Task CreateBoard_HandleAsync_ThrowsFormatException_TooManyLines()
    {
        var request = new CreateBoardRequest(
            Width: 3,
            Height: 1,
            Pattern: "3o$3o!");

        await Assert.ThrowsAsync<FormatException>(() =>
            CreateBoard.HandleAsync(
                repository: fixture.BoardRepository,
                request: request,
                cancellationToken: CancellationToken.None));
    }

    [Fact]
    public async Task CreateBoard_HandleAsync_ThrowsFormatException_UnexpectedTag()
    {
        var request = new CreateBoardRequest(
            Width: 3,
            Height: 2,
            Pattern: "3o|3o!");

        await Assert.ThrowsAsync<FormatException>(() =>
            CreateBoard.HandleAsync(
                repository: fixture.BoardRepository,
                request: request,
                cancellationToken: CancellationToken.None));
    }
}
