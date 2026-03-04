namespace Conway.Features.v1.Boards;

/// <summary>
/// The response body for board endpoints.
/// </summary>
public record BoardResponse
{
    /// <summary>The unique board identifier.</summary>
    public required int Id { get; init; }

    /// <summary>Board width in cells.</summary>
    public required int Width { get; init; }

    /// <summary>Board height in cells.</summary>
    public required int Height { get; init; }

    /// <summary>RLE-encoded cell state, or <see langword="null"/> if the board is empty.</summary>
    public required string? Pattern { get; init; }

    /// <summary>Optional pattern name.</summary>
    public required string? Name { get; init; }

    /// <summary>Optional pattern origin or source.</summary>
    public required string? Origin { get; init; }

    /// <summary>Optional free-form comments.</summary>
    public required string? Comments { get; init; }

    /// <summary>
    /// Number of generations advanced, or <see langword="null"/> when no steps were requested.
    /// </summary>
    public required int? StepCount { get; init; }

    /// <summary>
    /// Oscillation period when <see cref="Outcome"/> is <see cref="BoardOutcome.StillLife"/> or
    /// <see cref="BoardOutcome.Oscillator"/>; <see langword="null"/> otherwise.
    /// </summary>
    public required int? Period { get; init; }

    /// <summary>
    /// Terminal state classification, or <see langword="null"/> when the simulation has not yet converged.
    /// </summary>
    public required BoardOutcome? Outcome { get; init; }
}
