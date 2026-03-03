namespace Conway.Features.v1.Boards;

/// <summary>
/// The response body for board endpoints.
/// </summary>
public record BoardResponse
{
    public required int Id { get; init; }
    public required int Width { get; init; }
    public required int Height { get; init; }
    public required string? Pattern { get; init; }
    public required string? Name { get; init; }
    public required string? Origin { get; init; }
    public required string? Comments { get; init; }
    public required int? StepCount { get; init; }
    public required int? Period { get; init; }
    public required BoardOutcome? Outcome { get; init; }
}
