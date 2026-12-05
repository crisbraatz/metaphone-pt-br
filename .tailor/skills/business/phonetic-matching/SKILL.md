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
- Accept ASCII letters and ÁÀÂÃÉÊÍÓÔÕÚÜÇ in either case. Recognize the equivalent precomposed and decomposed forms. Reject whitespace, separators, digits, symbols, unsupported letters, and malformed UTF-16.
- `Encode` throws `ArgumentNullException` for null and `ArgumentException` for other invalid input. `TryEncode` returns false with a null output for invalid input and true with the token for valid input, including an empty token.
- Keep cedilla distinct through normalization. Evaluate contextual rules from left to right and preserve precedence where rules overlap.
- Treat calls independently. Retain no input or token history.
- Produce stable tokens across cultures and supported target frameworks. Use independent expected-token fixtures to check rules and Unicode normalization.
- Measure encoding time and allocations. Keep the package usable in-process from consuming applications.

## Public documentation

- Keep the GitHub and NuGet examples consistent with the public contract and expected-token fixtures.
- Credit Carlos Jordão's metaphone-ptbr work in both readmes. Use absolute resource links in the NuGet readme.
- Keep the documented letter and cluster rules in sync with the encoder, including positional precedence and skipped letters. Verify examples against expected-token fixtures.
- Explain phonetic lookup using practical application examples. Describe equal tokens as candidate matches. Keep the GitHub and NuGet content aligned using portable Markdown in the package.
