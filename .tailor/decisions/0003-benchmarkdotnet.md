# 3. Use BenchmarkDotNet to measure encoding

Status: Accepted · 2026-12-01

## Context

Encoding time and allocations are priorities across an unknown range of consumer workloads.

## Decision

Use BenchmarkDotNet with `MemoryDiagnoser` in a separate executable project.

## Alternatives

Defer benchmarking until the encoding implementation is available.

## Consequences

Benchmarks record elapsed time and managed allocations per operation under controlled settings. The benchmark dependencies stay outside the library package.
