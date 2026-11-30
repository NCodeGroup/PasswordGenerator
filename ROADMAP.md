# Roadmap

What NCode.PasswordGenerator intends to do over the next year. Open issues hold the detail and the current state; this
page is the direction. It is reviewed at least once a year and when a release changes it.

[//]: # "Maintainers: replace the prompts with the project's own plans, and review this page at least once a year."

## Scope

NCode.PasswordGenerator covers what [README.md](README.md) describes. A feature outside that starts as an issue, where
the maintainers say whether it fits.

## Next Twelve Months

[//]: # "Maintainers: list what the project plans to do in the next twelve months, one bullet each, linking its epic rather than listing its stories."

- **Releases.** Publish each release through `.github/workflows/publish.yml`, which pushes to nuget.org through trusted
  publishing from the `nuget` environment, which takes release tags only, with signed tags and build provenance.
- **OpenSSF Best Practices.** Keep the answers of [project 17267](https://www.bestpractices.dev/projects/17267) current,
  and add property tests ([#55](https://github.com/NCodeGroup/PasswordGenerator/issues/55)). Silver needs a second
  owner, as [GOVERNANCE.md](GOVERNANCE.md#continuity) says.
- **Supply chain.** Keep external inputs pinned and current
  ([ADR-0008](docs/decisions/project-template/0008-external-inputs-are-pinned-and-kept-current.md)), and raise the
  OpenSSF Scorecard score where the repository controls it
  ([ADR-0020](docs/decisions/project-template/0020-github-projects-are-scored-by-openssf-scorecard.md)).

## Not Planned

[//]: # "Maintainers: list what the project rules out, and why."

- **.NET Framework.** The library is built on span APIs that .NET Framework lacks, as
  [README.md](README.md#installation) says.
