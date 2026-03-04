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
    /// Allows up to <see cref="Environment.ProcessorCount"/> simultaneous simulations,
    /// queuing up to <see cref="Environment.ProcessorCount"/> more before rejecting with 503.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> to add the rate limiter to.</param>
    /// <returns>The <see cref="IServiceCollection"/> for method chaining.</returns>
    public static IServiceCollection AddConwayRateLimiter(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            options.AddConcurrencyLimiter(PolicyNames.Simulation, limiterOptions =>
            {
                limiterOptions.PermitLimit = Environment.ProcessorCount;
                limiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                limiterOptions.QueueLimit = Environment.ProcessorCount;
            });

            options.OnRejected = async (context, cancellationToken) =>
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
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> to add the timeout policy to.</param>
    /// <returns>The <see cref="IServiceCollection"/> for method chaining.</returns>
    public static IServiceCollection AddConwayRequestTimeouts(this IServiceCollection services)
    {
        services.AddRequestTimeouts(options =>
        {
            options.AddPolicy(PolicyNames.Simulation, TimeSpan.FromSeconds(30));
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
