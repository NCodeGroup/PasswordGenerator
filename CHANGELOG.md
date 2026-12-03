# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog 1.1.0](https://keepachangelog.com/en/1.1.0/), and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Changed

- Package validation compares each package with the published 2.1.1 package.
- `.github/workflows/code-review.yml` drops the comment that recorded ADR-0009's cooldown exception for the NCode Review v1.7.0 pin; the pin stays at v1.7.0. ([#59](https://github.com/NCodeGroup/PasswordGenerator/issues/59), [ADR-0009](docs/decisions/project-template/0009-new-dependency-versions-wait-a-cooldown.md))
- Updated the project to project-template v0.154.1: the repository's `.copier-answers.yml`, `AGENTS.md` Landing section and default-branch workflows are its manifest, from which the template's `tools/Set-RepositoryBaseline.ps1 -Repo NCodeGroup/PasswordGenerator` derives the checks a pull request must pass; CI's Markdown checks leave out Markdown files under a `vendor/` folder; `.github/workflows/raise-baseline.yml` raises the package validation baseline on the default branch as it is once nuget.org lists a release, so a workflow change merged while it waits no longer stops it; and `README.md`'s Project list links `CHANGELOG.md`. ([ADR-0068](docs/decisions/project-template/0068-a-repositorys-answers-are-its-manifest-and-the-baseline-needs-only-its-name.md))
- Updated the project to project-template v0.154.5: template updates keep Copier's clone of the template in a folder of their own, so several updates running at once on one PC no longer fail; `/run-feedback` and `/run-issues` recommend the merge of a pull request whose first review has no finding; and CodeQL's JavaScript analysis counts no script under a folder whose name starts with a dot, as `.github/workflows/codeql.yml` now explains in the template's words.
- Updated the project to project-template v0.156.0: `/run-epic #<number>` takes an epic from open to closed one pass at a time, advancing each story by at most one action and keeping one status comment on the epic up to date; `/run-issues`, `/run-issues-all-in` and `/run-feedback` open their merge recommendation with `Autopilot: ready to merge at <head commit>.`; and `/plan-template-update` judges the open follow-up issues against the update, so a template update's pull request closes each follow-up it completes.
- Updated the project to project-template v0.158.0: Stop the Line in `/run-issues`, `/run-issues-all-in`, `/run-feedback` and `/run-epic` leaves Dependabot's update jobs out of the runs on the default branch's newest commit; `/plan-template-update` takes a project-owned hunk an open follow-up asks for once the reason an earlier update deferred it has passed; `/run-epic <owner/repo>#<number>` runs an epic in another repository across the repositories its stories name, and holds a story until its blocker's release is published, and its container images' digests are in the registry; `tag-release.yml` starts the new `publish-image.yml`, which pushes a release's container images to the GitHub container registry, in a project that builds them, which this one doesn't; and `publish.yml` names the default branch when it refuses a release tag whose commit isn't on it. ([ADR-0069](docs/decisions/project-template/0069-a-dependabot-update-job-doesnt-stop-the-line.md), [ADR-0070](docs/decisions/project-template/0070-a-story-blocked-by-a-release-starts-once-the-release-is-published.md), [ADR-0071](docs/decisions/project-template/0071-a-release-publishes-its-container-image-to-the-github-container-registry.md), [ADR-0072](docs/decisions/project-template/0072-a-story-blocked-by-an-image-release-starts-once-the-registry-lists-its-digest.md))
- Updated the project to project-template v0.162.0: `publish.yml` publishes packages from a release tag whose commit
  the default branch or a protected release line holds, a branch whose rulesets require a pull request and refuse
  force pushes and deletion, as `docs/assurance-case.md` now says; `tag-release.yml` also runs every hour, so a
  release whose push event GitHub dropped is still tagged and published, and a release whose notes pass GitHub's
  125,000 characters attaches them as a file; a release's version carries no prerelease label;
  `code-review-auto-merge.yml` turns on auto-merge for an NCode Review pin bump only where the rules of the branch it
  merges into require a status check; Stop the Line counts a push workflow that never ran on a merge commit within
  two hours as failed; a Claude Code cloud session's clone runs `.githooks/pre-push`; and a dependent issue that
  names a version its blocker releases starts once that release is published.
  ([ADR-0016](docs/decisions/project-template/0016-releases-are-tagged-and-published-when-their-pull-request-merges.md),
  [ADR-0070](docs/decisions/project-template/0070-a-story-blocked-by-a-release-starts-once-the-release-is-published.md),
  [ADR-0074](docs/decisions/project-template/0074-images-publish-from-protected-release-lines-and-only-where-releases-publish-and-their-check-caches-layers.md),
  [ADR-0075](docs/decisions/project-template/0075-a-releases-version-carries-no-prerelease-label.md),
  [ADR-0080](docs/decisions/project-template/0080-a-push-workflow-that-doesnt-run-on-a-merge-commit-stops-the-line.md))
- Updated the project to project-template v0.165.0: each plan writes its changelog entries to a file of its own in
  `changelog.d/`, and the release its pull request makes publishes them as its notes, under the version its `Release:`
  line names or the next free one, so plans that run at the same time don't conflict on the changelog, and
  `./.template/Publish-Release.ps1 -Fold` later writes each published release's entries into this file; the plan state
  names a decision record whose number another record took first; CodeQL skips its jobs in a merge queue, where the push
  run analyzes the same merge commit; `tag-release.yml` fails, naming the exit code, when it can't find the commit to
  tag; `AGENTS.md`'s Landing section says that a push workflow with no run on a merge commit two hours after it landed
  stops the line; and `GOVERNANCE.md` says packages publish from a release tag whose commit the default branch or a
  protected release line holds.
  ([ADR-0074](docs/decisions/project-template/0074-images-publish-from-protected-release-lines-and-only-where-releases-publish-and-their-check-caches-layers.md),
  [ADR-0080](docs/decisions/project-template/0080-a-push-workflow-that-doesnt-run-on-a-merge-commit-stops-the-line.md),
  [ADR-0081](docs/decisions/project-template/0081-changelog-entries-are-a-file-per-plan-and-the-merge-settles-the-version.md),
  [ADR-0084](docs/decisions/project-template/0084-a-merge-queues-codeql-run-analyzes-nothing.md))

## [2.1.1] - 2026-11-30

### Changed

- Package validation compares each package with the published 2.1.0 package.
- The package's readme, which nuget.org shows, opens with the project template's package header: the package name and its CI, target framework and license badges. ([ADR-0061](docs/decisions/project-template/0061-a-librarys-package-readmes-and-project-list-are-template-owned-blocks.md))
- Updated the project to project-template v0.153.0: a dev container in `.devcontainer/` sets up a GitHub Codespace or VS Code with PowerShell 7 and the .NET SDK; CI fails on a broken relative Markdown link and on a gap in the READMEs' template blocks; a dependency review fails a pull request that adds a dependency with a known vulnerability; and packages are published from the `nuget` environment, which takes release tags only, with no approval after the merge.

### Fixed

- `ROADMAP.md` and ADR-1000 link to the Installation section of `README.md`, which states the runtime the package needs.

## [2.1.0] - 2026-11-29

### Added

- The project is [project 17267](https://www.bestpractices.dev/projects/17267) at OpenSSF Best Practices, and `README.md` shows its badge.
- `SECURITY.md`'s Verify a Release section says how to check a release tag's gitsign signature with `gitsign verify-tag`.

### Changed

- Package validation compares each package with the published 2.0.0 package.
- Updated the project to project-template v0.145.0: the contribution policy is `curated`, as `README.md` and `CONTRIBUTING.md` say: issues and discussion are welcome, and code is by invitation while the design settles; the package icon is NCodeGroup's current icon; `README.md` opens with the template's header and shows how to set the rules for one call; CodeQL runs from `.github/workflows/codeql.yml`, on pull requests from forks too; and NCode Review reviews a fork's pull request once it is ready and Dependabot's after each push. ([#57](https://github.com/NCodeGroup/PasswordGenerator/issues/57))

## [2.0.0] - 2026-11-28

### Added

- Public API tracking with `PublicAPI.Shipped.txt` and `PublicAPI.Unshipped.txt`; the public API of v1.0.1 is recorded as shipped and is unchanged.
- Every pack validates the package against the last published version, 1.0.1, so a change that breaks its public API fails the build.
- The package declares itself trim- and Native AOT-compatible (`IsAotCompatible`), so the build reports any change that would break a trimmed or AOT-compiled app. ([#24](https://github.com/NCodeGroup/PasswordGenerator/issues/24))
- `IPasswordGenerator.GeneratePinned` returns a password in a buffer on the pinned object heap, which the garbage collector never copies, and zeroes it when disposed, so an application can clear a password after use; the overloads take the default options, a callback that adjusts them, or options passed in. An `IPasswordGenerator` implemented outside the library throws `NotSupportedException` from them until it overrides them. ([#37](https://github.com/NCodeGroup/PasswordGenerator/issues/37), [ADR-1001](docs/decisions/1001-pinned-password-buffers-are-default-interface-members.md))
- `PasswordGeneratorOptions.ExcludedCharacters` and `SetExcludedCharacters` keep the characters they list out of every character class, so no generated password contains them, and `IsValid` rejects a password that holds one; `PasswordGeneratorOptions.AmbiguousCharacters` is `0O1Il|`, the look-alike characters to pass to it. Generating with a minimum above zero for a class whose characters are all excluded throws `ArgumentException`.
- `PasswordGeneratorOptions.EstimateEntropyBits(int length)` estimates the strength, in bits, of a password of that length generated with the options: the length times the base-2 logarithm of the number of distinct characters in `CharacterSet`, an upper bound, since the minimum counts and the run limit narrow the choices.
- The package's readme, `src/NCode.PasswordGenerator/README.md`, which nuget.org shows: installation, dependency injection and configuration binding, every `Generate` and `GeneratePinned` overload, each option with its default, the exceptions each member throws, and the entropy estimate, with links and badges that work on nuget.org.
- `tests/NCode.PasswordGenerator.Tests/README.md` says what the test project covers, how to run its tests and how to write new ones.

### Changed

- `AssemblyVersion` moves only with the major version: 2.0.0 and every later 2.x release carry `2.0.0.0`, so a minor or patch upgrade is a drop-in replacement; `FileVersion` and `InformationalVersion` keep the exact version. Releases up to 1.0.1 had an `AssemblyVersion` equal to the package version. ([#24](https://github.com/NCodeGroup/PasswordGenerator/issues/24))
- Updated the project to project-template v0.61.2: stricter analyzers and banned APIs, a Definition of Done build script, and CI that runs it.
- Moved the library project to `src/NCode.PasswordGenerator/` and the test project to `tests/NCode.PasswordGenerator.Tests/`, the layout the project template uses; the package and its public API are unchanged.
- Updated the project to project-template v0.114.1: the version of every assembly and package comes from `version.json` through Nerdbank.GitVersioning, so a release's tag must name the version `version.json` holds, and the release workflow fails when it doesn't; NCode Review approves a clean pull request, and pull requests open as drafts; the project gains a code of conduct, governance, roadmap, architecture and assurance case documents.
- Passwords are filled and shuffled with `RandomNumberGenerator.GetItems` and `RandomNumberGenerator.Shuffle`, and `PasswordGeneratorOptions.IsValid` looks up special characters with `SearchValues<char>`; the rules a generated password meets are unchanged. ([#24](https://github.com/NCodeGroup/PasswordGenerator/issues/24))
- **Breaking:** Generating a password with `MinSpecialCharacters` above zero and an empty `SpecialCharacters` throws `ArgumentException` instead of its subclass `ArgumentOutOfRangeException`; code that catches `ArgumentOutOfRangeException` for this case must catch `ArgumentException` instead. ([#24](https://github.com/NCodeGroup/PasswordGenerator/issues/24))
- Packages are published to nuget.org by `.github/workflows/publish.yml` through nuget.org trusted publishing, from the protected `nuget` environment and with no long-lived API key, and each release carries build provenance and an SBOM; `.github/workflows/raise-baseline.yml` raises the package validation baseline after each release. ([#11](https://github.com/NCodeGroup/PasswordGenerator/issues/11), [#32](https://github.com/NCodeGroup/PasswordGenerator/issues/32), [#40](https://github.com/NCodeGroup/PasswordGenerator/issues/40))
- Each release is tagged, published as a GitHub release and pushed to nuget.org as its pull request merges into `main`: `AGENTS.md`'s Landing section sets `release: tag+release`, so `.github/workflows/tag-release.yml` tags the version of the changelog's newest section and starts `.github/workflows/publish.yml`.
- Every C# file starts with the two-line SPDX header, `// Copyright © NCode Group` and `// SPDX-License-Identifier: Apache-2.0`, and the Rider settings generate it. ([#38](https://github.com/NCodeGroup/PasswordGenerator/issues/38))
- The solution is `NCode.PasswordGenerator.slnx`, the build settings the project template already makes are no longer repeated, and no file starts with a UTF-8 byte order mark; the package's contents, Source Link and symbols are unchanged. ([#30](https://github.com/NCodeGroup/PasswordGenerator/issues/30))
- **Breaking:** `AddPasswordGenerator` validates the options when the host starts, and when `IOptions<PasswordGeneratorOptions>` is first read, and throws `OptionsValidationException` naming each problem for options that can't generate a password: every minimum count at zero, `MinLength` below 1, `MinLength` above `MaxLength`, minimum counts that add up to more than `MaxLength`, `MaxAttempts` or `MaxConsecutiveIdenticalCharacters` below 1, or a character class with a minimum above zero and no character left to choose from. Fix the options it names; such a host otherwise failed when it generated a password. ([ADR-1002](docs/decisions/1002-password-generator-options-are-validated-when-the-host-starts.md))
- **Breaking:** `PasswordGeneratorOptions.SetLengthRange` throws `ArgumentOutOfRangeException` for `minLength`, with the message "minLength cannot be greater than maxLength.", when `minLength` is greater than `maxLength`, instead of an `InvalidOperationException` with no message; code that catches `InvalidOperationException` from it must catch `ArgumentOutOfRangeException` instead. ([#46](https://github.com/NCodeGroup/PasswordGenerator/issues/46), [ADR-1003](docs/decisions/1003-options-reject-an-out-of-range-value-with-argument-out-of-range-exception.md))
- The repository's `README.md` is a landing page: CI, NuGet and OpenSSF Scorecard badges, requirements, installation, a quick start, the repository's layout and how to build from source; it links to the package's readme for the full guide.
- **Breaking:** The `PasswordGeneratorOptions.MinLength` and `MaxLength` setters accept any value, so binding a configuration section such as `{ "MinLength": 80, "MaxLength": 100 }` sets both bounds instead of throwing `ArgumentOutOfRangeException` while `MaxLength` still holds its default of 64. Options whose `MinLength` is greater than `MaxLength` fail `AddPasswordGenerator`'s validation with `OptionsValidationException`, and `Generate` and `GeneratePinned` throw `InvalidOperationException` ("MinLength cannot be greater than MaxLength.") for them; code that relied on a setter to reject an inverted range calls `SetLengthRange(min, max)`, which still throws `ArgumentOutOfRangeException`. ([#51](https://github.com/NCodeGroup/PasswordGenerator/issues/51), [ADR-1004](docs/decisions/1004-the-length-bounds-are-checked-as-a-pair-not-by-their-setters.md))

### Removed

- **Breaking:** Support for .NET Standard 2.1. The package targets .NET 10 (`net10.0`) only and is released as 2.0.0; apps on .NET 6–9, Unity, Mono or Xamarin stay on the 1.x packages. The public API is unchanged, so a .NET 10 app upgrades without code changes. ([#24](https://github.com/NCodeGroup/PasswordGenerator/issues/24), [ADR-1000](docs/decisions/1000-the-library-targets-the-newest-dotnet-lts-release.md))
- `.github/workflows/main.yml` and its `build/Test-PackageVersion.ps1` checks: `.github/workflows/ci.yml` builds and tests every change, and the README's badge shows it. ([#32](https://github.com/NCodeGroup/PasswordGenerator/issues/32), [#11](https://github.com/NCodeGroup/PasswordGenerator/issues/11))

### Fixed

- The NuGet package has its description and tags, which were set in a file the build never read. ([#22](https://github.com/NCodeGroup/PasswordGenerator/issues/22))
- The `Span<char>` overloads of `Generate` clear the caller's buffer before they throw `InvalidOperationException` ("Too many attempts."), so the last rejected attempt isn't left in it. ([#36](https://github.com/NCodeGroup/PasswordGenerator/issues/36))
- The documentation of `IPasswordGenerator` says enumerating it yields `MaxEnumerations` passwords, 100 by default, instead of an infinite sequence. ([#29](https://github.com/NCodeGroup/PasswordGenerator/issues/29))
- **Breaking:** The `Generate` overloads that return a `string` throw `InvalidOperationException` ("The requested password length is too small.") when the length drawn from the options is 0 or less, instead of returning an empty string that was never validated (a length of 0) or throwing `ArgumentOutOfRangeException` (a negative length); `GeneratePinned` does the same. Keep `MinLength` at 1 or more, or catch `InvalidOperationException`. ([#28](https://github.com/NCodeGroup/PasswordGenerator/issues/28))
- The default special characters hold `;` once instead of twice, so `;` is no more likely than any other special character; the default set of characters is unchanged.

## [1.0.1] - 2023-07-16

### Changed

- The README's first heading is "Overview" instead of "PasswordGenerator".

## [1.0.0] - 2023-07-16

### Added

- Initial release: `IPasswordGenerator`, its implementation `PasswordGenerator`, `PasswordGeneratorOptions` and the `AddPasswordGenerator` registration, for .NET Standard 2.1.

[Unreleased]: https://github.com/NCodeGroup/PasswordGenerator/compare/v2.1.1...HEAD
[2.1.1]: https://github.com/NCodeGroup/PasswordGenerator/compare/v2.1.0...v2.1.1
[2.1.0]: https://github.com/NCodeGroup/PasswordGenerator/compare/v2.0.0...v2.1.0
[2.0.0]: https://github.com/NCodeGroup/PasswordGenerator/compare/v1.0.1...v2.0.0
[1.0.1]: https://github.com/NCodeGroup/PasswordGenerator/compare/v1.0.0...v1.0.1
[1.0.0]: https://github.com/NCodeGroup/PasswordGenerator/releases/tag/v1.0.0
