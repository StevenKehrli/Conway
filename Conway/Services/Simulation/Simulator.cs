namespace Conway.Services;

/// <summary>
/// Advances an <see cref="IGeneration"/> step by step, detecting terminal states.
/// </summary>
internal static class Simulator
{
    /// <summary>
    /// Runs the simulation for up to <paramref name="maxSteps"/> steps, returning early if a terminal state is detected.
    /// </summary>
    /// <param name="generation">The initial generation to simulate.</param>
    /// <param name="maxSteps">The maximum number of steps to simulate.</param>
    /// <returns>
    /// A <see cref="SimulationResult"/> containing the final generation, the total number of steps taken,
    /// and the period of the repeating pattern if a terminal state was detected, or <see langword="null"/> if
    /// <paramref name="maxSteps"/> was reached without a terminal state.
    /// </returns>
    public static SimulationResult Run(
        IGeneration generation,
        int maxSteps,
        CancellationToken cancellationToken = default)
    {
        // check if the initial generation is already extinct
        if (generation.IsExtinct)
        {
            return new SimulationResult
            {
                FinalGeneration = generation,
                FinalStepCount = 0,
                Period = null
            };
        }

        // track each seen fingerprint and the step at which it was first seen
        var seen = new Dictionary<GenerationFingerprint, int> { [generation.Fingerprint] = 0 };

        for (var stepCount = 1; stepCount <= maxSteps; stepCount++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            generation = generation.Step();

            // extinct: no live cells remain
            if (generation.IsExtinct)
            {
                return new SimulationResult
                {
                    FinalGeneration = generation,
                    FinalStepCount = stepCount,
                    Period = null
                };
            }

            // still life or oscillator: fingerprint was seen before
            if (seen.TryGetValue(generation.Fingerprint, out var firstSeenAt))
            {
                return new SimulationResult
                {
                    FinalGeneration = generation,
                    FinalStepCount = stepCount,
                    Period = stepCount - firstSeenAt
                };
            }

            seen[generation.Fingerprint] = stepCount;
        }

        // maxSteps reached without a terminal state
        return new SimulationResult
        {
            FinalGeneration = generation,
            FinalStepCount = maxSteps,
            Period = null
        };
    }
}
