namespace Conway.Services;

/// <summary>
/// Represents the state of a Conway's Game of Life board at a single point in time.
/// </summary>
public interface IGeneration
{
    /// <summary>
    /// Gets the width of the board.
    /// </summary>
    int Width { get; }

    /// <summary>
    /// Gets the height of the board.
    /// </summary>
    int Height { get; }

    /// <summary>
    /// Gets a value indicating whether the board has no live cells.
    /// </summary>
    bool IsExtinct { get; }

    /// <summary>
    /// Gets the dual xxHash fingerprint of the board state, used for cycle detection.
    /// </summary>
    GenerationFingerprint Fingerprint { get; }

    /// <summary>
    /// Gets a value indicating whether the cell at the specified position is alive.
    /// </summary>
    /// <param name="x">The x position (left to right) of the cell.</param>
    /// <param name="y">The y position (top to bottom) of the cell.</param>
    /// <returns>true if the cell is alive; otherwise, false.</returns>
    bool IsAlive(
        int x,
        int y);

    /// <summary>
    /// Advances the board by one step and returns the resulting generation.
    /// </summary>
    /// <returns>A new <see cref="IGeneration"/> representing the next state of the board.</returns>
    IGeneration Step();

    /// <summary>
    /// Creates a new instance of this generation type with the specified dimensions and live cells.
    /// </summary>
    /// <param name="width">The width of the board.</param>
    /// <param name="height">The height of the board.</param>
    /// <param name="liveCells">The initial set of live cells, or null for an empty board.</param>
    /// <returns>A new <see cref="IGeneration"/> instance.</returns>
    static abstract IGeneration Create(
        int width,
        int height,
        IEnumerable<Cell>? liveCells);
}
