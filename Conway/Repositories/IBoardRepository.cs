namespace Conway.Repositories;

/// <summary>
/// Defines the contract for board persistence.
/// </summary>
public interface IBoardRepository
{
    /// <summary>
    /// Creates a new board and returns the stored entity.
    /// </summary>
    /// <param name="width">The width of the board in cells.</param>
    /// <param name="height">The height of the board in cells.</param>
    /// <param name="pattern">The RLE-encoded pattern, or null if the board has no live cells.</param>
    /// <returns>The stored <see cref="BoardEntity"/> with its assigned ID.</returns>
    Task<BoardEntity> CreateAsync(
        int width,
        int height,
        string? pattern);

    /// <summary>
    /// Returns the board with the specified ID, or null if not found.
    /// </summary>
    /// <param name="id">The ID of the board.</param>
    /// <returns>The <see cref="BoardEntity"/>, or null if not found.</returns>
    Task<BoardEntity?> GetAsync(
        int id);
}
