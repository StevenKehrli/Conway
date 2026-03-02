namespace Conway.Services;

/// <summary>
/// Represents the position of a cell on the board.
/// </summary>
/// <param name="X">The x position (left to right) of the cell on the board.</param>
/// <param name="Y">The y position (top to bottom) of the cell on the board.</param>
internal record Cell(int X, int Y);
