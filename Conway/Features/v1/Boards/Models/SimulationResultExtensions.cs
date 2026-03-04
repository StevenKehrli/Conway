using Conway.Services;

namespace Conway.Features.v1.Boards;

/// <summary>
/// Extension methods for mapping <see cref="SimulationResult"/> to API response types.
/// </summary>
internal static class SimulationResultExtensions
{
    /// <summary>
    /// Maps a <see cref="SimulationResult"/> to its corresponding <see cref="BoardOutcome"/>,
    /// or <see langword="null"/> if the simulation has not converged.
    /// </summary>
    public static BoardOutcome? ToBoardOutcome(this SimulationResult result)
    {
        if (result.IsExtinct) return BoardOutcome.Extinct;
        if (result.Period == 1) return BoardOutcome.StillLife;
        if (result.Period > 1) return BoardOutcome.Oscillator;
        return null;
    }
}
