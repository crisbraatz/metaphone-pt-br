# 6. Deliver packages with GitHub Actions and NuGet Trusted Publishing

Status: Accepted · 2026-12-01

## Context

MetaphonePtBr will be distributed through NuGet.org. Releases need repeatable package validation and tightly scoped publication permissions.

## Decision

Use GitHub Actions CI and a release workflow that publishes version tags through NuGet Trusted Publishing with OIDC. Provide a manually triggered packaging dry run.

## Alternatives

Publish validated packages manually to NuGet.org.

## Consequences

The workflow publishes the validated package artifact with temporary authorization. An operator configures the GitHub environment and NuGet.org policy before the first release.
