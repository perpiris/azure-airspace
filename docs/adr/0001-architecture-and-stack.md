# 0001. Architecture and stack

- **Date:** 2026-12-10

## Context

A new backend service needs a runtime, an API style, and a code structure that keeps business logic apart from the web host and from external dependencies.

## Decision

**Stack**

- .NET 10 (LTS). The SDK is pinned in `global.json`.
- ASP.NET Core controllers, not Minimal APIs. API contracts in `Api/Contracts` are mapped from Application results.
- Built-in OpenAPI, with Swagger UI in Development only.
- Serilog for logging: a bootstrap logger, then the full logger configured from the `Serilog` config section, with request logging.
- xunit v3 on Microsoft.Testing.Platform.
- SQL Server through EF Core, packaged and run with Docker (see ADR-0004).
- GitHub Actions CI on pull requests to `master`: build, tests, and a whitespace check.

**Architecture**

- Clean architecture, with dependencies pointing inwards: Domain ← Application ← Infrastructure ← Api (Api is the composition root). Each layer has its own `Add<Layer>()` in `DependencyInjection.cs`.
- The Application layer is organised by feature (`<Area>/<UseCase>/`). Each use case is a plain handler class registered in DI and injected into controllers with `[FromServices]`. There is no mediator library.
- Time comes from an injected `TimeProvider`.

**Build**

- Warnings are errors, analyzers run at `latest-recommended`, and `.editorconfig` is enforced on build.
- Central package management with transitive pinning. `.csproj` files carry no versions.

## Consequences

- Cross-cutting concerns go in ASP.NET Core middleware or filters, not in mediator pipeline behaviours.
- New code must satisfy the analyzers up front (no `var`, no unused usings, and so on).
- The Domain project is empty for now.
