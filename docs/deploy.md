# NuGet delivery

The [CI workflow](../.github/workflows/ci.yml) validates pull requests into `main` and pushes to `main`. It restores locked dependencies, checks formatting, builds the entire solution with warnings treated as errors, runs tests, scans dependencies and commit history, and validates the NuGet archive. The [release workflow](../.github/workflows/release.yml) calls the same workflow and publishes the uploaded package after verifying its checksum.

## Local checks

Install [OSV-Scanner 2.8.0](https://github.com/google/osv-scanner/releases/tag/v2.8.0) and [gitleaks 8.30.1](https://github.com/gitleaks/gitleaks/releases/tag/v8.30.1) and make them available on `PATH`. Activate the tracked hook once per clone with `git config core.hooksPath .githooks`. The hook scans staged changes for secrets and the staged tree for dependency vulnerabilities. OSV-Scanner needs access to the OSV service.

You can run the CI checks locally from the repository root using the SDK in `global.json` and Python 3.

```sh
gitleaks git --log-opts="--all --full-history -m" --redact --no-banner
osv-scanner scan source --recursive .
dotnet restore MetaphonePtBr.slnx --locked-mode -warnaserror
dotnet format MetaphonePtBr.slnx --no-restore --verify-no-changes
dotnet build MetaphonePtBr.slnx --configuration Release --no-restore -warnaserror
dotnet test --solution MetaphonePtBr.slnx --configuration Release --no-build
dotnet test --project tests/MetaphonePtBr.Tests --configuration Release --no-restore -p:MetaphoneTargetFramework=netstandard2.0
eng/pack.sh
```

The pack step compares the public API with the published 4.0.0 baseline and checks both assemblies, XML documentation, package dependencies and README parity. The validated archive is written to `artifacts/package/`. Supply a fresh directory as the first argument when packing another version.

## Mutation testing

Stryker.NET runs against the `net10.0` assembly through Microsoft Testing Platform. It selects the full suite for each mutation and fails the job below a 90% mutation score. CI verifies that the JSON report contains mutations and uploads the reports for review, including on threshold failure. The package is built and validated before mutation testing, and CI uploads it after the gate passes.

```sh
dotnet tool restore
cd src/MetaphonePtBr
dotnet stryker --config-file ../../stryker-config.json --skip-version-check
```

## Set up GitHub and NuGet.org

1. In GitHub, protect `main` with a branch ruleset or branch protection rule. Require a pull request and the `verify` status check from the GitHub Actions CI workflow. After the first pull request run, select the check as it appears in GitHub. Only administrators may create `v*` tags. Block changes and deletion without exceptions.
2. In GitHub **Settings → Environments**, create `nuget`. Allow deployments from tags matching `v*` without a required reviewer. Add the environment secret `NUGET_USER` with the NuGet.org profile name of the authorized NuGet.org user (use the profile name, not the sign-in email).
3. Sign in to that NuGet.org account and open **Trusted Publishing**. Choose the individual or organization that owns `MetaphonePtBr` as the policy owner. For the first release, choose the intended owner and enable new-package publishing. Enable publishing new versions for subsequent releases. Scope the policy to the exact package ID `MetaphonePtBr`.
4. Register the GitHub repository owner as `crisbraatz`, the repository as `metaphone-pt-br`, the workflow file as `release.yml`, and the environment as `nuget`. Check that the policy is active before the first release. If NuGet.org shows a temporary activation window, publish within that window or restart it. [NuGet.org Trusted Publishing](https://learn.microsoft.com/en-us/nuget/nuget-org/trusted-publishing)

## Rehearse and release

1. In a release PR, choose an unused stable version, move the approved Unreleased entries to a dated changelog section and set the package version. Merge after `verify` passes and wait for CI on `main`. Open **Actions → release → Run workflow**, select `main`, and dispatch the run. Verify that the publish job is skipped and download the `nuget-package-<attempt>` artifact from the run summary.
2. When ready to publish, create and push an annotated tag `vX.Y.Z` on the reviewed commit from `main`. Use the exact package version for `X.Y.Z`. The tag run repeats validation and rejects commits outside the history of `main`, malformed tags or version mismatches. The protected tag authorizes publication. After NuGet indexes the version, the workflow creates the GitHub Release. If indexing times out, rerun only the failed announcement job.
3. Verify that NuGet.org lists the expected version after indexing. If validation fails, inspect the workflow output before tagging a corrected package version. For a published regression, unlist the affected version if needed and publish a fixed version under a new tag.
