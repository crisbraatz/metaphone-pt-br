# 1. Target .NET 10 and .NET Standard 2.0

Status: Accepted · 2026-12-01

## Context

The library serves .NET applications with different framework requirements. The development toolchain needs long-term support.

## Decision

Build `net10.0` and `netstandard2.0` assemblies with the .NET 10 LTS SDK and package both under one NuGet identity.

## Alternatives

Target `net10.0` alone to reduce the framework matrix.

## Consequences

Consumers receive the best compatible asset. The build and package validation cover both targets, and behavioral tests must exercise both assets.
