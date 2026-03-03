namespace Conway.Services;

/// <summary>
/// The result of running an <see cref="IGeneration"/> simulation.
/// </summary>
internal record SimulationResult
{
    /// <summary>
    /// Gets the final generation after the simulation completed.
    /// </summary>
    public required IGeneration FinalGeneration { get; init; }

    /// <summary>
    /// Gets the total number of steps taken to reach the final generation.
    /// </summary>
    public required int FinalStepCount { get; init; }

    /// <summary>
    /// Gets the step at which the board first reached the final repeating pattern,
    /// or <see langword="null"/> if the simulation did not converge.
    /// </summary>
    public int? FirstSeenAt => Period.HasValue ? FinalStepCount - Period.Value : null;

    /// <summary>
    /// Gets a value indicating whether the final generation has no live cells.
    /// </summary>
    public bool IsExtinct => FinalGeneration.IsExtinct;

    /// <summary>
    /// Gets the period of the repeating pattern, or <see langword="null"/> if the simulation
    /// did not converge. A period of 1 indicates a still life; a period greater than 1
    /// indicates an oscillator.
    /// </summary>
    public required int? Period { get; init; }
}
