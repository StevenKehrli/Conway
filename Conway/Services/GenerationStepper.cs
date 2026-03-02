using Conway.Models;

namespace Conway.Services;

/// <summary>
/// Advances a <see cref="Generation"/> step by step, detecting terminal states.
/// </summary>
internal static class GenerationStepper
{
    /// <summary>
    /// Runs the simulation for up to <paramref name="maxSteps"/> steps, returning early if a terminal state is detected.
    /// </summary>
    /// <param name="generation">The initial generation to simulate.</param>
    /// <param name="maxSteps">The maximum number of steps to simulate.</param>
    /// <returns>
    /// A <see cref="GenerationResult"/> containing the final generation, the number of steps taken,
    /// and the <see cref="BoardOutcome"/> if a terminal state was detected, or <see langword="null"/> if
    /// <paramref name="maxSteps"/> was reached without a terminal state.
    /// </returns>
    public static GenerationResult Run(
        Generation generation,
        int maxSteps)
    {
        // check if the initial generation is already extinct
        var currentPattern = RleCodec.Encode(generation);
        if (currentPattern is null)
        {
            return new GenerationResult
            {
                FinalGeneration = generation,
                StepCount = 0,
                Outcome = BoardOutcome.Extinct
            };
        }

        // track each seen pattern and the step at which it was first seen
        var seen = new Dictionary<string, int> { [currentPattern] = 0 };

        for (var stepCount = 1; stepCount <= maxSteps; stepCount++)
        {
            generation = generation.Step();

            var nextPattern = RleCodec.Encode(generation);

            // extinct: no live cells remain
            if (nextPattern is null)
            {
                return new GenerationResult
                {
                    FinalGeneration = generation,
                    StepCount = stepCount,
                    Outcome = BoardOutcome.Extinct
                };
            }

            // still life or oscillator: pattern was seen before
            if (seen.TryGetValue(nextPattern, out var firstSeenAt))
            {
                var outcome = firstSeenAt == stepCount - 1
                    ? BoardOutcome.StillLife
                    : BoardOutcome.Oscillator;
                return new GenerationResult
                {
                    FinalGeneration = generation,
                    StepCount = stepCount,
                    Outcome = outcome
                };
            }

            seen[nextPattern] = stepCount;
        }

        // maxSteps reached without a terminal state
        return new GenerationResult
        {
            FinalGeneration = generation,
            StepCount = maxSteps,
            Outcome = null
        };
    }
}
