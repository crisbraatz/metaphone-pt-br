# Public project documentation

- Slug: `public-project-documentation`
- Created: 2026-12-04
- Last changed: 2026-12-05

## Solution and flow

1. Developers can discover and install MetaphonePtBr from the repository or the NuGet gallery.
2. Both readmes explain supported inputs and how to use `Metaphone.Encode` and `Metaphone.TryEncode`. Both provide an unversioned installation command and credit Carlos Jordão's Brazilian Portuguese phonetic work. Both introduce practical uses for phonetic lookup keys and document the same positional conversion rules. The NuGet gallery readme uses Markdown and absolute resource links.
3. The repository README links to the contribution guide, code of conduct, security policy, support guide, changelog, and delivery guide. GitHub templates guide issue and pull request authors.

## Acceptance criteria

| Given | When | Then |
|---|---|---|
| A visitor on GitHub | Reading the repository README | They see the logo for their theme, package and CI badges, and examples of both public methods. |
| A developer reading the gallery description | Viewing the package readme | They see the same use cases, examples, and rules as on GitHub, with absolute resource links. |
| A developer investigating a token | Reading the phonetic conversion rules | They can see how each letter or cluster contributes, including the precedence for `X`, and check the rules against examples of complete tokens. |
| A contributor or user with a concern | Opening the relevant project guide | They can find development instructions, support, or a way to request a private channel. |
| The project at version `4.0.0` | Building the package | The archive contains both target assemblies and the NuGet-specific readme. The changelog documents the release under `4.0.0`. |
