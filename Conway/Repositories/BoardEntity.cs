using LinqToDB.Mapping;

namespace Conway.Repositories;

/// <summary>
/// Represents a stored board.
/// </summary>
[Table("Boards")]
public record BoardEntity
{
    /// <summary>
    /// The unique identifier of the board.
    /// </summary>
    [PrimaryKey, Identity]
    public int Id { get; init; }

    /// <summary>
    /// The width of the board in cells.
    /// </summary>
    [Column]
    public required int Width { get; init; }

    /// <summary>
    /// The height of the board in cells.
    /// </summary>
    [Column]
    public required int Height { get; init; }

    /// <summary>
    /// The RLE-encoded pattern of the board, or null if the board has no live cells.
    /// </summary>
    [Column]
    public required string? Pattern { get; init; }
}
