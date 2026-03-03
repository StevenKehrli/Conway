namespace Conway.Features.v1.Boards;

/// <summary>
/// Constants for board endpoints.
/// </summary>
public static class BoardConstants
{
    /// <summary>
    /// The minimum allowed board dimension (width or height).
    /// </summary>
    public const int MinDimension = 3;

    /// <summary>
    /// The maximum allowed board dimension (width or height).
    /// </summary>
    public const int MaxDimension = 1024;

    /// <summary>
    /// The maximum number of steps allowed when running a board simulation.
    /// </summary>
    public const int MaxSteps = 10_000;
}
