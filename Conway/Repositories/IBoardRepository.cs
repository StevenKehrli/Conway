namespace Conway.Repositories;

/// <summary>
/// Defines the contract for board persistence.
/// </summary>
public interface IBoardRepository
{
    /// <summary>
    /// Creates a new board and returns the stored entity with its assigned ID.
    /// </summary>
    /// <param name="entity">The board to create. The <see cref="BoardEntity.Id"/> is assigned by the database.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The stored <see cref="BoardEntity"/> with its assigned ID.</returns>
    Task<BoardEntity> CreateAsync(
        BoardEntity entity,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the board with the specified ID, or null if not found.
    /// </summary>
    /// <param name="id">The ID of the board.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The <see cref="BoardEntity"/>, or null if not found.</returns>
    Task<BoardEntity?> GetAsync(
        int id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the total number of boards in the repository.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The total number of boards.</returns>
    Task<int> CountAsync(
        CancellationToken cancellationToken = default);
}
