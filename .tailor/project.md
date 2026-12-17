# MetaphonePtBr

## Business

MetaphonePtBr is an MIT-licensed .NET library for Brazilian Portuguese phonetic matching. Application developers use its tokens to find approximate matches and potential duplicates in names, addresses, products, and similar records.

The product encodes a single supported word per call. Inputs with equivalent supported accent forms produce the same deterministic result. Workload volume is unknown. Encoding time and managed allocations are performance priorities. Documentation and diagnostics use English.

## Platforms and environments

An in-process NuGet library targets `net10.0` and `netstandard2.0`. Development runs locally, validation in GitHub Actions, and package distribution on NuGet.org.

## Stack

| Technology | Version | Purpose |
|---|---|---|
| .NET SDK and C# | 10.0.405 and C# 14 | Reproducible builds for two library targets |
| xUnit.net v3 | 4.0.4 | Public contract and rule tests |
| BenchmarkDotNet | 0.15.8 | Time and allocation measurements |
| Stryker.NET | 5.2.0 | Mutation testing |
| OSV-Scanner | 2.8.0 | Dependency vulnerability checks |
| gitleaks | 8.30.1 | Secret scanning |

## Architecture

The package contains one class library. The encoder exposes `Metaphone.Encode` and `Metaphone.TryEncode` and applies validation, normalization, and phonetic rules in-process. Both build targets share the public contract and token behavior. Each call is independent. Tests and benchmarks live in separate development projects.

## Delivery and repository

Developers install [MetaphonePtBr on NuGet.org](https://www.nuget.org/packages/MetaphonePtBr). Use the NuGet listing for the current published version. The public GitHub project has one maintainer. Create a branch from `main` and open a PR back to `main`. The [repository policy](../docs/repository.md) requires `Validate`, permits self-merge, blocks deletion and force pushes, and restricts release access. Local validation passed for both assemblies and the NuGet archive. See the linked workflows for remote validation status.

GitHub Actions validates pull requests and the main branch through [CI](../.github/workflows/ci.yml). The [release workflow](../.github/workflows/release.yml) validates a dry run on manual dispatch and publishes version-tagged packages to NuGet.org with Trusted Publishing. The [deployment guide](../docs/deploy.md) provides operator setup and release steps.

### Brand

The [brand assets](../brand/) use a waveform inside a flag-inspired mark in green, yellow, blue, and white. The Inter Semibold wordmark has two contrast variants. The [Open Graph asset](../brand/metaphone-pt-br.png) centers the complete logo on deep green.

## Features

- [Public project documentation](features/public-project-documentation.md) (2026-12-17) covers GitHub and NuGet readmes, phonetic examples, package checks and release guidance.
- [Brazilian Portuguese phonetic encoder](features/phonetic-encoder.md) (2026-12-02) validates single words and applies contextual rules with the same contract on both targets.

## Pending

No inherited compiler warnings or readability debt. Stryker 5.2.0 labels its MTP runner as preview. Verify results against the independent test runs on both assemblies. Publish only from an authorized, verified release tag on main.

## History

| Date | Command | Summary |
|---|---|---|
| 2026-12-01 | `tailor-new-project` | Established the library scaffold and package delivery workflow. |
| 2026-12-02 | `tailor-add-feature` | Added the phonetic encoder, tests for both package assets, and performance and mutation checks. |
| 2026-12-04 | `tailor-add-feature` | Prepared the public documentation and validated the `4.0.0` package. |
| 2026-12-05 | `tailor-change-feature` | Documented the phonetic conversion rules and simplified installation and usage in both readmes. |
| 2026-12-05 | `tailor-change-feature` | Explained practical uses for phonetic tokens in both readmes and aligned their content. |
| 2026-12-17 | `tailor-update-stack` | Updated the .NET 10 LTS SDK, xUnit, scanner and GitHub Actions. Verified locked builds, both targets and the mutation threshold after each update. |
| 2026-12-17 | Documentation and packaging | Prepared 4.0.1 locally, checked compatibility with 4.0.0 and verified the shared README example and 54 conversions. |
| 2026-12-17 | `tailor-update-skills` | Reviewed five technology skills and C# style. Refreshed generated references and Trusted Publishing guidance. |
