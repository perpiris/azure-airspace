# Project Brief: Azure Airspace

## Purpose

Azure Airspace is a backend service that exposes information about an airport to a central command application. One instance of the service runs per airport. The airport it represents is set by configuration, not by code.

## Current scope (as of 2026-12-10)

- A single endpoint, `GET /api/airport-info`, that returns the airport's code, name, IANA time zone and current local time.
- The airport identity (`AirportInfo:Code`, `Name`, `TimeZone`) is validated at startup, so the service refuses to start without it.
- Structured logging (Serilog), tagged with the airport code as `ServiceName`.
- OpenAPI document and Swagger UI, in Development only.
- A SQL Server database through EF Core (no tables yet), with liveness (`/health/live`) and readiness (`/health/ready`, which checks the database) endpoints.
- OpenTelemetry traces, metrics and logs over OTLP, with the airport code as the service name. Locally they go to Grafana (`grafana/otel-lgtm` in `compose.yaml`).
- A Docker image, and a `compose.yaml` that runs the API, SQL Server and Grafana together locally.
- Integration tests against the real API, and CI on pull requests to `master`.

## Planned or implied

These are signalled in the code but not yet built:

- A migration step for non-Development environments.
- A domain model (the Domain project is empty).

## Open questions

- What does the central command app need beyond basic airport info?
- Which Azure service will host the containers, and how does the central command app discover each airport's instance?
- Authentication and authorization between the central command app and airport services. `UseAuthorization()` is in the pipeline, but no scheme is configured.

## Technology

.NET 10 (LTS), ASP.NET Core controllers, EF Core on SQL Server, Docker, Serilog, OpenTelemetry with Grafana, xunit v3 on Microsoft.Testing.Platform, GitHub Actions. See [the ADRs](adr/README.md) for the reasoning.
