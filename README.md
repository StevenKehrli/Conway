# Conway's Game of Life API

A RESTful API for Conway's Game of Life, built with ASP.NET Core 10 minimal APIs.
Boards are persisted in SQLite. The simulation supports detecting terminal states
(extinction, still life, and oscillation) via cycle detection up to a configurable
maximum of 10,000 steps.

## Features

- **Create boards** with RLE-encoded patterns
- **Step boards** forward by N generations
- **Find final states** with outcome classification (Extinct, StillLife, Oscillator)
- **Toroidal topology** — edges wrap around
- **OpenAPI / Swagger UI** at `/swagger`
- **Prometheus metrics** at `/metrics`
- **OpenTelemetry** tracing and logging (OTLP or console)
- **Health check** at `/healthz` with Prometheus forwarding

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

## Getting Started

### Build

```bash
dotnet build Conway.sln
```

### Run

```bash
dotnet run --project Conway/Conway.csproj
```

The API starts on `http://localhost:5064`. Open `http://localhost:5064/swagger` to
explore the endpoints interactively.

### Verify

```bash
# Create a blinker (period-2 oscillator)
curl -s -X POST http://localhost:5064/v1/boards \
  -H "Content-Type: application/json" \
  -d '{"width": 5, "height": 5, "pattern": "3o!"}' | jq .

# Advance the board two steps
curl -s "http://localhost:5064/v1/boards/1?steps=2" | jq .

# Find the final state (returns Oscillator)
curl -s http://localhost:5064/v1/boards/1/final | jq .
```

## API Reference

### POST /v1/boards — Create Board

Creates a board and persists it. Returns `201 Created` with a `Location` header.

**Request body**

| Field      | Type    | Required | Description                        |
|------------|---------|----------|------------------------------------|
| `width`    | integer | yes      | Board width in cells               |
| `height`   | integer | yes      | Board height in cells              |
| `pattern`  | string  | no       | RLE-encoded initial pattern        |
| `name`     | string  | no       | Pattern name                       |
| `origin`   | string  | no       | Pattern origin / source            |
| `comments` | string  | no       | Free-form comments                 |

**Response** `201 Created`

```json
{
  "id": 1,
  "width": 5,
  "height": 5,
  "pattern": "3o!",
  "name": null,
  "origin": null,
  "comments": null,
  "stepCount": null,
  "outcome": null
}
```

**Error responses**

| Status | Condition                      |
|--------|-------------------------------|
| 400    | Malformed RLE pattern          |

---

### GET /v1/boards/{id} — Get Board

Returns the board as stored. Pass `?steps=N` to advance the board by N generations
before returning (the original board is not modified).

**Query parameters**

| Parameter | Type    | Description                                         |
|-----------|---------|-----------------------------------------------------|
| `steps`   | integer | Steps to advance (0 – 10,000). Omit to return as-is |

**Response** `200 OK`

```json
{
  "id": 1,
  "width": 5,
  "height": 5,
  "pattern": "b3o$3o!",
  "name": null,
  "origin": null,
  "comments": null,
  "stepCount": 2,
  "outcome": null
}
```

When `steps` is omitted, `stepCount` and `outcome` are `null`.
When the simulation converges before N steps, `outcome` is set and `stepCount`
reflects the actual number of steps taken.

**Error responses**

| Status | Condition                      |
|--------|-------------------------------|
| 400    | Negative `steps` value         |
| 404    | Board not found                |

---

### GET /v1/boards/{id}/final — Get Final State

Advances the board until a terminal state is reached or 10,000 steps are exhausted.

**Response** `200 OK`

```json
{
  "id": 1,
  "width": 5,
  "height": 5,
  "pattern": "b3o$3o!",
  "name": null,
  "origin": null,
  "comments": null,
  "stepCount": 1,
  "outcome": "Oscillator"
}
```

`outcome` is one of:

| Value        | Meaning                                          |
|--------------|--------------------------------------------------|
| `Extinct`    | All cells died                                   |
| `StillLife`  | Pattern is unchanged from previous generation    |
| `Oscillator` | Pattern matches an earlier generation (cycle)    |

**Error responses**

| Status | Condition                                           |
|--------|-----------------------------------------------------|
| 404    | Board not found                                     |
| 422    | Board did not converge within 10,000 steps          |

---

### GET /healthz — Health Check

Returns the health of the application and database connectivity.

```json
{
  "status": "Healthy",
  "duration": "00:00:00.0012345",
  "info": [
    {
      "key": "SqliteHealthCheck",
      "description": null,
      "duration": "00:00:00.0012345",
      "status": "Healthy",
      "error": null,
      "data": {
        "boardCount": 3
      }
    }
  ]
}
```

### GET /metrics — Prometheus Metrics

Exposes HTTP request counters, duration histograms, and health check gauges in the
Prometheus text format.

## RLE Pattern Format

Boards accept patterns in [Run-Length Encoded (RLE)](https://conwaylife.com/wiki/Run_Length_Encoded) format:

| Symbol | Meaning                                          |
|--------|--------------------------------------------------|
| `o`    | Live cell                                        |
| `b`    | Dead cell                                        |
| `$`    | End of row                                       |
| `!`    | End of pattern                                   |
| `N`    | Run-length prefix (e.g., `3o` = three live cells)|

Trailing dead cells and empty rows are implicit — they do not need to be encoded.

**Common patterns**

| Pattern        | RLE         |
|----------------|-------------|
| Block          | `2o$2o!`    |
| Blinker        | `3o!`       |
| Glider         | `b2o$2o$bo!`|
| Beehive        | `b2o$o2bo$b2o!` |

## Configuration

### appsettings.json

```json
{
  "ConnectionStrings": {
    "Conway": "Data Source=conway.db"
  },
  "Observability": {
    "Prometheus": {
      "Enabled": true
    },
    "OpenTelemetry": {
      "Enabled": true,
      "UseOtlpExporterForTracing": true,
      "UseOtlpExporterForLogging": true
    }
  }
}
```

`appsettings.Development.json` sets `UseOtlpExporterForTracing` and
`UseOtlpExporterForLogging` to `false`, directing traces to the console and leaving
the default ASP.NET Core log providers in place.

### Environment variables

| Variable                        | Description                                                |
|---------------------------------|------------------------------------------------------------|
| `ASPNETCORE_ENVIRONMENT`        | `Development` or `Production`                             |
| `OTEL_EXPORTER_OTLP_ENDPOINT`   | OTLP collector endpoint (e.g., `http://localhost:4317`)    |

## Testing

```bash
dotnet test Conway.sln
```

The test suite covers:

- **RLE codec** — encode/decode round-trips and edge cases
- **Game of Life rules** — cell survival, death, and birth
- **Generation stepping** — convergence detection for all three terminal states
- **Repository** — SQLite CRUD and count operations using isolated in-memory databases
- **Endpoint handlers** — 200/201/400/404/422 responses
- **Exception handlers** — mapping of specific exceptions to problem detail responses

Snapshot tests (`Snapshooter.Xunit`) capture expected RLE strings for deterministic
multi-step simulations.

## Architecture

### Project structure

```
Conway/
├── ExceptionHandlers/          Exception → ProblemDetails middleware
├── Features/v1/Boards/
│   ├── CreateBoard/            POST /v1/boards
│   ├── GetBoard/               GET  /v1/boards/{id}
│   └── GetBoardFinal/          GET  /v1/boards/{id}/final
├── HealthChecks/               SQLite health check + JSON writer
├── Models/                     BoardOutcome enum
├── Observability/              Prometheus + OpenTelemetry setup
├── Repositories/               IBoardRepository, BoardEntity, SQLite impl
├── Services/                   Game of Life engine (Cell, Generation, RleCodec, …)
├── Swagger/                    Swashbuckle configuration
└── Program.cs
```

### Design decisions

**Minimal APIs** — Endpoints are registered directly rather than through controllers,
keeping the surface area small and the routing logic explicit.

**Feature folders** — Each endpoint lives in its own directory alongside its handler
and request/response types. This keeps related code co-located and avoids the
controller-centric layout that tends to scatter concerns.

**Repository pattern** — `IBoardRepository` abstracts the database, making the
handlers and health check database-agnostic and keeping all Linq2db/SQLite details
in one place.

**Toroidal topology** — The board wraps at its edges. A cell at column 0 has a
neighbor at column `width - 1`, and vice versa. This faithfully simulates the
classical infinite grid for patterns that do not reach an edge.

**Cycle detection** — `GenerationStepper` stores every previously seen RLE pattern.
When a generation matches a stored pattern (or produces no live cells), it classifies
the outcome and returns immediately. This gives O(1) per-step detection at the cost
of O(steps) memory, which is acceptable for the 10,000-step cap.

**Exception handlers** — `ArgumentOutOfRangeException` and `FormatException` map to
`400 Bad Request` via dedicated handlers registered before the catch-all
`UnhandledExceptionHandler`. New validation rules require only a new handler — no
conditional logic is added to existing code.

**Configuration-driven observability** — Whether traces and logs are exported via
OTLP or written to the console is driven by `appsettings.json` rather than
`ASPNETCORE_ENVIRONMENT`. This lets operators enable or disable exporters
independently of the environment name without rebuilding the application.

## Observability

### Prometheus

HTTP request metrics (count, latency, status codes) are collected by
`prometheus-net.AspNetCore` and exposed at `/metrics`. Health check results are
forwarded to Prometheus as gauges (`aspnetcore_healthcheck_status`) via
`prometheus-net.AspNetCore.HealthChecks`.

### OpenTelemetry

When `Observability.OpenTelemetry.Enabled` is `true`:

- **Tracing** instruments ASP.NET Core and outbound `HttpClient` calls. Spans are
  exported via OTLP (`UseOtlpExporterForTracing: true`) or written to the console
  (`false`). The OTLP endpoint is read from the `OTEL_EXPORTER_OTLP_ENDPOINT`
  environment variable.

- **Logging** — when `UseOtlpExporterForLogging` is `true`, default logging
  providers are cleared and all log records flow through the OTel pipeline.
  This embeds the active trace ID in every log record, enabling trace–log
  correlation in backends such as Grafana.
