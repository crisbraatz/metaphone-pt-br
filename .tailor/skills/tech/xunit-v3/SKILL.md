---
name: xunit-v3
description: Write and run xUnit.net v3 tests for the phonetic encoder and its public contract.
license: MIT
---

# xUnit.net v3

Keep the test project separate from the NuGet library. Use the project's pinned stable xUnit.net v3 dependencies and its configured test runner.

## Test the public behavior

- Use a fact for an invariant and a theory when the expected behavior is defined by a set of inputs.
- Use inline data for small sets of constant values. Use typed `TheoryData<...>` or `TheoryDataRow<...>` values through `MemberData` for larger or shared sets.
- Group inputs by the behavior they exercise. Include valid empty tokens, invalid input, equivalent Unicode representations, and position-dependent rules when implementing those behaviors.
- Assert the expected token, return value, or exception at the public entry point. Keep expected values independent of the encoder so changes in the implementation cannot change its own oracle.
- Keep tests independent of execution order and the host culture. Scope and restore any culture change inside a test that specifically exercises it.

## Verify

Run the configured test command for the relevant project and then the full solution. When verifying both library assemblies, confirm which assembly each test run references. .NET Standard is an API target, so test that asset through a runnable consumer.

## References

- [Getting started with xUnit.net v3](https://xunit.net/docs/getting-started/v3/getting-started)
- [Theory data attributes](https://xunit.net/docs/getting-started/v3/theory-data-attributes)
- [Typed member data analyzer](https://xunit.net/xunit.analyzers/rules/xUnit1042)

xUnit.net v3 4.0.4 documentation accessed on 2026-12-17.
