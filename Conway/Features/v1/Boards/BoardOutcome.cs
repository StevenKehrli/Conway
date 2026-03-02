namespace Conway.Features.v1.Boards;

/// <summary>
/// The outcome of running a board simulation.
/// </summary>
public enum BoardOutcome
{
    /// <summary>
    /// All cells are dead.
    /// </summary>
    Extinct,

    /// <summary>
    /// The pattern is unchanged from the previous generation.
    /// </summary>
    StillLife,

    /// <summary>
    /// The pattern cycles through a repeating sequence of states.
    /// </summary>
    Oscillator,
}
