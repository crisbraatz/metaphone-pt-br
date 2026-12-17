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

| ID | Given | When | Then |
|---|---|---|---|
| AC-1 | `Cristofer` or `Christopher` | Calling either method | The token is `KRSTF` and `TryEncode` returns true. |
| AC-2 | A null input | Calling either method | `Encode` throws `ArgumentNullException`. `TryEncode` returns false with a null output. |
| AC-3 | An empty input or a word containing unsupported characters | Calling either method | `Encode` throws `ArgumentException`. `TryEncode` returns false with a null output. |
| AC-4 | Case variants or equivalent precomposed and decomposed forms of a supported word | Calling either method | The variants produce the same token. |
| AC-5 | A valid word whose letters are all bypassed, such as `H`, `RR`, or `LH` | Calling either method | The token is empty and `TryEncode` returns true. |
| AC-6 | A word with overlapping rules, such as `Christopher` | Evaluating the rules left to right | The more specific `CHR` rule takes precedence over `CH`. |
| AC-7 | The same contract cases on the `net10.0` and `netstandard2.0` assemblies | Running the xUnit suite against each assembly | The tests confirm the loaded target and pass for the same expected results. |

## Implementation

- Public API and phonetic rules live in `src/MetaphonePtBr`.
- BenchmarkDotNet measures elapsed time and managed allocations with ordinary, accented, and long inputs.
- CI requires a mutation score of at least 90 percent and retains the Stryker.NET report.

## Verification

Verified locally on 2026-12-17.

| Criterion | Method | Evidence | Verdict |
|---|---|---|---|
| AC-1 | automated | `PhoneticRuleTests.MatchingNameSpellings` and the README consumer return `KRSTF` for both names. | passed |
| AC-2 | automated | `InputContractTests.RejectsNull` checks the exception, parameter and null output. | passed |
| AC-3 | automated | `InputContractTests.RejectsInvalidWords` covers empty and unsupported words through both methods. | passed |
| AC-4 | automated | `FoldsAccentsInBothCases`, `AppliesRulesAfterFoldingAccents` and `IgnoresCulture` check equivalent inputs. | passed |
| AC-5 | automated | `PhoneticRuleTests.ProducesExpectedToken` verifies bypassed letters and empty tokens through both methods. | passed |
| AC-6 | automated | `CAndCedilla` covers CH, CHR and CHRA. `MatchingNameSpellings` covers Christopher. | passed |
| AC-7 | automated | `AssemblyTargetTests.LoadsExpectedLibraryTarget` verifies each loaded assembly. The Release suite passed 416 cases per target. | passed |

## History

| Date | Change |
|---|---|
| 2026-12-02 | Added single-word encoding, validation, phonetic rules, tests, and benchmarks. |
