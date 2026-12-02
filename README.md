# MetaphonePtBr

MetaphonePtBr encodes individual Brazilian Portuguese words into deterministic phonetic tokens. The NuGet package targets `net10.0` and `netstandard2.0`.

## Usage

```csharp
using MetaphonePtBr;

string token = Metaphone.Encode("Cristofer"); // KRSTF

if (Metaphone.TryEncode("Christopher", out string? result))
{
    Console.WriteLine(result); // KRSTF
}
```

Each call processes one word in memory. The accepted alphabet is `A–Z` plus `ÁÀÂÃÉÊÍÓÔÕÚÜÇ`, in either case. Equivalent precomposed and decomposed accent forms produce the same token. `Ç` has its own phonetic rule.

| Input | `Encode` | `TryEncode` |
|---|---|---|
| Valid word | Returns the token | Returns `true` and sets the output to the token |
| Valid word with all letters bypassed, such as `H` | Returns an empty string | Returns `true` and sets the output to an empty string |
| `null` | Throws `ArgumentNullException` | Returns `false` and sets the output to `null` |
| Empty string or unsupported input, such as `"Ana Maria"` | Throws `ArgumentException` | Returns `false` and sets the output to `null` |

## Development

Install the .NET 10 SDK version specified in [global.json](global.json). Run these commands from the repository root.

```sh
dotnet tool restore
dotnet restore MetaphonePtBr.slnx --locked-mode
dotnet format MetaphonePtBr.slnx --verify-no-changes --no-restore
dotnet build MetaphonePtBr.slnx -c Release --no-restore
dotnet test --solution MetaphonePtBr.slnx -c Release --no-build
dotnet test --project tests/MetaphonePtBr.Tests -c Release --no-restore -p:MetaphoneTargetFramework=netstandard2.0
dotnet pack src/MetaphonePtBr/MetaphonePtBr.csproj -c Release --no-build --no-restore -o artifacts
```

Install OSV-Scanner 2.7.1 and gitleaks 8.30.1 and make both available on your PATH. Enable the repository's pre-commit checks with `git config core.hooksPath .githooks`.

The benchmarks measure encoding time and managed allocations for short, long, and accented words. Run them in Release.

```sh
dotnet run -c Release --project benchmarks/MetaphonePtBr.Benchmarks -- --filter '*EncodingBenchmarks*'
```

See the [release guide](docs/deploy.md) for package validation and publication.

## License

[MIT](LICENSE)
