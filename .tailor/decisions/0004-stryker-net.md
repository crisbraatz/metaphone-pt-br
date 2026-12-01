# 4. Use Stryker.NET for mutation testing

Status: Accepted · 2026-12-01

## Context

Rule precedence and boundary conditions can produce regressions that ordinary line coverage misses.

## Decision

Configure Stryker.NET as a pinned local .NET tool. Enforce a 90 percent mutation score in CI when the encoder and its tests are implemented.

## Alternatives

Rely on the unit test suite alone.

## Consequences

The mutation check adds a separate CI workload and helps identify rule cases the tests fail to distinguish.
