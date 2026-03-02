using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Prometheus;

namespace Conway.HealthChecks;

/// <summary>
/// Provides extension methods for configuring health checks.
/// </summary>
public static class HealthChecksExtensions
{
    /// <summary>
    /// Registers health check services to the <see cref="IServiceCollection"/>.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> to add health checks to.</param>
    /// <returns>The <see cref="IServiceCollection"/> for method chaining.</returns>
    public static IServiceCollection AddConwayHealthChecks(
        this IServiceCollection services)
    {
        services
            .AddHealthChecks()
            .AddCheck<SqliteHealthCheck>(nameof(SqliteHealthCheck))
            .ForwardToPrometheus();

        return services;
    }

    /// <summary>
    /// Maps the health check endpoint to the application pipeline.
    /// </summary>
    /// <param name="app">The <see cref="WebApplication"/> to configure.</param>
    /// <returns>The <see cref="WebApplication"/> for method chaining.</returns>
    public static WebApplication MapConwayHealthChecks(
        this WebApplication app)
    {
        app.MapHealthChecks(
            "/healthz",
            new HealthCheckOptions
            {
                ResponseWriter = JsonResponseWriter.WriteResponse,
            });

        return app;
    }
}
