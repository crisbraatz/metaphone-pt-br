---
name: csharp-library-style
description: Apply the project's C# formatting, naming, and analyzer rules when writing or reviewing the library, tests, and benchmarks.
license: MIT
---

# C# library style

Use `formatter.editorconfig` as the root `.editorconfig` and import `analyzers.props` in `Directory.Build.props`. Keep compiler and enabled analyzer diagnostics at error severity.

Use one public type per file, with the file named after the type. Keep fields above methods, use full names, and write comments for decisions and public contracts. Follow the examples in `idioms.md`.

Restore the solution, run `dotnet format --verify-no-changes --no-restore`, and build in Release with warnings as errors. Review rules that require human judgment alongside those checks.
