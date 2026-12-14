# Assurance Case

This page states NCode.PasswordGenerator's security requirements, the threats it considers, and why the design and the
way it is built meet them. [architecture.md](architecture.md) describes the components; [README.md](../README.md) is
the user-facing summary.

## Security Requirements

[//]: # "Maintainers: list what the project is expected to do as R1, R2, ..., and what users must not rely on."

- **R1.** Every random choice, the password's length, each of its characters and their order, comes from
  `System.Security.Cryptography.RandomNumberGenerator`, the platform's cryptographically secure random number
  generator.
- **R2.** A password `Generate` or `GeneratePinned` returns or writes meets the options it was generated with: its
  length is within `MinLength` and `MaxLength`, it holds at least the minimum count of lowercase, uppercase, numeric
  and special characters, no character repeats more than `MaxConsecutiveIdenticalCharacters` times in a row, and it
  contains none of `ExcludedCharacters`.
- **R3.** When the options can't be met, because the length drawn from the options is 0 or less, the buffer's length is
  outside the length range, the minimum counts add up to zero or to more than the length, or no attempt within
  `MaxAttempts` passes `IsValid`, `Generate` and `GeneratePinned` throw `InvalidOperationException` instead of returning
  a weaker password. When no attempt passes, they first clear the buffer, so the last rejected attempt isn't left in it
  ([ADR-0112](decisions/project-template/0112-binary-data-uses-spans-pooled-buffers-and-cleared-secrets.md)).
- **R4.** The library keeps no copy of a password it generates, and logs, stores and sends nothing.

Users must not rely on the library for these:

- **Strength of the options.** The library enforces the options it is given and sets no floor of its own. The defaults
  ask for 16 to 64 characters with at least one of each character class, but options such as `SetLengthRange(4, 4)`
  produce four-character passwords.
- **Clearing memory.** A password returned as a `string` stays in memory until the garbage collector reclaims it. To
  clear a password after use, call `GeneratePinned`, which returns it in a pinned buffer that the garbage collector
  never copies and that is zeroed when disposed
  ([ADR-1001](decisions/1001-pinned-password-buffers-are-default-interface-members.md)), or generate it into a
  `Span<char>` the application owns and clear that. Copies the application makes, such as a `string`, aren't cleared.

## Threat Model

[//]: # "Maintainers: add a table (Threat, In scope, Countered by) and state the trust boundary."

The trust boundary is the calling application's process. The library trusts the application, which supplies the
options and the destination buffer, and the operating system's random number generator behind `RandomNumberGenerator`.
How the application stores, sends or shows a password is outside the boundary.

| Threat | In scope | Countered by |
| --- | --- | --- |
| Passwords are predictable because they come from a seeded or non-cryptographic generator | Yes | R1 |
| The required characters sit at predictable positions, because each class's minimum count is placed first | Yes | R1: `RandomNumberGenerator.Shuffle`, a Fisher–Yates shuffle of the whole password |
| Some characters are likelier than others because a random number is reduced with a modulo | Yes | R1: `RandomNumberGenerator.GetItems` picks each character and `RandomNumberGenerator.GetInt32` the length, each an unbiased value within its range |
| A password weaker than the options ask for is returned | Yes | R2: `PasswordGeneratorOptions.IsValid` checks each password before it is returned |
| Options that can't be met yield a shorter or weaker password instead of an error | Yes | R3 |
| The application chooses weak options | No | The application owns its options; see Strength of the options above |
| A password is read from the process's memory or a crash dump | No | The application owns its process; see Clearing memory above |
| A tampered package or dependency reaches users | Yes | The dependency and release integrity controls under Evidence |

## Secure Design Principles Applied

[//]: # "Maintainers: say how the design applies economy of mechanism, fail-safe defaults, complete mediation, least
privilege and open design."

- **Economy of mechanism.** Six public types, three direct package dependencies and one source of randomness
  ([architecture.md](architecture.md#components)).
- **Fail-safe defaults.** The default options ask for 16 to 64 characters with at least one lowercase, uppercase,
  numeric and special character, and a password that fails its options is never returned (R2, R3).
- **Complete mediation.** Every `Generate` and `GeneratePinned` overload ends in
  `Generate(PasswordGeneratorOptions, Span<char>)`, which checks the length and the minimum counts and validates each
  attempt before it returns. The `string` and `GeneratePinned` overloads first reject a drawn length of 0 or less.
- **Least privilege.** The library opens no file, network connection or configuration source and needs no permission;
  the application passes it the options.
- **Open design.** The strength rests on the random number generator, not on a secret algorithm: the source is public
  under Apache-2.0.

## Common Weaknesses Countered

[//]: # "Maintainers: list the CWE ids the design counters, each with the requirement that counters it."

- **CWE-330** (Use of Insufficiently Random Values) and **CWE-338** (Use of Cryptographically Weak Pseudo-Random Number
  Generator): R1.
- **CWE-521** (Weak Password Requirements): R2, with the defaults under Fail-safe defaults.
- **CWE-636** (Not Failing Securely): R3.

## Evidence

[//]: # "Maintainers: add the tests and the coverage the project keeps."

- **Tests:** `tests/NCode.PasswordGenerator.Tests` (xUnit) checks the options' length rules, character set and
  `IsValid` (`PasswordGeneratorOptionsTests`), that `Generate` and `GeneratePinned` meet the options and throw when
  they can't be met or `MaxAttempts` runs out, that enumerating yields `MaxEnumerations` passwords
  (`PasswordGeneratorTests`), and that a pinned buffer is zeroed when disposed (`PinnedPasswordBufferTests`).
  `dotnet test --collect "XPlat Code Coverage"` measures the statement and branch coverage, and
  `./.template/Test-Coverage.ps1` checks it against 90% of statements and 80% of branches; CI doesn't gate on it.
- **Gate:** `./build/dod.ps1` builds in Release with warnings as errors
  ([ADR-0100](decisions/project-template/0100-warnings-are-errors-in-every-project.md)), runs the analyzers and the
  banned-API list in `build/BannedSymbols.txt`
  ([ADR-0102](decisions/project-template/0102-disallowed-apis-are-banned-at-build-time.md)), and runs the tests; CI runs
  the commands on every pull request.
- **Static analysis:** with `.github/workflows/codeql.yml`, which runs CodeQL on every pull request, a fork's too, or
  else CodeQL's default setup configured and analyzing at least one language, the repository ruleset blocks a pull
  request that adds a CodeQL alert at warning level or above, or a security alert of any severity
  ([ADR-0005](decisions/project-template/0005-the-default-branch-accepts-changes-only-through-pull-requests.md),
  [ADR-0030](decisions/project-template/0030-the-code-scanning-rule-is-added-only-where-codeql-analyzes-a-language.md),
  [ADR-0044](decisions/project-template/0044-a-fork-pull-request-merges-without-a-bypass.md)).
- **Review:** every change reaches the default branch through a pull request with passing CI and every conversation
  resolved, and the ruleset refuses force pushes and deletion
  ([ADR-0005](decisions/project-template/0005-the-default-branch-accepts-changes-only-through-pull-requests.md),
  [ADR-0014](decisions/project-template/0014-every-pull-request-discussion-is-remediated-and-replied-to-before-it-merges.md)).
  NCode Review reviews each pull request and approves a clean one.
- **Dependencies:** pinned, and moved by reviewed updates
  ([ADR-0008](decisions/project-template/0008-external-inputs-are-pinned-and-kept-current.md)) that wait three days for
  a new version ([ADR-0009](decisions/project-template/0009-new-dependency-versions-wait-a-cooldown.md)). Dependabot
  proposes the updates. Central package management keeps one version of each package
  ([ADR-0101](decisions/project-template/0101-central-package-management.md)).
- **Release integrity:** packages are deterministic and source-linked
  ([ADR-0130](decisions/project-template/0130-source-link-and-symbol-packages.md)).
  `.github/workflows/publish.yml` builds them from a tagged commit the default branch or a protected release line
  holds
  ([ADR-0074](decisions/project-template/0074-images-publish-from-protected-release-lines-and-only-where-releases-publish-and-their-check-caches-layers.md)),
  and pushes them through nuget.org trusted publishing with no stored key, from the `nuget` environment, which takes
  release tags only
  ([ADR-0135](decisions/project-template/0135-packages-are-published-from-a-github-release-through-trusted-publishing.md),
  [ADR-0137](decisions/project-template/0137-the-release-workflow-starts-package-publishing.md)), and each release
  carries signed provenance and an SBOM
  ([ADR-0139](decisions/project-template/0139-releases-carry-build-provenance.md),
  [ADR-0151](decisions/project-template/0151-release-follow-ups-are-jobs-publish-calls.md)).
  [SECURITY.md](../SECURITY.md#verify-a-package) says how to verify a package.
- **Response:** [SECURITY.md](../SECURITY.md) defines private reporting, coordinated disclosure and credit.

## Security Reviews

[//]: # "Maintainers: record each security review, newest first: its date, who did it, what it covered (the security
requirements and the trust boundary above) and what it found. The OpenSSF Best Practices gold level asks for one in the
last five years."

None recorded yet.
