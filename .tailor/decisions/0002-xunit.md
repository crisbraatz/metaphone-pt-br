# 2. Use xUnit.net v3 for unit tests

Status: Accepted · 2026-12-01

## Context

Phonetic rules have multiple input patterns and explicit expected tokens.

## Decision

Use xUnit.net v3 in a dedicated test project. Express related rule cases as parameterized tests.

## Alternatives

MSTest offers data-driven tests and Microsoft tooling integration.

## Consequences

Tests can describe rule behavior as tables. Test dependencies remain in the development project.
