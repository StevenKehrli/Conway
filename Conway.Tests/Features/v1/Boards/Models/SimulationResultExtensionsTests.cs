using Conway.Features.v1.Boards;
using Conway.Services;

namespace Conway.UnitTests.Features.v1.Boards;

public class SimulationResultExtensionsTests
{
    private static readonly IGeneration ExtinctGeneration = BoolArrayGeneration.Create(
        width: 1,
        height: 1,
        liveCells: []);

    private static readonly IGeneration LiveGeneration = BoolArrayGeneration.Create(
        width: 3,
        height: 3,
        liveCells: [new Cell { X = 1, Y = 1 }]);

    [Fact]
    public void ToBoardOutcome_Extinct_ReturnsExtinct()
    {
        var result = new SimulationResult
        {
            FinalGeneration = ExtinctGeneration,
            FinalStepCount = 1,
            Period = null,
        };

        Assert.Equal(BoardOutcome.Extinct, result.ToBoardOutcome());
    }

    [Fact]
    public void ToBoardOutcome_PeriodOne_ReturnsStillLife()
    {
        var result = new SimulationResult
        {
            FinalGeneration = LiveGeneration,
            FinalStepCount = 1,
            Period = 1,
        };

        Assert.Equal(BoardOutcome.StillLife, result.ToBoardOutcome());
    }

    [Fact]
    public void ToBoardOutcome_PeriodGreaterThanOne_ReturnsOscillator()
    {
        var result = new SimulationResult
        {
            FinalGeneration = LiveGeneration,
            FinalStepCount = 2,
            Period = 2,
        };

        Assert.Equal(BoardOutcome.Oscillator, result.ToBoardOutcome());
    }

    [Fact]
    public void ToBoardOutcome_NullPeriod_ReturnsNull()
    {
        var result = new SimulationResult
        {
            FinalGeneration = LiveGeneration,
            FinalStepCount = 10,
            Period = null,
        };

        Assert.Null(result.ToBoardOutcome());
    }
}
