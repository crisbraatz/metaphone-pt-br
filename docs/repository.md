# Repository protection

MetaphonePtBr is a public, solo-maintained GitHub project. This guide records the intended policy. Verify the effective settings on GitHub before relying on enforcement.

## Changes to main

1. Create a topic branch from `main`. Use a pull request targeting `main`.
2. In **Settings → Rules → Rulesets**, configure an active branch ruleset for `main` that restricts deletions, blocks force pushes and requires a pull request. Set required approvals to zero so the maintainer can merge their own PR.
3. Require the GitHub Actions check `verify` from [CI](../.github/workflows/ci.yml) after it has run. Confirm the actual check name on the PR. Keep write privileges and publishing credentials out of PR validation.
4. Verify on a test PR that pending or failed validation prevents merging and that a successful run permits the maintainer to merge. Review effective branch rules without attempting destructive pushes.

## Release access

Use a creation-only ruleset for `v*` with an administrator bypass. In a separate ruleset, block changes, deletion and force pushes with no bypass. Limit the `nuget` environment to release tags and configure Trusted Publishing for this repository, workflow and environment. Follow the [deployment guide](deploy.md) for the dry run, checksum verification and publication. A merge alone does not publish a package.

The release workflow checks the previous stable tag against both NuGet and GitHub Releases. It requires one nonempty changelog section for the new version and publishes those notes on GitHub after NuGet indexes the package.
