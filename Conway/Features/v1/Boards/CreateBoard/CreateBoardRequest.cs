namespace Conway.Features.v1.Boards;

/// <summary>
/// The request body for creating a new board.
/// </summary>
public record CreateBoardRequest(
    int Width,
    int Height,
    string? Pattern,
    string? Name = null,
    string? Origin = null,
    string? Comments = null);
