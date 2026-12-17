# Repository protection

MetaphonePtBr is a public, solo-maintained GitHub project. This guide records the intended policy. Verify the effective settings on GitHub before relying on enforcement.

## Changes to main

1. Create a topic branch from `main`. Use a pull request targeting `main`.
2. In **Settings → Rules → Rulesets**, configure an active branch ruleset for `main` that restricts deletions, blocks force pushes and requires a pull request. Set required approvals to zero so the maintainer can merge their own PR.
3. Require the GitHub Actions check `verify` from [CI](../.github/workflows/ci.yml) after it has run. Confirm the actual check name on the PR. Keep write privileges and publishing credentials out of PR validation.
4. Verify on a test PR that pending or failed validation prevents merging and that a successful run permits the maintainer to merge. Review effective branch rules without attempting destructive pushes.

## Release access

Use a creation-only ruleset for `v*` with an administrator bypass. In a separate ruleset, block changes, deletion and force pushes with no bypass. Limit the `nuget` environment to release tags and configure Trusted Publishing for this repository, workflow and environment. Follow the [deployment guide](deploy.md) for the dry run, checksum verification and publication. A merge alone does not publish a package.

## Preparing a stable release

Before tagging, fetch remote tags and identify the highest stable version for this
product by numeric version order. Compare it with published GitHub Releases and NuGet.
Stop on discrepancies. Review the diff since that tag and explain the proposed
major (incompatible), minor (compatible feature), patch (compatible fix) or no
release decision. Ask the maintainer to confirm the version, including the first
release. Recheck the baseline before creating the tag. Use one nonempty changelog
section for the approved version. Never move an existing tag.
