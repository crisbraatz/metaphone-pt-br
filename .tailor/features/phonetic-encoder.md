# Brazilian Portuguese phonetic encoder

- Slug: `phonetic-encoder`
- Created: 2026-12-02
- Last changed: 2026-12-02

## Problem

Applications need a deterministic phonetic token for a single Brazilian Portuguese word.

## Solution and flow

1. Pass a word to `Metaphone.Encode` or `Metaphone.TryEncode`.
2. The encoder validates the supported alphabet, folds case and accents, and preserves cedilla for rule evaluation.
3. The encoder applies contextual rules from left to right and returns the token. Calls are independent and retain no inputs or tokens.

## Acceptance criteria

| Given | When | Then |
|---|---|---|
| `Cristofer` or `Christopher` | Calling either method | The token is `KRSTF` and `TryEncode` returns true. |
| A null input | Calling either method | `Encode` throws `ArgumentNullException`. `TryEncode` returns false with a null output. |
| An empty input or a word containing unsupported characters | Calling either method | `Encode` throws `ArgumentException`. `TryEncode` returns false with a null output. |
| Case variants or equivalent precomposed and decomposed forms of a supported word | Calling either method | The variants produce the same token. |
| A valid word whose letters are all bypassed, such as `H`, `RR`, or `LH` | Calling either method | The token is empty and `TryEncode` returns true. |
| A word with overlapping rules, such as `Christopher` | Evaluating the rules left to right | The more specific `CHR` rule takes precedence over `CH`. |
| The same contract cases on the `net10.0` and `netstandard2.0` assemblies | Running the xUnit suite against each assembly | The tests confirm the loaded target and pass for the same expected results. |

## Implementation and verification

- Public API and phonetic rules live in `src/MetaphonePtBr`.
- BenchmarkDotNet measures elapsed time and managed allocations with ordinary, accented, and long inputs.
- CI requires a mutation score of at least 90 percent and retains the Stryker.NET report.

## History

| Date | Change |
|---|---|
| 2026-12-02 | Added single-word encoding, validation, phonetic rules, tests, and benchmarks. |
