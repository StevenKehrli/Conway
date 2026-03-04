namespace Conway.Policies;

/// <summary>
/// Configuration options for simulation rate limiting and request timeout policies.
/// Bind from the <c>Policies:Simulation</c> configuration section.
/// </summary>
public class SimulationPolicyOptions
{
    /// <summary>The configuration section path.</summary>
    public const string SectionName = "Policies:Simulation";

    /// <summary>
    /// Request timeout in seconds. Clamped to [1, 300]. Defaults to 30.
    /// </summary>
    public int TimeoutSeconds { get; set; } = 30;

    /// <summary>
    /// Maximum number of concurrent simulation requests. Clamped to [1, 256].
    /// Set to 0 (or omit) to use <see cref="Environment.ProcessorCount"/>.
    /// </summary>
    public int PermitLimit { get; set; } = 0;

    /// <summary>
    /// Maximum number of queued simulation requests. Clamped to [0, 1024].
    /// Set to 0 (or omit) to use <see cref="Environment.ProcessorCount"/>.
    /// </summary>
    public int QueueLimit { get; set; } = 0;
}
