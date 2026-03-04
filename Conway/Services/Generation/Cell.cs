namespace Conway.Services;

/// <summary>
/// Represents the position of a cell on the board.
/// </summary>
public record struct Cell
{
    /// <summary>
    /// The x position (left to right) of the cell on the board.
    /// </summary>
    public required int X { get; init; }

    /// <summary>
    /// The y position (top to bottom) of the cell on the board.
    /// </summary>
    public required int Y { get; init; }
}
