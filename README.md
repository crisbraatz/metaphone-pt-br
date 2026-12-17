<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="brand/metaphone-pt-br-logo-dark.svg">
    <img alt="MetaphonePtBr" src="brand/metaphone-pt-br-logo-light.svg" width="440">
  </picture>
</p>

<h1 align="center">Phonetic matching for Brazilian Portuguese</h1>

<p align="center">
  <a href="LICENSE"><img alt="MIT license" src="https://img.shields.io/badge/license-MIT-087641"></a>
  <a href="https://github.com/crisbraatz/metaphone-pt-br/actions/workflows/ci.yml"><img alt="CI status" src="https://github.com/crisbraatz/metaphone-pt-br/actions/workflows/ci.yml/badge.svg?branch=main"></a>
  <a href="https://www.nuget.org/packages/MetaphonePtBr"><img alt="NuGet version" src="https://img.shields.io/nuget/v/MetaphonePtBr"></a>
  <a href="#supported-frameworks"><img alt="Targets .NET 10 and .NET Standard 2.0" src="https://img.shields.io/badge/.NET-10.0%20%7C%20Standard%202.0-512BD4"></a>
</p>

**Find Brazilian Portuguese words that sound alike even when their spelling differs.** MetaphonePtBr turns one word into a phonetic key. For example, `Casa` and `Caza` both produce `KZ`. Use the key to find candidates for a search or duplicate check, then compare the original records before deciding whether they match.

The [NuGet package](https://www.nuget.org/packages/MetaphonePtBr) supports .NET 10 and .NET Standard 2.0. It runs in memory and keeps no state between calls.

## Install

From the directory containing your .NET project, run:

```sh
dotnet add package MetaphonePtBr
```

## Find a candidate match

```csharp
using System;
using MetaphonePtBr;

string storedKey = Metaphone.Encode("Cristofer");
string query = "Christopher";

if (Metaphone.TryEncode(query, out string? queryKey) &&
    queryKey.Length > 0 && queryKey == storedKey)
{
    Console.WriteLine($"Candidate match: {queryKey}");
}
```

This prints `Candidate match: KRSTF`. Use `Encode` for validated input and `TryEncode` when a user can enter an unsupported word.

## Input and return values

Pass one word at a time. The supported alphabet is `A–Z` plus `ÁÀÂÃÉÊÍÓÔÕÚÜÇ`, in either case. Equivalent precomposed and decomposed forms of supported letters produce the same token. Spaces, punctuation and digits are unsupported.

| Input | `Encode` | `TryEncode` |
| --- | --- | --- |
| `"Cristofer"` | Returns `"KRSTF"` | Returns `true` with `"KRSTF"` |
| `"H"` | Returns an empty string | Returns `true` with an empty string |
| `null` | Throws `ArgumentNullException` | Returns `false` with `null` |
| Empty string or unsupported input such as `"Ana Maria"` | Throws `ArgumentException` | Returns `false` with `null` |

## Use keys in a search index

- **Names** — Split a full name into words before encoding. Store nonempty keys alongside the original spelling and apply the same splitting rules to queries.
- **Duplicates** — Group records by key, then check other fields before merging. Different people can share a key.
- **Addresses and products** — Index words from street or product names. Keep house numbers and product codes in separate fields for exact comparisons.

Skip empty keys when indexing. Otherwise, unrelated words such as `H` and `LH` would match each other.

## Phonetic conversion rules

The encoder folds case and supported vowel accents to uppercase base letters and preserves `Ç`. It then applies the rules from left to right. In the tables, the conversion describes the contribution of the named letter or cluster, and the examples show complete tokens. Vowels are `A`, `E`, `I`, `O`, and `U`.

| Letter or cluster | Conversion | Example |
| --- | --- | --- |
| Vowels | Keep the first letter if it is a vowel. Omit other vowels unless the initial `H` rule keeps one. | `AEIOU` → `A` |
| `B D F J K M V` | Keep the letter. | `BDFJKMV` → `BDFJKMV` |
| `CH` | Emit `K` before `R` or `X` elsewhere. Consume the `H` and evaluate any `R` in its own position. | `CHRA` → `KR`, `Chaves` → `XVS` |
| `C` outside `CH` | Emit `S` before `E` or `I`. Skip `C` before `K` or `Q`. Emit `K` elsewhere. | `CE` → `S`, `CK` → `K`, `AC` → `AK` |
| `Ç` | Emit `S`. | `Açaí` → `AS` |
| `G` | Emit `J` before `E` or `I`. For `GH`, emit `J` before a vowel and `GJ` otherwise, consuming the `H`. Keep `G` elsewhere. | `GE` → `J`, `GHA` → `J`, `GH` → `GJ` |
| `H` | At the start of a word, keep and consume the following vowel if present. Otherwise skip `H` outside the cluster rules. | `HA` → `A`, `BHA` → `B` |
| `L` | Skip `LH`. Elsewhere, keep `L` at the start of a word or before a vowel and skip it in other positions. | `Filho` → `F`, `BLA` → `BL`, `AL` → `A` |
| `N` | Emit `M` at the end of a word. Elsewhere, skip `N` before `H` or immediately after another `N`. Keep it in other positions. | `AN` → `AM`, `ANHA` → `A`, `ANNA` → `AN` |
| `P` | Emit `F` before `H`. Keep `P` elsewhere. | `PH` → `F`, `Pão` → `P` |
| `Q` | Emit `K`. | `Queijo` → `KJ` |
| `R` | Skip `R` at the start or end of a word. In other positions, skip the pair when another `R` follows and keep a single `R`. | `RA` → `""`, `AR` → `A`, `ARRA` → `A`, `BARA` → `BR` |
| `SS`, `SH`, `SCH` | Emit `S` for `SS` and `X` for `SH` or `SCH`. Consume the full cluster. | `Cassa` → `KS`, `SH` → `X`, `SCH` → `X` |
| Other `SC` clusters | Emit `SK` before `A`, `O`, or `U`. Emit `S` elsewhere. Consume the `C`. | `SCA` → `SK`, `SCE` → `S` |
| Standalone `S` | Emit `Z` between vowels and `S` elsewhere. | `Casa` → `KZ`, `AS` → `AS` |
| `T` | Keep `T`, including in `TH` where `H` is silent. | `THA` → `T` |
| `W` | Emit `V` before a vowel, `L`, or `R`. Skip it elsewhere. | `William` → `VLM`, `WR` → `V`, `AW` → `A` |
| `X` | Apply the first matching rule in the table below. | `EXA` → `EZ`, `TAXA` → `TKS` |
| `Y` | Emit `I`. | `AY` → `AI` |
| `Z` | Emit `S` at the end of a word or `Z` elsewhere. | `Luiz` → `LS`, `Caza` → `KZ` |

### Rules for X

| Position or neighboring letters | Conversion | Example |
| --- | --- | --- |
| At the start or end of a word | Emit `X`. | `X` → `X`, `DAX` → `DX` |
| After word-initial `E` and before a vowel | Emit `Z`. | `EXE` → `EZ` |
| After `E` and before `E` or `I` | Emit `X`. | `BEXE` → `BX` |
| After `E` and before `C`, `P`, or `T` | Emit `S`. Consume the next letter only if it is `C`. | `EXC` → `ES`, `EXP` → `ESP`, `EXT` → `EST` |
| After `E` in other positions | Emit `KS`. | `BEXA` → `BKS` |
| After `A`, `I`, `O`, or `U` | Emit `KS` if that vowel starts the word or follows a letter outside the set of vowels and `C K G L R X`. Emit `X` otherwise. | `AXA` → `AKS`, `TAXA` → `TKS`, `CAXA` → `KX` |
| All other positions | Emit `X`. | `DBXA` → `DBX` |

## Supported frameworks

The NuGet package includes assemblies for `net10.0` and `netstandard2.0`. Both expose the same API and are verified by the same test suite.

## Project resources

| Resource | Where to go |
| --- | --- |
| Development and benchmarks | [Contributing guide](CONTRIBUTING.md) |
| Questions and bug reports | [Support](SUPPORT.md) |
| Private vulnerability reports | [Security policy](SECURITY.md) |
| Community expectations | [Code of conduct](CODE_OF_CONDUCT.md) |
| Release notes and publishing | [Changelog](CHANGELOG.md) and [NuGet delivery guide](docs/deploy.md) |

## Credits

The Brazilian Portuguese phonetic rules are based on the work of [Carlos Jordão in metaphone-ptbr](https://github.com/carlosjordao/metaphone-ptbr).

## License

[MIT](LICENSE)
