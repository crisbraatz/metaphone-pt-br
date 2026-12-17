---
name: stryker-net
description: Configure and review Stryker.NET mutation results for the phonetic encoder.
license: MIT
---

# Stryker.NET

Pin the stable Stryker.NET version in the repository tool manifest. Point the configuration at the library and the xUnit test project, and select a runnable test target with a supported runner.

- Keep the required mutation job inactive until the encoder and its tests exist. When enabled, fail CI below a mutation score of 90 percent.
- Scope mutation to library code. Confirm that valid test execution and a nonempty mutation report precede any score assessment.
- Inspect surviving mutations and add tests where an observable contract change went undetected. Review timeouts and build failures separately from surviving mutations.
- Keep report artifacts available in CI. Treat equivalent mutants as a documented case-by-case decision.

## References

- [Stryker.NET configuration](https://stryker-mutator.io/docs/stryker-net/configuration/)
- [Stryker.NET 5.2.0](https://github.com/stryker-mutator/stryker-net/releases/tag/dotnet-stryker@5.2.0)

Stryker.NET 5.2.0 and official documentation. Documentation accessed on 2026-12-17.
