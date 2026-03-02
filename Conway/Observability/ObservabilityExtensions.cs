using OpenTelemetry.Logs;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Prometheus;

namespace Conway.Observability;

/// <summary>
/// Provides extension methods for configuring observability.
/// </summary>
public static class ObservabilityExtensions
{
    /// <summary>
    /// Adds observability services to the application builder.
    /// </summary>
    /// <param name="builder">The web application builder.</param>
    /// <returns>The web application builder for method chaining.</returns>
    /// <remarks>
    /// Reads configuration from the "Observability" section of appsettings.json.
    ///
    /// Prometheus:
    ///   Registration only — the /metrics endpoint is mapped later in <see cref="UseConwayObservability"/>.
    ///
    /// OpenTelemetry:
    ///   Configures distributed tracing with ASP.NET Core and HttpClient instrumentation.
    ///   When <see cref="OpenTelemetryConfiguration.UseOtlpExporterForTracing"/> is true, traces are
    ///   exported via OTLP (endpoint configured via OTEL_EXPORTER_OTLP_ENDPOINT); otherwise exported
    ///   to the console.
    ///   When <see cref="OpenTelemetryConfiguration.UseOtlpExporterForLogging"/> is true, default
    ///   logging providers are cleared and logs are exported via OTLP for trace-log correlation;
    ///   otherwise default ASP.NET Core console logging is used.
    /// </remarks>
    public static WebApplicationBuilder AddConwayObservability(
        this WebApplicationBuilder builder)
    {
        var config = builder.Configuration
            .GetSection("Observability")
            .Get<ObservabilityConfiguration>()
            ?? new ObservabilityConfiguration();

        if (config.OpenTelemetry is { Enabled: true })
        {
            // Clear default logging providers so logs flow exclusively through the OTel pipeline,
            // enabling trace-log correlation via shared trace IDs.
            if (config.OpenTelemetry.UseOtlpExporterForLogging)
            {
                builder.Logging.ClearProviders();
            }

            var otelBuilder = builder.Services
                .AddOpenTelemetry()
                .ConfigureResource(r => r.AddService("Conway"));

            otelBuilder.WithTracing(tracing =>
            {
                tracing
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation();

                // OTLP endpoint is configured via the OTEL_EXPORTER_OTLP_ENDPOINT environment variable.
                if (config.OpenTelemetry.UseOtlpExporterForTracing)
                {
                    tracing.AddOtlpExporter();
                }
                else
                {
                    tracing.AddConsoleExporter();
                }
            });

            if (config.OpenTelemetry.UseOtlpExporterForLogging)
            {
                otelBuilder.WithLogging(logging => logging.AddOtlpExporter());
            }
        }

        return builder;
    }

    /// <summary>
    /// Adds observability middleware to the web application pipeline.
    /// </summary>
    /// <param name="app">The web application.</param>
    /// <returns>The web application for method chaining.</returns>
    /// <remarks>
    /// When Prometheus is enabled, adds HTTP metrics collection middleware and maps the
    /// /metrics endpoint for Prometheus scraping.
    /// </remarks>
    public static WebApplication UseConwayObservability(
        this WebApplication app)
    {
        var config = app.Configuration
            .GetSection("Observability")
            .Get<ObservabilityConfiguration>()
            ?? new ObservabilityConfiguration();

        if (config.Prometheus is { Enabled: true })
        {
            // Collects HTTP request metrics (count, duration, status codes) for all endpoints.
            app.UseHttpMetrics();

            // Exposes collected metrics for Prometheus scraping.
            app.MapMetrics("/metrics");
        }

        return app;
    }

    /// <summary>
    /// Configuration for observability features.
    /// Bound from the "Observability" section of appsettings.json.
    /// </summary>
    private record ObservabilityConfiguration
    {
        public PrometheusConfiguration? Prometheus { get; init; }
        public OpenTelemetryConfiguration? OpenTelemetry { get; init; }
    }

    /// <summary>
    /// Configuration for Prometheus metrics.
    /// </summary>
    private record PrometheusConfiguration
    {
        /// <summary>
        /// Gets a value indicating whether Prometheus metrics collection is enabled.
        /// When enabled, HTTP metrics are collected and exposed at /metrics.
        /// </summary>
        public bool Enabled { get; init; }
    }

    /// <summary>
    /// Configuration for OpenTelemetry tracing and logging.
    /// </summary>
    private record OpenTelemetryConfiguration
    {
        /// <summary>
        /// Gets a value indicating whether OpenTelemetry is enabled.
        /// </summary>
        public bool Enabled { get; init; }

        /// <summary>
        /// Gets a value indicating whether traces are exported via OTLP.
        /// When false, traces are exported to the console.
        /// The OTLP endpoint is configured via the OTEL_EXPORTER_OTLP_ENDPOINT environment variable.
        /// </summary>
        public bool UseOtlpExporterForTracing { get; init; }

        /// <summary>
        /// Gets a value indicating whether logs are exported via OTLP.
        /// When true, default logging providers are cleared and logs flow through the OTel pipeline,
        /// enabling trace-log correlation. When false, default ASP.NET Core console logging is used.
        /// </summary>
        public bool UseOtlpExporterForLogging { get; init; }
    }
}
