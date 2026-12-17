# Changelog

## Unreleased

## [4.0.1] - 2026-12-17

### Added

- A runnable candidate-matching example in the GitHub and NuGet readmes, with guidance on empty keys and multi-word searches.
- Package checks for API compatibility with 4.0.0, XML documentation, unexpected runtime dependencies and consistency between the two readmes.
- A release check that requires the tagged commit to belong to the history of `main`.

### Changed

- Updated the development SDK, xUnit, validation workflows and dependency scanner. The public methods, generated tokens and supported target frameworks remain unchanged.
- Documented the pull request policy and security support for the latest stable release.

## [4.0.0] - 2026-12-05

### Added

- Generates deterministic Brazilian Portuguese phonetic tokens for individual words.
- Accepts ASCII letters and the supported Portuguese accents in either case, including equivalent precomposed and decomposed forms. Preserves cedilla for phonetic rule evaluation.
- Provides `Metaphone.Encode`, which throws on invalid input, and `Metaphone.TryEncode`, which returns `false` with a null output for invalid input. A valid word can produce an empty token.
- Targets `net10.0` and `netstandard2.0` with the same public API and token behavior.

[4.0.1]: https://github.com/crisbraatz/metaphone-pt-br/compare/v4.0.0...v4.0.1
[4.0.0]: https://www.nuget.org/packages/MetaphonePtBr/4.0.0
