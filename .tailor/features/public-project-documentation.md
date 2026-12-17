# Public project documentation

- Slug: `public-project-documentation`
- Created: 2026-12-04
- Last changed: 2026-12-17

## Problem

Developers need to predict matching behavior and install the package from either GitHub or NuGet without conflicting instructions.

## Solution and flow

1. Developers can discover and install MetaphonePtBr from the repository or the NuGet gallery.
2. Both readmes explain supported inputs and how to use `Metaphone.Encode` and `Metaphone.TryEncode`. Both provide an unversioned installation command and credit Carlos Jordão's Brazilian Portuguese phonetic work. Both introduce practical uses for phonetic lookup keys and document the same positional conversion rules. The NuGet gallery readme uses Markdown and absolute resource links.
3. The repository README links to the contribution guide, code of conduct, security policy, support guide, changelog, and delivery guide. GitHub templates guide issue and pull request authors.

## Acceptance criteria

| ID | Given | When | Then |
|---|---|---|---|
| AC-1 | A visitor on GitHub | Reading the repository README | They see the logo for their theme, package and CI badges, and examples of both public methods. |
| AC-2 | A developer reading the gallery description | Viewing the package readme | They see the same use cases, examples, and rules as on GitHub, with absolute resource links. |
| AC-3 | A developer investigating a token | Reading the phonetic conversion rules | They can see how each letter or cluster contributes, including the precedence for `X`, and check the rules against examples of complete tokens. |
| AC-4 | A contributor or user with a concern | Opening the relevant project guide | They can find development instructions, support, or a way to request a private channel. |
| AC-5 | A local build of the next package | Building the package | The archive contains both target assemblies and the NuGet-specific readme. The archive includes XML documentation for both targets, and the changelog identifies the candidate version. |

## Implementation

The GitHub and NuGet documents share the same usage and reference content. Package validation checks that the gallery content matches the repository and uses absolute links. No stored data or token format changes.

## Verification

Verified locally on 2026-12-17.

| Criterion | Method | Evidence | Verdict |
|---|---|---|---|
| AC-1 | automated | Checked the two logo paths and four badges. The consumer compiled and ran both methods with the published and candidate packages. | passed |
| AC-2 | automated | `eng/validate-package.py` checks README parity, absolute links and the exact bytes in the archive. | passed |
| AC-3 | automated | The consumer checked 54 documented conversions through both methods. The xUnit suite includes overlapping X cases. | passed |
| AC-4 | automated | Checked links from both readmes to the contribution, support and private reporting guides. | passed |
| AC-5 | automated | `eng/pack.sh` validated the 4.0.1 archive, both target assemblies, XML documentation, MIT license, icon and gallery README. The changelog records the changes since 4.0.0. | passed |

## History

- 2026-12-04 · Add community files and package documentation.
- 2026-12-05 · Document phonetic rules and matching use cases.
- 2026-12-17 · Verify the consumer example and rule tables, document empty keys and add package compatibility checks.
