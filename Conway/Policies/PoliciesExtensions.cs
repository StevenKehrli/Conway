using System.Net;
using System.Threading.RateLimiting;
using Conway.ExceptionHandlers;
using Microsoft.AspNetCore.RateLimiting;

namespace Conway.Policies;

/// <summary>
/// Provides extension methods for configuring simulation rate limiting and request timeout policies.
/// </summary>
public static class PoliciesExtensions
{
    /// <summary>
    /// Registers the concurrency rate limiter for simulation endpoints.
    /// Reads limits from the <c>Policies:Simulation</c> configuration section;
    /// falls back to <see cref="Environment.ProcessorCount"/> when not specified.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> to add the rate limiter to.</param>
    /// <param name="configuration">The application configuration.</param>
    /// <returns>The <see cref="IServiceCollection"/> for method chaining.</returns>
    public static IServiceCollection AddConwayRateLimiter(this IServiceCollection services, IConfiguration configuration)
    {
        var options = configuration
            .GetSection(SimulationPolicyOptions.SectionName)
            .Get<SimulationPolicyOptions>() ?? new SimulationPolicyOptions();

        var permitLimit = options.PermitLimit > 0
            ? Math.Clamp(options.PermitLimit, 1, 128)
            : Environment.ProcessorCount;

        var queueLimit = options.QueueLimit > 0
            ? Math.Clamp(options.QueueLimit, 1, 256)
            : Environment.ProcessorCount;

        services.AddRateLimiter(rateLimiterOptions =>
        {
            rateLimiterOptions.AddConcurrencyLimiter(PolicyNames.Simulation, limiterOptions =>
            {
                limiterOptions.PermitLimit = permitLimit;
                limiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                limiterOptions.QueueLimit = queueLimit;
            });

            rateLimiterOptions.OnRejected = async (context, cancellationToken) =>
            {
                await ExceptionResponseWriter.WriteResponseAsync(
                    httpContext: context.HttpContext,
                    httpStatusCode: HttpStatusCode.ServiceUnavailable,
                    message: "The server is too busy. Please try again later.",
                    cancellationToken: cancellationToken);
            };
        });

        return services;
    }

    /// <summary>
    /// Enables the rate limiting middleware.
    /// </summary>
    /// <param name="app">The <see cref="WebApplication"/> to configure.</param>
    /// <returns>The <see cref="WebApplication"/> for method chaining.</returns>
    public static WebApplication UseConwayRateLimiter(this WebApplication app)
    {
        app.UseRateLimiter();

        return app;
    }

    /// <summary>
    /// Registers the request timeout policy for simulation endpoints.
    /// Reads the timeout from the <c>Policies:Simulation</c> configuration section;
    /// falls back to 30 seconds when not specified.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> to add the timeout policy to.</param>
    /// <param name="configuration">The application configuration.</param>
    /// <returns>The <see cref="IServiceCollection"/> for method chaining.</returns>
    public static IServiceCollection AddConwayRequestTimeouts(this IServiceCollection services, IConfiguration configuration)
    {
        var options = configuration
            .GetSection(SimulationPolicyOptions.SectionName)
            .Get<SimulationPolicyOptions>() ?? new SimulationPolicyOptions();

        var timeoutSeconds = Math.Clamp(options.TimeoutSeconds, 5, 120);

        services.AddRequestTimeouts(timeoutOptions =>
        {
            timeoutOptions.AddPolicy(PolicyNames.Simulation, TimeSpan.FromSeconds(timeoutSeconds));
        });

        return services;
    }

    /// <summary>
    /// Enables the request timeout middleware.
    /// </summary>
    /// <param name="app">The <see cref="WebApplication"/> to configure.</param>
    /// <returns>The <see cref="WebApplication"/> for method chaining.</returns>
    public static WebApplication UseConwayRequestTimeouts(this WebApplication app)
    {
        app.UseRequestTimeouts();

        return app;
    }
}
