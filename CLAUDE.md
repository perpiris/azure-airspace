# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

.NET 10 SDK (pinned in `global.json`). Tests run on **Microsoft.Testing.Platform** (set in `global.json`), so `dotnet test` uses the new `--solution` / `--project` syntax, not VSTest's.

```sh
dotnet build AzureAirspace.slnx
dotnet test --solution AzureAirspace.slnx
dotnet run --project src/AzureAirspace.Api                 # http://localhost:5180, Swagger UI at /swagger in Development
                                                           # needs SQL Server (docker compose up -d sqlserver) and the connection string in user secrets
docker compose up --build                                  # API (http://localhost:8080) + SQL Server + Grafana (http://localhost:3000); SA password from .env (MSSQL_SA_PASSWORD)

# Single test / class (xunit v3 filters)
dotnet test --project tests/AzureAirspace.Tests --filter-method "*GetAirportInfoReturnsConfiguredAirport"
dotnet test --project tests/AzureAirspace.Tests --filter-class "*AirportInfoEndpointTests"

# Whitespace check (CI fails on it); drop --verify-no-changes to fix
dotnet format whitespace AzureAirspace.slnx --verify-no-changes
```

CI (`.github/workflows/ci.yml`, on PRs to `master`) runs Release build, tests, and the whitespace check.

## Build strictness

`Directory.Build.props` makes **every warning an error**, runs analyzers at `latest-recommended`, and enforces `.editorconfig` code style on build. Things that commonly break the build:

- `var` is forbidden everywhere (`csharp_style_var_*` = warning) — use explicit types.
- Unused `using`s (IDE0005), formatting (IDE0055), non-readonly fields that could be readonly.
- CA analyzer rules, e.g. culture-sensitive calls need an `IFormatProvider`/`CultureInfo` (see `Program.cs` Serilog setup), `Uri` instead of string URLs in `HttpClient` calls (see tests).
- `.editorconfig` sets `insert_final_newline = false` for `.cs` files.
- Convention (not enforced by the build): no primary constructors in `src/` — use explicit constructors with `readonly` fields (see `GetAirportInfoHandler`, `AzureAirspaceDbContext`). Test classes in `tests/` do use primary constructors to receive fixtures.

Package versions are centrally managed in `Directory.Packages.props` (with transitive pinning) — `PackageReference` items in `.csproj` files must not specify `Version`.

## Architecture

Clean-architecture layout under `src/`:

- **Domain** — no dependencies (currently empty).
- **Application** — depends on Domain. Features are organized as vertical slices: `Airport/GetAirportInfo/` holds a plain handler class (`GetAirportInfoHandler`, no mediator library) plus its result record. Services are registered in `DependencyInjection.AddApplication()`. Time comes from an injected `TimeProvider`, not `DateTime.Now`.
- **Infrastructure** — depends on Application. `AddInfrastructure(configuration)` registers the EF Core `AzureAirspaceDbContext` (SQL Server, connection string `ConnectionStrings:Database`). Entity configurations go in their own `IEntityTypeConfiguration<T>` classes in this project; the DbContext picks them up via `ApplyConfigurationsFromAssembly`.
- **Api** — ASP.NET Core controllers. Controllers take handlers via `[FromServices]` and map Application results to API contracts in `Contracts/Responses/` (e.g. `AirportInfoResponse.From(...)`); Application types are not returned directly. Service registration and middleware/endpoint setup live in `Extensions/` (`ServiceCollectionExtensions`, `WebApplicationExtensions`); `Program.cs` keeps only the chain of `Add…` calls and the middleware order.

Each deployment represents one airport: `AirportInfoOptions` (config section `AirportInfo`: `Code`, `Name`, `TimeZone` as an IANA id) is validated on start, and `Code` is used as the Serilog `ServiceName` property. Development values are in `appsettings.Development.json`; `appsettings.json` has none, so a non-Development run needs them supplied.

Migrations are applied at startup **only in Development**; other environments are meant to run them as a separate step. Health: `/health/live` runs no checks (process is up); `/health/ready` runs checks tagged `"ready"` (currently the database). Tag new dependency checks `"ready"`, never put them on liveness. Requests to `/health/*` are logged at Verbose so probes don't flood the request log. See `docs/adr/` for the decisions behind the design.

Logging is Serilog: a static bootstrap logger in `Program.cs`, then the full logger configured from the `Serilog` config section. Serilog also forwards events to OpenTelemetry (`writeToProviders`). OpenTelemetry (traces, metrics, logs) exports over OTLP only when `OTEL_EXPORTER_OTLP_ENDPOINT` is set; `service.name` is the airport code (ADR-0005).

## Tests

`tests/AzureAirspace.Tests` holds integration tests over the real API through `AzureAirspaceApiFactory` (`WebApplicationFactory<Program>`), registered as an xunit v3 **assembly fixture** — test classes receive it via primary constructor. It must stay a single shared instance: Serilog's bootstrap logger can be frozen only once per process, and the factory is started eagerly in `InitializeAsync` because lazy start isn't thread-safe across parallel test classes. The factory runs in the `Testing` environment so startup does not migrate, and tests need no database. Test config is injected with `UseSetting("AirportInfo:...")`. Use `TestContext.Current.CancellationToken` for async calls.
