# 0002. One service instance per airport

- **Date:** 2026-12-10

## Context

The central command app talks to many airports. Each airport's service has to know which airport it is.

## Decision

- Each deployment represents exactly one airport, given by the `AirportInfo` config section (`Code`, `Name`, `TimeZone` as an IANA id).
- The options are validated on start, so a misconfigured instance fails fast.
- The airport code is the service's identity in logs (Serilog `ServiceName`), and later in telemetry. It is the OpenTelemetry `service.name` (ADR-0005).

## Consequences

`appsettings.json` carries no airport values, so every environment must supply them. Development uses ATH. In containers, they come from environment variables (ADR-0004).
