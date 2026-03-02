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
    public required int Id { get; init; }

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

    /// <summary>
    /// The name of the pattern (#N), or null if not specified.
    /// </summary>
    [Column]
    public string? Name { get; init; }

    /// <summary>
    /// The origin of the pattern (#O), or null if not specified.
    /// </summary>
    [Column]
    public string? Origin { get; init; }

    /// <summary>
    /// Comments about the pattern (#C), or null if not specified.
    /// </summary>
    [Column]
    public string? Comments { get; init; }
}
