using Conway.Features.v1.Boards;

namespace Conway.UnitTests.Features.v1.Boards;

public partial class CreateBoardTests
{
    [Fact]
    public async Task CreateBoard_HandleAsync_HeightAboveMaximum_ThrowsArgumentOutOfRangeException()
    {
        var request = new CreateBoardRequest(
            Width: 3,
            Height: 1025,
            Pattern: null);

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            CreateBoard.HandleAsync(
                repository: fixture.BoardRepository,
                request: request,
                cancellationToken: CancellationToken.None));
    }

    [Fact]
    public async Task CreateBoard_HandleAsync_HeightBelowMinimum_ThrowsArgumentOutOfRangeException()
    {
        var request = new CreateBoardRequest(
            Width: 3,
            Height: 2,
            Pattern: null);

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            CreateBoard.HandleAsync(
                repository: fixture.BoardRepository,
                request: request,
                cancellationToken: CancellationToken.None));
    }

    [Fact]
    public async Task CreateBoard_HandleAsync_LineExceedsWidth_ThrowsFormatException()
    {
        var request = new CreateBoardRequest(
            Width: 3,
            Height: 3,
            Pattern: "4o!");

        await Assert.ThrowsAsync<FormatException>(() =>
            CreateBoard.HandleAsync(
                repository: fixture.BoardRepository,
                request: request,
                cancellationToken: CancellationToken.None));
    }

    [Fact]
    public async Task CreateBoard_HandleAsync_MissingEndOfPattern_ThrowsFormatException()
    {
        var request = new CreateBoardRequest(
            Width: 3,
            Height: 3,
            Pattern: "3o$3o$");

        await Assert.ThrowsAsync<FormatException>(() =>
            CreateBoard.HandleAsync(
                repository: fixture.BoardRepository,
                request: request,
                cancellationToken: CancellationToken.None));
    }

    [Fact]
    public async Task CreateBoard_HandleAsync_TooFewLines_ThrowsFormatException()
    {
        var request = new CreateBoardRequest(
            Width: 3,
            Height: 3,
            Pattern: "3o!");

        await Assert.ThrowsAsync<FormatException>(() =>
            CreateBoard.HandleAsync(
                repository: fixture.BoardRepository,
                request: request,
                cancellationToken: CancellationToken.None));
    }

    [Fact]
    public async Task CreateBoard_HandleAsync_TooManyLines_ThrowsFormatException()
    {
        var request = new CreateBoardRequest(
            Width: 3,
            Height: 3,
            Pattern: "3o$3o$3o$3o!");

        await Assert.ThrowsAsync<FormatException>(() =>
            CreateBoard.HandleAsync(
                repository: fixture.BoardRepository,
                request: request,
                cancellationToken: CancellationToken.None));
    }

    [Fact]
    public async Task CreateBoard_HandleAsync_UnexpectedTag_ThrowsFormatException()
    {
        var request = new CreateBoardRequest(
            Width: 3,
            Height: 3,
            Pattern: "3o|3o!");

        await Assert.ThrowsAsync<FormatException>(() =>
            CreateBoard.HandleAsync(
                repository: fixture.BoardRepository,
                request: request,
                cancellationToken: CancellationToken.None));
    }

    [Fact]
    public async Task CreateBoard_HandleAsync_WidthAboveMaximum_ThrowsArgumentOutOfRangeException()
    {
        var request = new CreateBoardRequest(
            Width: 1025,
            Height: 3,
            Pattern: null);

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            CreateBoard.HandleAsync(
                repository: fixture.BoardRepository,
                request: request,
                cancellationToken: CancellationToken.None));
    }

    [Fact]
    public async Task CreateBoard_HandleAsync_WidthBelowMinimum_ThrowsArgumentOutOfRangeException()
    {
        var request = new CreateBoardRequest(
            Width: 2,
            Height: 3,
            Pattern: null);

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            CreateBoard.HandleAsync(
                repository: fixture.BoardRepository,
                request: request,
                cancellationToken: CancellationToken.None));
    }
}
