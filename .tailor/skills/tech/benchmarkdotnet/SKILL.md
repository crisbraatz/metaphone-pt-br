---
name: benchmarkdotnet
description: Design and validate repeatable microbenchmarks for phonetic encoding time and memory allocations.
license: MIT
---

# BenchmarkDotNet

Keep the benchmark project separate from the library package. Use the repository's pinned BenchmarkDotNet dependency and run measurements in Release.

- Measure the public encoder with representative inputs. Vary length and Unicode representation while keeping the set compact enough to run routinely.
- Prepare inputs outside the timed method. Return the token so the computed result remains observable.
- Use the default measurement job for published results. Use a dry job to check that a benchmark can execute.
- Use `MemoryDiagnoser` to report managed bytes allocated per operation alongside execution time.
- Compare results under the same runtime, architecture, and machine conditions. Record the environment and input groups with results. Use a baseline only when the compared cases perform equivalent work.

## References

- [BenchmarkDotNet overview](https://benchmarkdotnet.org/articles/overview.html)
- [BenchmarkDotNet good practices](https://benchmarkdotnet.org/articles/guides/good-practices.html)
- [Memory allocation diagnoser](https://benchmarkdotnet.org/articles/configs/diagnosers.html)
- [BenchmarkDotNet v0.15.8 release](https://github.com/dotnet/BenchmarkDotNet/releases/tag/v0.15.8)

BenchmarkDotNet v0.15.8 and official documentation. Documentation accessed on 2026-12-17.
