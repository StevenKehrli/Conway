using Conway.Repositories;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Conway.HealthChecks;

/// <summary>
/// Health check that verifies the board repository is reachable and reports the board count.
/// </summary>
public class SqliteHealthCheck(IBoardRepository repository) : IHealthCheck
{
    /// <inheritdoc/>
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var count = await repository.CountAsync(cancellationToken);

            var data = new Dictionary<string, object>
            {
                ["BoardCount"] = count,
            };

            return HealthCheckResult.Healthy(data: data);
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy(exception: ex);
        }
    }
}
