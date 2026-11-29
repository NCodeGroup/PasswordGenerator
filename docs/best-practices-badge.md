# OpenSSF Best Practices Badge

NCode.PasswordGenerator is [project 17267](https://www.bestpractices.dev/projects/17267) at
[bestpractices.dev](https://www.bestpractices.dev), where a maintainer answers the criteria; the site is the source of
truth, and this page doesn't copy the answers. It maps the criteria that need a document to the evidence this
repository holds, so answering isn't researching.
[best-practices-criteria.md](best-practices-criteria.md), which the template keeps current, maps every criterion of the
three levels to the answer to expect and its evidence, and holds the prompts that answer them.

## The Badge

[README.md](../README.md) shows it, as `documentation_achievements` asks:

```markdown
[![OpenSSF Best Practices](https://www.bestpractices.dev/projects/17267/badge)](https://www.bestpractices.dev/projects/17267)
```

OpenSSF Scorecard's CII-Best-Practices check scores the badge level: in progress 2, passing 5, silver 7, gold 10
([ADR-0020](decisions/project-template/0020-github-projects-are-scored-by-openssf-scorecard.md)).

## Toward Silver

The silver criteria that need a document point to these:

| Criteria | Where |
| --- | --- |
| `governance`, `roles_responsibilities` | [GOVERNANCE.md](../GOVERNANCE.md) |
| `code_of_conduct` | [CODE_OF_CONDUCT.md](../CODE_OF_CONDUCT.md) |
| `documentation_roadmap` | [ROADMAP.md](../ROADMAP.md) |
| `documentation_architecture` | [architecture.md](architecture.md) |
| `documentation_security`, `assurance_case`, `implement_secure_design` | [assurance-case.md](assurance-case.md) |
| `signed_releases` | [SECURITY.md](../SECURITY.md#verify-a-package) and each GitHub release's `<tag>.intoto.jsonl` |
| `version_tags_signed` | [SECURITY.md](../SECURITY.md#verify-a-release) |
| Vulnerability response and credit | [SECURITY.md](../SECURITY.md) |
| Coding standards and their enforcement | [CONTRIBUTING.md](../CONTRIBUTING.md), `.editorconfig` and the analyzers in `./build/dod.ps1` |
| Test policy (`test_policy_mandated`) | [CONTRIBUTING.md](../CONTRIBUTING.md), which says that a change that adds or changes behavior adds or updates the automated tests that cover it |

## Where It Stands

[//]: # "Maintainers: say which level the site shows and what keeps the next one from being earned, naming the criteria, not a percentage."

The site shows passing. Silver stops at `access_continuity`, a MUST that only a second owner meets. Gold also needs the
criteria under Needs a Person, and `small_tasks`, which stays unmet while the `contributions` answer is `curated`: the
project takes no outside code yet, so it offers no small tasks to new contributors.

## Needs a Person

- `access_continuity` (silver MUST): a second owner of the GitHub organization and the nuget.org packages, as
  [GOVERNANCE.md](../GOVERNANCE.md#continuity) says. Silver can't be claimed until there is one.
- `bus_factor` (silver SHOULD, gold MUST): a bus factor of 2 or more, which the same second owner gives.
- `two_person_review` (gold MUST): a second maintainer.
- `contributors_unassociated` (gold MUST): two significant contributors from different organizations.
- `secure_2FA` (gold SHOULD): the GitHub organization allows only secure two-factor methods, which only an owner can set
  and confirm. NCodeGroup requires two-factor authentication (`require_2FA`, gold MUST), as its settings show.
- `security_review` (gold MUST): a security review in the last five years, recorded in
  [assurance-case.md](assurance-case.md#security-reviews).
- `dco` (silver SHOULD): unmet by choice. The project asks for `Signed-off-by` only once its `contributions` answer is
  `open` ([ADR-0053](decisions/project-template/0053-an-open-repository-asks-outside-contributors-to-sign-off-their-commits.md)).

## Also Supported

OpenSSF Scorecard runs on every push to `main` and once a week (`.github/workflows/scorecard.yml`), and each release
carries provenance attestations and an SBOM (`.github/workflows/release-provenance.yml`, which `publish.yml` calls,
[ADR-0151](decisions/project-template/0151-release-follow-ups-are-jobs-publish-calls.md)).

CI runs `./.template/Test-FileHeaders.ps1`, which fails on a source file without the copyright line and the
`SPDX-License-Identifier` line, so `copyright_per_file` and `license_per_file` (gold MUST) stay met.
