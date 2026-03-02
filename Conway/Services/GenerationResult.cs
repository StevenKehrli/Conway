using Conway.Models;

namespace Conway.Services;

/// <summary>
/// The result of running a <see cref="Generation"/> simulation.
/// </summary>
internal record GenerationResult
{
    /// <summary>
    /// Gets the final generation after the simulation completed.
    /// </summary>
    public required Generation FinalGeneration { get; init; }

    /// <summary>
    /// Gets the number of steps taken to reach the final generation.
    /// </summary>
    public required int StepCount { get; init; }

    /// <summary>
    /// Gets the outcome of the simulation, or <see langword="null"/> if the maximum number of steps was reached without a terminal state.
    /// </summary>
    public required BoardOutcome? Outcome { get; init; }
}
