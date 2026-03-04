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
- **Cycle detection** — dual xxHash fingerprints detect oscillators in O(1) per step
- **Rate limiting** — concurrency limiter on simulation endpoints
- **Request timeouts** — 30-second limit on all simulation requests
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

# Find the final state (returns Oscillator with period=2)
curl -s http://localhost:5064/v1/boards/1/final | jq .
```

## Docker

### Build and run with Docker Compose

```bash
docker compose up --build
```

The API starts on `http://localhost:8080`. The SQLite database is persisted in the
`conway-data` named volume at `/app/data/conway.db`.

### Build the image manually

```bash
docker build -t conway .
docker run -p 8080:8080 conway
```

The Dockerfile uses a multi-stage build: the SDK image compiles a self-contained
binary, and the final image is based on `dotnet/runtime-deps:10.0-noble-chiseled`
for a minimal attack surface. Cross-architecture builds (amd64 / arm64) are
supported via `TARGETARCH`.

## Dev Container

A Dev Container configuration is provided in `.devcontainer/devcontainer.json`.
Open the repository in VS Code and select **Reopen in Container** to start a
pre-configured environment with:

- .NET 10 SDK
- C# DevKit extension
- Docker-in-Docker (for running containers inside the container)
- Port 5064 automatically forwarded and opened in the browser
- `dotnet restore` run on container creation

## API Reference

### POST /v1/boards — Create Board

Creates a board and persists it. Returns `201 Created` with a `Location` header.

**Request body**

| Field      | Type    | Required | Description                        |
|------------|---------|----------|------------------------------------|
| `width`    | integer | yes      | Board width in cells (3–1024)      |
| `height`   | integer | yes      | Board height in cells (3–1024)     |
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
  "period": null,
  "outcome": null
}
```

**Error responses**

| Status | Condition                                        |
|--------|--------------------------------------------------|
| 400    | Width or height outside 3–1024                   |
| 400    | Malformed RLE pattern                            |

---

### GET /v1/boards/{id} — Get Board

Returns the board as stored. Pass `?steps=N` to advance the board by N generations
before returning (the original board is not modified).

**Query parameters**

| Parameter | Type    | Description                                                          |
|-----------|---------|----------------------------------------------------------------------|
| `steps`   | integer | Steps to advance (non-negative). Values above 10,000 are capped. Omit to return as-is |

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
  "period": null,
  "outcome": null
}
```

When `steps` is omitted, `stepCount`, `period`, and `outcome` are `null`.
When the simulation converges before N steps, `outcome` and `period` are set and
`stepCount` reflects the actual number of steps taken.

**Error responses**

| Status | Condition                                           |
|--------|-----------------------------------------------------|
| 400    | Negative `steps` value                              |
| 404    | Board not found                                     |
| 503    | Server too busy (rate limit exceeded)               |
| 504    | Simulation did not complete within 30 seconds       |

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
  "period": 2,
  "outcome": "Oscillator"
}
```

`outcome` is one of:

| Value        | Meaning                                          |
|--------------|--------------------------------------------------|
| `Extinct`    | All cells died                                   |
| `StillLife`  | Pattern is unchanged from the previous generation (period = 1) |
| `Oscillator` | Pattern matches an earlier generation (period ≥ 2) |

`period` is set when `outcome` is `StillLife` (`1`) or `Oscillator` (`2` or more).
It is `null` when `outcome` is `Extinct`.

**Error responses**

| Status | Condition                                           |
|--------|-----------------------------------------------------|
| 404    | Board not found                                     |
| 422    | Board did not converge within 10,000 steps          |
| 503    | Server too busy (rate limit exceeded)               |
| 504    | Simulation did not complete within 30 seconds       |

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

| Pattern  | RLE             |
|----------|-----------------|
| Block    | `2o$2o!`        |
| Blinker  | `3o!`           |
| Glider   | `bob$2bo$3o!`   |
| Beehive  | `b2o$o2bo$b2o!` |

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
| `ConnectionStrings__Conway`     | SQLite connection string override (e.g., for Docker volumes) |

## Testing

```bash
dotnet test Conway.sln
```

The test suite covers:

- **RLE codec** — encode/decode round-trips, edge cases, and error handling (snapshot-tested)
- **Game of Life rules** — cell survival, death, and birth across both `BitboardGeneration` and `BoolArrayGeneration`
- **Simulation engine** — convergence detection for all three terminal states; non-convergence within step cap
- **Repository** — SQLite CRUD and count operations using isolated in-memory databases
- **Endpoint handlers (unit)** — 200/201/400/404/422 responses with mocked repository
- **Endpoint handlers (integration)** — full HTTP round-trips via `WebApplicationFactory` with in-memory SQLite
- **Exception handlers** — mapping of specific exceptions to RFC 7807 Problem Details responses
- **Rate limiter** — concurrency limit enforcement and queue rejection under load

### Integration test setup

`IntegrationTestFixture` wraps `WebApplicationFactory<Program>` and substitutes a
named shared-memory SQLite database. A keep-alive connection prevents the in-memory
database from being destroyed between requests. Individual tests may override
configuration entries via a callback passed to the fixture.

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
├── Observability/              Prometheus + OpenTelemetry setup
├── Policies/                   Rate limiting + request timeout policies
├── Repositories/               IBoardRepository, BoardEntity, SQLite impl
├── Services/
│   ├── Generation/             Cell, BitboardGeneration, BoolArrayGeneration, fingerprinting
│   ├── RLE/                    RleCodec (encode/decode)
│   └── Simulation/             Simulator, SimulationResult
├── Swagger/                    Swashbuckle configuration
└── Program.cs
```

### Design decisions

**Minimal APIs** — Endpoints are registered directly rather than through controllers,
keeping the surface area small and the routing logic explicit.

**Feature folders** — Each endpoint lives in its own directory alongside its handler
and request/response types. This keeps related code co-located and avoids the
controller-centric layout that scatters concerns.

**Repository pattern** — `IBoardRepository` abstracts the database, making the
handlers and health check database-agnostic and keeping all Linq2db/SQLite details
in one place.

**Toroidal topology** — The board wraps at its edges. A cell at column 0 has a
neighbor at column `width - 1`, and vice versa. This faithfully simulates the
classical infinite grid for patterns that do not reach an edge.

**Cycle detection** — `GenerationFingerprint` computes a dual xxHash (xxHash3 +
xxHash64) over the packed cell state after each step. Fingerprints are stored in a
dictionary keyed by fingerprint, with the step number as the value; a repeated
fingerprint indicates the pattern has cycled and the period is computed directly
from the two step numbers. Using two independent hashes makes accidental collisions
effectively impossible while keeping detection at O(1) per step.

**Bitboard representation** — `BitboardGeneration` packs live cells into 64-bit
words, enabling word-level neighbor counting and state transitions. This is
significantly more cache-friendly than a bool array for large boards.

**Rate limiting** — The "Simulation" concurrency policy allows at most
`Environment.ProcessorCount` simultaneous simulation requests and queues up to the
same count, rejecting excess requests with `503 Service Unavailable`. This prevents
unbounded resource usage from large or long-running simulations.

**Request timeouts** — A 30-second timeout is applied to all simulation endpoints.
When the timeout fires, `OperationCanceledException` propagates through the
simulation and is caught by `OperationCanceledExceptionHandler`, which returns
`504 Gateway Timeout`.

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
