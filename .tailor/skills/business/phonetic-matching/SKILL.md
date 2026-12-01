---
name: phonetic-matching
description: Apply the MetaphonePtBr input and token contract when working on the encoder and its tests.
---

# Brazilian Portuguese phonetic matching

## Goal

Generate a phonetic token from one Brazilian Portuguese word. Applications use equal tokens to identify search matches and potential duplicates in names, addresses, products, and similar records.

## Terms

- **Word** means one input made of supported letters and their supported accent forms.
- **Normalized word** means the validated representation used to evaluate phonetic rules.
- **Phonetic rule** means a position-dependent mapping from part of the normalized word to its token contribution.
- **Token** means the deterministic result used for comparison. An empty token is a valid result when all letters are bypassed.

## Business rules

- The public entry points are `Metaphone.Encode` and `Metaphone.TryEncode`.
- Accept one word and recognize supported precomposed and decomposed accents. Reject whitespace, separators, digits, symbols, and unsupported letters.
- `Encode` throws `ArgumentNullException` for null and `ArgumentException` for other invalid input. `TryEncode` returns false for invalid input and true for valid input, including an empty token.
- Produce stable tokens across cultures and supported target frameworks. Use independent expected-token fixtures to check rules and Unicode normalization.
- Measure encoding time and allocations. Keep the package usable in-process from consuming applications.
