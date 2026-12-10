# 0003. Single shared test host

- **Date:** 2026-12-10

## Context

Serilog's bootstrap logger can be frozen only once per process, so the API can start only once in a test run. `WebApplicationFactory`'s lazy start is also not thread-safe when test classes run in parallel.

## Decision

Integration tests share one `WebApplicationFactory<Program>`, registered as an xunit v3 assembly fixture and started eagerly in `InitializeAsync`. Test configuration is injected with `UseSetting`.

## Consequences

Every test sees the same host and configuration. Per-test configuration would need a separate test project, or overrides that don't rebuild the host.
