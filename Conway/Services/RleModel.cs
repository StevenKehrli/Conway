using System.Text.Json.Serialization;

namespace Conway.Services;

/// <summary>
/// Represents a Run Length Encoded (RLE) pattern with its board dimensions.
/// </summary>
public record RleModel
{
    /// <summary>
    /// The width of the board.
    /// </summary>
    [JsonPropertyName("width")]
    public required int Width { get; init; }

    /// <summary>
    /// The height of the board.
    /// </summary>
    [JsonPropertyName("height")]
    public required int Height { get; init; }

    /// <summary>
    /// The Run Length Encoded (RLE) pattern string, or null if the board has no live cells.
    /// </summary>
    [JsonPropertyName("pattern")]
    public required string? Pattern { get; init; }
}
