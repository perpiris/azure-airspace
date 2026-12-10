# Architecture Decision Records

New ADRs: copy [template.md](template.md) and use the next number. When a new decision adds to an existing ADR, add a line there that links to the new one. When a decision is reversed, write a new ADR and leave the old one as it was, with a note pointing to the new one.

| #    | Decision |
|------|----------|
| 0001 | [Architecture and stack](0001-architecture-and-stack.md) |
| 0002 | [One service instance per airport](0002-one-instance-per-airport.md) |
| 0003 | [Single shared test host](0003-single-shared-test-host.md) |
| 0004 | [Docker and SQL Server](0004-docker-and-sql-server.md) |
| 0005 | [OpenTelemetry and Grafana](0005-opentelemetry-and-grafana.md) |

## Changes so far

- **PR #1 (`07245fd`):** the CI trigger branch changed from `main` to `master`, the repository's default branch.
- **Docker and SQL Server:** `AddInfrastructure()` is now wired up, and registers the EF Core DbContext (ADR-0004).
