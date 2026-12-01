# MetaphonePtBr

MetaphonePtBr is a .NET class library for Brazilian Portuguese phonetic matching. Its encoder will turn individual words into stable tokens for approximate search and duplicate detection.

## Project status

The initial scaffold builds one NuGet package targeting `net10.0` and `netstandard2.0`. The phonetic encoder is the first planned feature.

## Development

Install the .NET 10 SDK version specified in [global.json](global.json). Run these commands from the repository root.

```sh
dotnet tool restore
dotnet restore MetaphonePtBr.slnx --locked-mode
dotnet format MetaphonePtBr.slnx --verify-no-changes --no-restore
dotnet build MetaphonePtBr.slnx -c Release --no-restore
dotnet test MetaphonePtBr.slnx -c Release --no-build --no-restore
dotnet pack src/MetaphonePtBr/MetaphonePtBr.csproj -c Release --no-build --no-restore -o artifacts
```

Install OSV-Scanner 2.7.1 and gitleaks 8.30.1 and make both available on your PATH. Enable the repository's pre-commit checks with `git config core.hooksPath .githooks`.

The benchmark runner is in `benchmarks/MetaphonePtBr.Benchmarks`. Benchmark cases and the required mutation check will accompany the encoder and its tests.

See the [release guide](docs/deploy.md) for package validation and publication.

## License

[MIT](LICENSE)
