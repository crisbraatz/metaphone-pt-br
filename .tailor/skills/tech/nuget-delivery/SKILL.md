---
name: nuget-delivery
description: Author and review GitHub Actions validation and NuGet.org Trusted Publishing workflows for the library package.
license: MIT
---

# NuGet delivery

Keep pull request validation and release publishing in separate GitHub Actions workflows. Apply least privilege and pin external actions to full commit SHAs.

- Validate locked restore, format, analyzers, tests, security scans, and package contents before the publish job can start. Confirm the package carries both target assemblies and its intended license, readme, and icon.
- Provide a manual dry run that produces the validated package. Restrict publishing to version tags and verify the tag matches the package version.
- Give only the tag-triggered publish job `id-token: write`. Use NuGet Trusted Publishing for that job, configured for the exact repository and workflow filename.
- Document the operator setup and the checks that precede the first release. Repository work ends with the workflow and guide.

- Match the environment name in the publishing policy to the GitHub Actions job. Verify the artifact digest before signing in, then request the short-lived credential immediately before pushing the package.

## References

- [NuGet.org Trusted Publishing](https://learn.microsoft.com/en-us/nuget/nuget-org/trusted-publishing)
- [GitHub Actions workflow syntax](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax)
- [GitHub Actions secure use reference](https://docs.github.com/en/actions/reference/security/secure-use)

NuGet guidance dated 2026-12-09 and GitHub Actions reference as of 2026-12-17. Documentation accessed on 2026-12-17.
