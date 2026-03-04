using Conway.ExceptionHandlers;
using Conway.Features.v1.Boards;
using Conway.HealthChecks;
using Conway.Observability;
using Conway.Policies;
using Conway.Repositories;
using Conway.Swagger;

// creates a WebApplicationBuilder, which wires up configuration, logging, and the DI container
var builder = WebApplication.CreateBuilder(args);

// register observability services (Prometheus, OpenTelemetry)
builder.AddConwayObservability();

// register exception handlers — order matters: specific handlers first, catch-all last
builder.Services.AddExceptionHandler<ArgumentOutOfRangeExceptionHandler>();
builder.Services.AddExceptionHandler<FormatExceptionHandler>();
builder.Services.AddExceptionHandler<OperationCanceledExceptionHandler>();
builder.Services.AddExceptionHandler<UnhandledExceptionHandler>();

// register request timeout policy for simulation endpoints
builder.Services.AddConwayRequestTimeouts(builder.Configuration);

// register concurrency rate limiting for simulation endpoints
builder.Services.AddConwayRateLimiter(builder.Configuration);

// register the SQLite board repository and create the Boards table if it does not exist
builder.Services.AddSqliteBoardRepository(builder.Configuration);

// register Swagger/OpenAPI services
builder.Services.AddSwaggerToServices();

// register health check services
builder.Services.AddConwayHealthChecks();

// finalizes the builder and produces a runnable WebApplication instance
var app = builder.Build();

// enable observability middleware (Prometheus /metrics)
app.UseConwayObservability();

// enable exception handling middleware
app.UseExceptionHandler(new ExceptionHandlerOptions
{
    ExceptionHandler = _ => Task.CompletedTask,
    AllowStatusCode404Response = true,
});

// enable rate limiting middleware
app.UseConwayRateLimiter();

// enable request timeout middleware
app.UseConwayRequestTimeouts();

// enable Swagger UI
app.AddSwaggerToWebApplication();

// map all board-related endpoints
app.MapBoards();

// map health check endpoint
app.MapConwayHealthChecks();

// starts the web server and blocks until the application shuts down
app.Run();

// make Program accessible to WebApplicationFactory in integration tests
public partial class Program { }
