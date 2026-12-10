# 0005. OpenTelemetry and Grafana

- **Date:** 2026-12-10

## Context

Each airport runs its own instance (ADR-0002), and the central command app will call several of them. To follow a request across services, and to see how each instance behaves, the service needs traces, metrics and logs in one place.

## Decision

- The API uses the OpenTelemetry .NET SDK and exports over **OTLP**, the vendor-neutral protocol. The backend can change without code changes.
- `service.name` is the airport code (`AirportInfo:Code`), the same identity as in the logs.
- **Traces:** incoming requests (ASP.NET Core) and SQL queries (SqlClient, which EF Core uses). `/health/*` requests are not traced.
- **Metrics:** the meters ASP.NET Core, Kestrel and the .NET runtime publish themselves.
- **Logs:** Serilog stays the logger and also hands its events to OpenTelemetry (`writeToProviders`), so logs are exported with their trace id.
- Export is on only when `OTEL_EXPORTER_OTLP_ENDPOINT` is set.
- Locally, `compose.yaml` runs `grafana/otel-lgtm`: an OpenTelemetry Collector with Tempo (traces), Prometheus (metrics), Loki (logs) and Grafana on http://localhost:3000.

## Consequences

- `docker compose up` sends telemetry to Grafana. `dotnet run` does too (via `launchSettings.json`), if the `lgtm` container is running.
- Tests set no endpoint, so they export nothing.
- `otel-lgtm` is for development: it keeps data only as long as its container. Production needs a real backend (self-hosted Grafana stack, Grafana Cloud or Azure Monitor), set by the endpoint.
- The default logging providers are cleared, so the console shows only Serilog's output.