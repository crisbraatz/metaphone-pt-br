# Contributing to MetaphonePtBr

Search the [issue tracker](https://github.com/crisbraatz/metaphone-pt-br/issues) before opening a bug report or proposing a feature. For a phonetic rule change, include representative Brazilian Portuguese words, the tokens you expect, and why those tokens should match or differ. Follow the [security policy](SECURITY.md) for potential vulnerabilities and the [code of conduct](CODE_OF_CONDUCT.md) when participating.

## Develop and test

Fork and clone the repository, then create a branch for your change. Install the .NET SDK pinned in [global.json](global.json). Use the following commands from the repository root to verify your changes.

```sh
dotnet restore MetaphonePtBr.slnx --locked-mode -warnaserror
dotnet format MetaphonePtBr.slnx --no-restore --verify-no-changes
dotnet build MetaphonePtBr.slnx --configuration Release --no-restore -warnaserror
dotnet test --solution MetaphonePtBr.slnx --configuration Release --no-build
dotnet test --project tests/MetaphonePtBr.Tests --configuration Release --no-restore -p:MetaphoneTargetFramework=netstandard2.0
```

Add or update tests for behavior changes. For phonetic changes, use explicit expected tokens so the same test can verify both library targets. The [delivery guide](docs/deploy.md#local-checks) covers package validation and the additional CI checks.

## Benchmarks

For encoder performance changes, use BenchmarkDotNet to measure encoding time and managed allocations for short, long, and accented words.

```sh
dotnet run -c Release --project benchmarks/MetaphonePtBr.Benchmarks -- --filter '*EncodingBenchmarks*'
```

## Submit a pull request

Open a pull request against `main`. The [repository policy](docs/repository.md) requires the `Validate` check before merge. Describe the behavior your change affects, link the relevant issue if there is one, and record the checks you ran.
