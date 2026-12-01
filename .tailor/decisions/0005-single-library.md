# 5. Use one library project

Status: Accepted · 2026-12-01

## Context

Applications consume one small public API for phonetic encoding.

## Decision

Use one class library with internal components for validation, normalization, and rule evaluation. Keep test and benchmark projects separate.

## Alternatives

Put the phonetic engine in a separate project for independent distribution.

## Consequences

One package owns the public surface and build targets. Internal components can evolve independently of the public method signatures.
