<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="brand/metaphone-pt-br-logo-dark.svg">
    <img alt="MetaphonePtBr" src="brand/metaphone-pt-br-logo-light.svg" width="440">
  </picture>
</p>

<h1 align="center">Phonetic matching for Brazilian Portuguese</h1>

<p align="center">
  <a href="https://www.nuget.org/packages/MetaphonePtBr"><img alt="NuGet version" src="https://img.shields.io/nuget/v/MetaphonePtBr"></a>
  <a href="https://github.com/crisbraatz/metaphone-pt-br/actions/workflows/ci.yml"><img alt="CI status" src="https://github.com/crisbraatz/metaphone-pt-br/actions/workflows/ci.yml/badge.svg?branch=main"></a>
  <a href="#supported-frameworks"><img alt="Targets .NET 10 and .NET Standard 2.0" src="https://img.shields.io/badge/.NET-10.0%20%7C%20Standard%202.0-512BD4"></a>
  <a href="LICENSE"><img alt="MIT license" src="https://img.shields.io/badge/license-MIT-087641"></a>
</p>

MetaphonePtBr turns a word into a deterministic token based on how it sounds in Brazilian Portuguese. Use it to find possible matches among names and other single-word values with different spellings. For example, `Cristofer` and `Christopher` both produce `KRSTF`.

## Installation

Once `4.0.0` is available on NuGet.org, install it with the .NET CLI.

```sh
dotnet add package MetaphonePtBr --version 4.0.0
```

## Usage

Use `Encode` when the input is known to be valid. Use `TryEncode` when the input may contain unsupported characters or come from a user.

```csharp
using System;
using MetaphonePtBr;

string token = Metaphone.Encode("Cristofer"); // KRSTF

if (Metaphone.TryEncode("Christopher", out string? candidate))
{
    bool soundsAlike = string.Equals(token, candidate, StringComparison.Ordinal); // true
}
```

Matching tokens indicate a possible phonetic match. Each call processes one word in memory and keeps no state between calls.

The supported alphabet is `A–Z` plus `ÁÀÂÃÉÊÍÓÔÕÚÜÇ`, in either case. Equivalent precomposed and decomposed forms of supported letters produce the same token. Spaces, punctuation, and digits are unsupported.

| Input | `Encode` | `TryEncode` |
| --- | --- | --- |
| `"Cristofer"` | Returns `"KRSTF"` | Returns `true` with `"KRSTF"` |
| `"H"` | Returns an empty string | Returns `true` with an empty string |
| `null` | Throws `ArgumentNullException` | Returns `false` with `null` |
| Empty string or unsupported input such as `"Ana Maria"` | Throws `ArgumentException` | Returns `false` with `null` |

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
