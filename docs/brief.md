# Project Brief: Azure Airspace

## Purpose

Azure Airspace is a backend service that exposes information about an airport to a central command application. One instance of the service runs per airport. The airport it represents is set by configuration, not by code.

## Current scope (as of 2026-12-10)

- A single endpoint, `GET /api/airport-info`, that returns the airport's code, name, IANA time zone and current local time.
- The airport identity (`AirportInfo:Code`, `Name`, `TimeZone`) is validated at startup, so the service refuses to start without it.
- Structured logging (Serilog), tagged with the airport code as `ServiceName`.
- OpenAPI document and Swagger UI, in Development only.
- Integration tests against the real API, and CI on pull requests to `master`.

## Planned or implied

These are signalled in the code but not yet built:

- Telemetry that uses the airport code as the service name (`Program.cs` comment).
- An Infrastructure layer for external dependencies (`AddInfrastructure()` exists but is empty and not wired up).
- A domain model (the Domain project is empty).

## Open questions

- What does the central command app need beyond basic airport info?
- How will instances be deployed and discovered (Azure hosting model, one deployment per airport)?
- Authentication and authorization between the central command app and airport services. `UseAuthorization()` is in the pipeline, but no scheme is configured.

## Technology

.NET 10 (LTS), ASP.NET Core controllers, Serilog, xunit v3 on Microsoft.Testing.Platform, GitHub Actions. See [the ADRs](adr/README.md) for the reasoning.
