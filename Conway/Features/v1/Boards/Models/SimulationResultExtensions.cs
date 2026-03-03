using Conway.Services;

namespace Conway.Features.v1.Boards;

internal static class SimulationResultExtensions
{
    public static BoardOutcome? ToBoardOutcome(this SimulationResult result)
    {
        if (result.IsExtinct) return BoardOutcome.Extinct;
        if (result.Period == 1) return BoardOutcome.StillLife;
        if (result.Period > 1) return BoardOutcome.Oscillator;
        return null;
    }
}
