#!/usr/bin/env bash
set -euo pipefail

destination=$1
mkdir -p "$destination"
download=$(mktemp -d)
trap 'rm -rf "$download"' EXIT

curl --fail --silent --show-error --location --retry 3 \
  https://github.com/google/osv-scanner/releases/download/v2.8.0/osv-scanner_linux_amd64 \
  --output "$download/osv-scanner"
curl --fail --silent --show-error --location --retry 3 \
  https://github.com/gitleaks/gitleaks/releases/download/v8.30.1/gitleaks_8.30.1_linux_x64.tar.gz \
  --output "$download/gitleaks.tar.gz"

(
  cd "$download"
  sha256sum -c <<'CHECKSUMS'
8ef2f8645e489d8801cfa658c6e7baca2a51e8972170a09e80bedd4ccb768494  osv-scanner
551f6fc83ea457d62a0d98237cbad105af8d557003051f41f3e7ca7b3f2470eb  gitleaks.tar.gz
CHECKSUMS
  tar -xzf gitleaks.tar.gz gitleaks
)
install -m 0755 "$download/osv-scanner" "$download/gitleaks" "$destination"
