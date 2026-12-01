#!/usr/bin/env bash
set -euo pipefail

cd "$(dirname "$0")/.."
project=src/MetaphonePtBr/MetaphonePtBr.csproj
output=${1:-artifacts/package}
expected_tag=${2:-}
version=$(dotnet msbuild "$project" -nologo -p:Configuration=Release -getProperty:PackageVersion)

if [[ -n "$expected_tag" ]]; then
  if [[ ! "$expected_tag" =~ ^v(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)$ ]]; then
    printf 'Invalid release tag %s. Expected vX.Y.Z.\n' "$expected_tag" >&2
    exit 1
  fi
  if [[ "$expected_tag" != "v$version" ]]; then
    printf 'Release tag %s does not match package version %s.\n' "$expected_tag" "$version" >&2
    exit 1
  fi
fi

dotnet pack "$project" --configuration Release --no-build --output "$output" -warnaserror
python3 eng/validate-package.py "$output" "$version"
