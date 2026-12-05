# Changelog

## 4.0.0

- Generates deterministic Brazilian Portuguese phonetic tokens for individual words.
- Accepts ASCII letters and the supported Portuguese accents in either case, including equivalent precomposed and decomposed forms. Preserves cedilla for phonetic rule evaluation.
- Provides `Metaphone.Encode`, which throws on invalid input, and `Metaphone.TryEncode`, which returns `false` with a null output for invalid input. A valid word can produce an empty token.
- Targets `net10.0` and `netstandard2.0` with the same public API and token behavior.
