# 0004. Docker and SQL Server

- **Date:** 2026-12-10

## Context

The service needs a way to be packaged and run the same way everywhere, and a relational database for the data future features will store.

## Decision

**Docker**

- The API ships as a Docker image built from `src/AzureAirspace.Api/Dockerfile`, with the repository root as the build context. It is a multi-stage build: `sdk:10.0` builds the app and `aspnet:10.0` runs it, as a non-root user, on port 8080.
- One container per airport (ADR-0002). The airport identity comes from environment variables: `AirportInfo__Code`, `AirportInfo__Name`, `AirportInfo__TimeZone`.
- `compose.yaml` runs the API and SQL Server together for local development.

**Database**

- SQL Server, accessed through EF Core. `AzureAirspaceDbContext` lives in Infrastructure, and the connection string is `ConnectionStrings:Database`.
- There are no tables yet. Tables are added with the first feature that needs them.
- Migrations are applied on startup **in Development only**. Other environments apply them as a separate deployment step.
- Two health endpoints:
  - `/health/live` runs no checks. It only shows that the process is serving requests.
  - `/health/ready` runs the checks tagged `ready`, currently the database.

  A database outage makes the instance unready, so it stops taking traffic, but liveness stays healthy, so the orchestrator doesn't restart a container that can't fix the problem.

## Consequences

- The time zone is looked up by its IANA id, so the runtime image must include time-zone data. The default `aspnet` image does; slim or chiseled images may not.
- The tests run in the `Testing` environment, so they never migrate and need no database.
- The local SA password is read from `.env`, which is gitignored. `dotnet run` gets its connection string from user secrets. Real environments must supply their own connection string. A missing connection string stops the app at startup.
- SQL Server connections retry on transient errors (`EnableRetryOnFailure`). Code that opens its own transactions must run through EF's execution strategy.
- CI builds the Docker image, so a broken Dockerfile fails the PR.
- Health probe requests are logged at Verbose, so they don't flood the request log. When a check fails, the health check service still logs it at Error. Telemetry should exclude `/health/*` from traces in the same way.
- With the database down, readiness takes about 16 seconds to fail (the SQL connect timeout), so probe timeouts should allow for that or be treated as "not ready".
- The non-Development migration step is not built yet. It's needed before the first deployment.
