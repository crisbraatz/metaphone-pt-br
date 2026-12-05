# Public project documentation

- Slug: `public-project-documentation`
- Created: 2026-12-04
- Last changed: 2026-12-04

## Solution and flow

1. Developers can discover and install MetaphonePtBr from the repository or the NuGet gallery.
2. Both readmes explain supported inputs and how to use `Metaphone.Encode` and `Metaphone.TryEncode`. Both credit Carlos Jordão's Brazilian Portuguese phonetic work.
3. The repository README links to the contribution guide, code of conduct, security policy, support guide, changelog, and delivery guide. GitHub templates guide issue and pull request authors.

## Acceptance criteria

| Given | When | Then |
|---|---|---|
| A visitor on GitHub | Reading the repository README | They see the logo for their theme, package and CI badges, and examples of both public methods. |
| A developer reading the gallery description | Viewing the package readme | They see a self-contained Markdown document with working examples and absolute resource links. |
| A contributor or user with a concern | Opening the relevant project guide | They can find development instructions, support, or a way to request a private channel. |
| The project at version `4.0.0` | Building the package | The archive contains both target assemblies and the NuGet-specific readme. The changelog documents the release under `4.0.0`. |
