# MetaphonePtBr

MetaphonePtBr is a .NET library that generates deterministic phonetic tokens for Brazilian Portuguese words. It targets `net10.0` and `netstandard2.0`.

## Installation

```sh
dotnet add package MetaphonePtBr
```

## Usage

```csharp
using MetaphonePtBr;

string token = Metaphone.Encode("Cristofer"); // KRSTF
bool encoded = Metaphone.TryEncode("Christopher", out string? candidate); // true, KRSTF
```

Each call encodes one word. The supported letters are `A–Z` and `ÁÀÂÃÉÊÍÓÔÕÚÜÇ`, in either case. Equivalent accent forms yield the same token. A valid word can yield an empty token.

`Encode` throws `ArgumentNullException` for null and `ArgumentException` for empty or unsupported input. `TryEncode` returns `false` with a null output in those cases.

See the [phonetic conversion rules](https://github.com/crisbraatz/metaphone-pt-br#phonetic-conversion-rules) and [changelog](https://github.com/crisbraatz/metaphone-pt-br/blob/main/CHANGELOG.md).

## Credits and license

The Brazilian Portuguese phonetic rules are based on the work of [Carlos Jordão in metaphone-ptbr](https://github.com/carlosjordao/metaphone-ptbr). MetaphonePtBr is licensed under the [MIT License](https://github.com/crisbraatz/metaphone-pt-br/blob/main/LICENSE).
