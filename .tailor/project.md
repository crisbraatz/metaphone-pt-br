# MetaphonePtBr

## Business

MetaphonePtBr is an MIT-licensed .NET library for Brazilian Portuguese phonetic matching. Application developers use its tokens to find approximate matches and potential duplicates in names, addresses, products, and similar records.

The product encodes a single supported word per call. Inputs with equivalent supported accent forms produce the same deterministic result. Workload volume is unknown. Encoding time and managed allocations are performance priorities. Documentation and diagnostics use English.

## Platforms and environments

An in-process NuGet library targets `net10.0` and `netstandard2.0`. Development runs locally, validation in GitHub Actions, and package distribution on NuGet.org.

## Stack

| Technology | Version | Purpose |
|---|---|---|
| .NET SDK and C# | 10.0.404 and C# 14 | Reproducible builds for two library targets |
| xUnit.net v3 | 4.0.3 | Public contract and rule tests |
| BenchmarkDotNet | 0.15.8 | Time and allocation measurements |
| Stryker.NET | 5.2.0 | Mutation testing |
| OSV-Scanner | 2.7.1 | Dependency vulnerability checks |
| gitleaks | 8.30.1 | Secret scanning |

## Architecture

The package contains one class library. The encoder exposes `Metaphone.Encode` and `Metaphone.TryEncode` and applies validation, normalization, and phonetic rules in-process. Both build targets share the public contract and token behavior. Each call is independent. Tests and benchmarks live in separate development projects.

## Delivery

GitHub Actions validates pull requests and the main branch through [CI](../.github/workflows/ci.yml). The [release workflow](../.github/workflows/release.yml) validates a dry run on manual dispatch and publishes version-tagged packages to NuGet.org with Trusted Publishing. The [deployment guide](../docs/deploy.md) provides operator setup and release steps.

## Brand

The [brand assets](../brand/) use a waveform inside a flag-inspired mark in green, yellow, blue, and white. The Inter Semibold wordmark has two contrast variants. The [Open Graph asset](../brand/metaphone-pt-br.png) centers the complete logo on deep green.

## Features

- [Brazilian Portuguese phonetic encoder](features/phonetic-encoder.md) handles single-word validation, accent normalization, and contextual phonetic rules. The same xUnit suite runs against both package assemblies. CI enforces a 90 percent mutation score.
- [Public project documentation](features/public-project-documentation.md) provides separate GitHub and NuGet readmes, a reference for the phonetic conversion rules, community guides, templates, and release notes.

## Pending

Publish the reviewed `4.0.0` package when ready. After publication, restore the requirement for a pull request and the `Validate` status check on `main`.

## History

| Date | Command | Summary |
|---|---|---|
| 2026-12-01 | `tailor-new-project` | Established the library scaffold and package delivery workflow. |
| 2026-12-02 | `tailor-add-feature` | Added the phonetic encoder, tests for both package assets, and performance and mutation checks. |
| 2026-12-04 | `tailor-add-feature` | Prepared the public documentation and validated the `4.0.0` package. |
| 2026-12-05 | `tailor-change-feature` | Documented the phonetic conversion rules and simplified installation and usage in both readmes. |
| 2026-12-05 | `tailor-change-feature` | Explained practical uses for phonetic tokens in both readmes and aligned their content. |
