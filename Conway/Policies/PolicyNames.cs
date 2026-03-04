namespace Conway.Policies;

/// <summary>
/// Named rate limiting and request timeout policies.
/// </summary>
internal static class PolicyNames
{
    /// <summary>
    /// Applied to endpoints that run Conway simulations.
    /// </summary>
    internal const string Simulation = "Simulation";
}
