# Architecture Decision Records

New ADRs: copy [template.md](template.md) and use the next number. When a decision changes, add a new ADR that replaces the old one.

| #    | Decision |
|------|----------|
| 0001 | [Architecture and stack](0001-architecture-and-stack.md) |
| 0002 | [One service instance per airport](0002-one-instance-per-airport.md) |
| 0003 | [Single shared test host](0003-single-shared-test-host.md) |

## Changes so far

- **PR #1 (`07245fd`):** the CI trigger branch changed from `main` to `master`, the repository's default branch.
- **Not yet wired up:** `AddInfrastructure()` is never called from `Program.cs`. It must be added once Infrastructure registers anything.
