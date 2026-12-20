# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog 1.1.0](https://keepachangelog.com/en/1.1.0/), and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [2.2.1] - 2026-12-18

### Changed

- Package validation compares each package with the published 2.2.0 package.
- Updated the project to project-template v0.212.0: `.template/Test-NestedCalls.ps1` names each call or `new`
  expression nested in another call's arguments in C# files, and `/review-plan-diff` runs it on a change's C# files;
  `build/dod.ps1` checks a library's README layout and takes `-SkipCoverage`; `build/Update-Baseline.ps1` replaces
  an earlier baseline entry file that no release published; `.github/workflows/raise-baseline.yml` keeps the whole
  history; `/ship-plan` files a plan's follow-ups only once the plan has landed; `/run-issues` recommends a pull
  request whose plan names in its Goal each failed run it fixes; `/run-issues` and `/address-feedback` check a
  review finding's claim about a command only with a command the repository itself defines or carries; the
  template's `.mjs` scripts carry its copyright and license lines; `/best-practices` suggests `FsCheck.Xunit.v3` for
  property tests in an xUnit v3 project; the plan format, `/plan-issue`, `/replan-step`, `/review-plan-diff` and
  `/triage-issues` cover more cases; and `/plan-fable` and `/replan-fable` work from a session on any model.
  ([ADR-0909](docs/decisions/project-template/0909-a-session-on-any-model-starts-plan-fable-which-hands-the-planning-to-a-subagent-on-fable.md),
  [ADR-0910](docs/decisions/project-template/0910-the-templates-javascript-modules-carry-the-templates-copyright-and-license.md),
  [ADR-0911](docs/decisions/project-template/0911-property-tests-use-the-fscheck-package-for-the-projects-xunit-version.md),
  [ADR-0912](docs/decisions/project-template/0912-a-pull-request-whose-plan-fixes-the-failed-runs-lands-while-the-line-is-stopped.md))
- Updated the project to project-template v0.213.1: the package's release notes link `CHANGELOG.md` and the
  `changelog.d` entries no release section holds yet, each only where it exists; `build/Update-Baseline.ps1` and
  `.template/Test-Readme.ps1` read a project's `IsPackable` through MSBuild; `build/Update-PublicApi.ps1` exits 0
  when every project builds, 2 when lines need a hand edit and 1 when a build fails, and adds the `*REMOVED*` line
  of each shipped entry an experimental ID replaces; `.template/Publish-Release.ps1` starts the publishing workflow
  again after a failed dispatch; the CI runs no second README layout check, since `build/dod.ps1` runs it; the code
  review checks out the default branch with its tags; an issue that waits on an event no issue tracks opens with a
  `Waits on` callout; and the plan format and the `/plan-issue`, `/replan-step`, `/review-plan-diff`, `/ship-plan`,
  `/run-issues` and `/run-feedback` commands cover more cases.
  ([ADR-0913](docs/decisions/project-template/0913-a-new-projects-landing-section-starts-with-merge-auto.md),
  [ADR-0914](docs/decisions/project-template/0914-an-issue-that-waits-on-an-event-no-issue-tracks-opens-with-a-waits-on-callout.md),
  [ADR-0917](docs/decisions/project-template/0917-the-default-branch-check-reads-workflow-triggers-without-a-package.md),
  [ADR-0918](docs/decisions/project-template/0918-the-default-branch-check-prints-its-state-and-one-line-per-finding.md),
  [ADR-0919](docs/decisions/project-template/0919-a-default-branch-check-that-cant-run-stops-the-line.md))

## [2.2.0] - 2026-12-15

### Added

- Password profiles, named sets of rules. `PasswordProfiles` creates the options of the built-in profiles `Default`, `Owasp`, `Nist` and `PciDss`, which follow OWASP ASVS 5.0, NIST SP 800-63B-4 and PCI DSS 4.0. `AddPasswordProfiles` adds the profiles that a configuration section defines, each starting from a `Base` profile, and `AddPasswordGenerator(profile)` makes a profile the options of the generator. `IPasswordProfileProvider` creates the options of a profile by name. A misspelled key, a missing base or rules that can't generate a password fail when the host starts. A guide and a reference page on the documentation site describe them. ([ADR-1008](docs/decisions/1008-password-profiles-are-named-option-sets-and-configuration-defines-them-without-reflection.md))

### Changed

- The package depends on `Microsoft.Extensions.Configuration.Abstractions`, which uses no reflection, to read profiles from configuration. ([ADR-1008](docs/decisions/1008-password-profiles-are-named-option-sets-and-configuration-defines-them-without-reflection.md))

## [2.1.5] - 2026-12-14

### Added

- A documentation page, [How it relates to OWASP guidance](https://passwordgenerator.ncode.io/security/owasp-guidance/), that sets each OWASP ASVS 5.0 and Authentication Cheat Sheet requirement for generated and user-set passwords against what the library does and what stays with the application, and a callout to it on the home page. The sample that draws from OWASP's 33 special characters is a region of a test that runs with the suite.

### Changed

- Package validation compares each package with the published 2.1.4 package.
- The package description, which nuget.org shows, says what the library does: it generates cryptographically random passwords that meet rules you set. It no longer says that the passwords meet the OWASP requirements, which ask for no composition rules on the passwords people choose; [How it relates to OWASP guidance](https://passwordgenerator.ncode.io/security/owasp-guidance/) sets each requirement against what the library does. ([#101](https://github.com/NCodeGroup/PasswordGenerator/issues/101))

## [2.1.4] - 2026-12-14

### Added

- A documentation site at <https://passwordgenerator.ncode.io/>: a quick start, concepts, a guide for each task, the security guarantees, and a reference for the options, errors, API and decision records. Every C# sample on it is a region of a test that runs with the suite. ([ADR-1007](docs/decisions/1007-the-documentation-site-is-served-at-passwordgenerator-ncode-io.md))

### Changed

- Package validation compares each package with the published 2.1.3 package.
- `AGENTS.md` records that a script under `build/` has no offline test: the CI job that runs it, such as `native-aot` for `build/Test-Aot.ps1`, is its coverage, so a review finding that asks for an offline test of such a script is declined. ([#89](https://github.com/NCodeGroup/PasswordGenerator/issues/89))
- `AGENTS.md` says that a plan that changes only CI, decision records, tests or repository docs has no `Release:` line and publishes nothing, yet still writes its changelog entries in a file of its own in `changelog.d/`, which the next release takes into its notes. ([#94](https://github.com/NCodeGroup/PasswordGenerator/issues/94))
- The package's project website on nuget.org is the documentation site, and the repository's readme and the package readme link it. ([ADR-1007](docs/decisions/1007-the-documentation-site-is-served-at-passwordgenerator-ncode-io.md))

## [2.1.3] - 2026-12-14

### Added

- A Native AOT smoke application, `tests/NCode.PasswordGenerator.AotSmoke`, that CI publishes with `PublishAot` and runs: it generates passwords, resolves the generator from dependency injection, binds the options from configuration and checks that invalid options are refused, so a change that breaks trimming or Native AOT fails the build. ([ADR-1006](docs/decisions/1006-the-library-is-native-aot-compatible-and-ci-publishes-a-smoke-application.md))

### Changed

- The package README has a "Trimming and Native AOT" section: what is compatible, and how to bind the options from configuration in a trimmed or Native AOT app with the configuration binding source generator. ([ADR-1006](docs/decisions/1006-the-library-is-native-aot-compatible-and-ci-publishes-a-smoke-application.md))

## [2.1.2] - 2026-12-14

### Added

- FsCheck property tests check that every password `PasswordGenerator` returns for generated option sets meets the length range, the excluded characters, the limit on consecutive identical characters and the minimum count of each character class. ([#55](https://github.com/NCodeGroup/PasswordGenerator/issues/55))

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
- Updated the project to project-template v0.166.0: `./.template/Publish-Release.ps1 -Notes <version> -OutFile <file>`
  writes a release's notes from `CHANGELOG.md` and the entry files in `changelog.d/`, and tags and publishes nothing,
  as `changelog.d/README.md` now says; and the comments above the step that reads whether the repository is public,
  in `scorecard.yml`, `dependency-review.yml` and `tag-release.yml`, say where a project lists its own copies of
  that step.
  ([ADR-0087](docs/decisions/project-template/0087-notes-come-from-publish-release-and-release-none-folds-every-entry-file.md))
- Updated the project to project-template v0.167.1: `/run-epic` asks once whether to run one pass or run on
  autopilot, passes back to back until the epic closes or every story left waits on a person, and `mode:pass` or
  `mode:autopilot` answers up front; and a pull request that a renumber or merge step merged the default branch into
  merges with a merge commit, else a squash, never by rebasing.
  ([ADR-0088](docs/decisions/project-template/0088-the-epic-runner-asks-once-whether-to-run-one-pass-or-run-on-autopilot.md),
  [ADR-0089](docs/decisions/project-template/0089-a-pull-request-holding-a-merge-of-the-default-branch-never-lands-by-rebasing.md))
- Updated the project to project-template v0.173.0: Claude Code keeps no auto memory, and a lesson no change holds
  goes into an issue; `build/Install-Dotnet.ps1`, `build/Test-DotnetSupport.ps1`, `build/Update-Baseline.ps1` and
  `.template/Test-ReproducibleBuild.ps1` need PowerShell 7.6 or later, as `CONTRIBUTING.md`'s prerequisites now
  say; `.template/Test-MergeGate.ps1 -Landing -PullRequest <number>` counts NCode Review's approver as set up when
  its approval of the pull request's head is the evidence it can read; the planning commands stop on a story a
  `/run-epic` run holds; and the workflow commands hand work over as one command or one decision.
  ([ADR-0090](docs/decisions/project-template/0090-claude-codes-auto-memory-is-off-and-a-lesson-no-change-holds-is-an-issue.md),
  [ADR-0091](docs/decisions/project-template/0091-the-landing-check-counts-the-approvers-approval-of-the-head-where-its-secret-cant-be-read.md))
- Updated the project to project-template v0.175.0: every workflow command and prompt, except `execute-step`, and
  the planner, reviewer and orchestrator agents end by filing what their run taught as issues, the template's
  problems in the repository `AGENTS.md`'s new `template-feedback` line names and the project's lessons as
  follow-ups; a plan's follow-up whose files are in another repository is filed there; a template update records
  each template version it takes as a decision its pull request lists; `/run-epic` doesn't start a story another
  session planned between two passes; the update names a package's `Description` or `PackageTags` only when the
  build has lost it; and `AGENTS.md` and `README.md` name PowerShell 7.6 or later.
  ([ADR-0092](docs/decisions/project-template/0092-every-command-files-the-problems-and-lessons-of-its-run-as-issues.md),
  [ADR-0093](docs/decisions/project-template/0093-a-follow-up-is-filed-in-the-repository-whose-files-it-changes.md),
  [ADR-0158](docs/decisions/project-template/0158-package-metadata-drift-names-only-lost-metadata.md))
- Updated the project to project-template v0.181.0: a template update's plan writes its changelog entries right
  before its gate, and a plan step that changes no file says `- Files: none` and gets no commit; the workflow
  commands quote every `gh api` path that holds `{owner}` and `{repo}`; `/run-issues`, `/run-issues-all-in` and
  `/run-feedback` recommend no merge until every check run on the pull request's head has passed;
  `/run-issues-all-in` takes the maintainer's word in the session as authorizing protected paths;
  `./build/dod.ps1` checks the Markdown links in a `Markdown` stage, in `-Fast` too, when Node.js is on `PATH`,
  and `CONTRIBUTING.md` says so and names PowerShell 7.6 or later throughout; `build/Update-PublicApi.ps1` lists
  each RS0017 symbol only under the project whose build reported it, and `docs/api-compatibility.md` says an
  extension-block member takes both its member line and its static form; and a decision record sets the stack of
  a web frontend.
  ([ADR-0094](docs/decisions/project-template/0094-a-maintainers-word-in-the-session-authorizes-protected-paths-in-a-filter-run.md),
  [ADR-0095](docs/decisions/project-template/0095-a-web-frontend-uses-typescript-react-and-mui-and-a-documentation-site-uses-starlight.md))
- Updated the project to project-template v0.191.0: planning and re-planning run on Opus and every other workflow
  stage on Sonnet, as `AGENTS.md` now says; the runs that open or wait on a pull request watch it until it merges and
  fix what holds it back, and `/run-issues` takes a `parallel:<n>` word; a release from 1.0.0 on runs
  `./build/Update-PublicApi.ps1 -Release`, as `docs/api-compatibility.md` now says; `dotnet pack` fails with
  `PT0205` on a packable project without a description of its own; `.github/workflows/raise-baseline.yml` raises
  the baseline again on the default branch as it is, writes a new major version's suppressions again and retires
  earlier raises, for which `publish.yml` grants it `pull-requests: read`; and a follow-up only a person can do gets
  the `needs-person` label.
  ([ADR-0097](docs/decisions/project-template/0097-planning-runs-on-opus-and-every-other-stage-on-sonnet.md),
  [ADR-0098](docs/decisions/project-template/0098-runs-watch-their-pull-requests-fix-what-blocks-them-and-run-independent-work-side-by-side.md),
  [ADR-0099](docs/decisions/project-template/0099-epic-workers-reach-their-storys-repositories-and-person-only-work-stays-off-the-epic.md),
  [ADR-0205](docs/decisions/project-template/0205-a-package-without-a-description-of-its-own-fails-its-pack.md))
- Updated the project to project-template v0.203.0: every public repository merges through a merge queue once
  each required check runs on `merge_group`, and `.template/Test-MergeGate.ps1` counts a queue that merges one pull
  request at a time in place of the up-to-date requirement; `.template/find-merge-hotspots.mjs` lists the files the
  merges change and conflict in most; a plan lists work only a CI run can do under `## After the first CI run`, and
  the runs re-run each failed check once before judging it; a `protected:yes` word authorizes protected paths from
  the start; the `required_checks` and `mutable_releases` answers record the checks the merge gate requires and
  mutable releases; and `.github/workflows/code-review.yml` runs NCode Review v1.8.0.
  ([ADR-0900](docs/decisions/project-template/0900-the-templates-every-project-records-continue-from-0900.md),
  [ADR-0901](docs/decisions/project-template/0901-a-protected-yes-word-in-the-request-authorizes-protected-paths-from-the-start.md),
  [ADR-0902](docs/decisions/project-template/0902-the-shipped-commands-improve-through-measured-changes-to-their-text.md),
  [ADR-0903](docs/decisions/project-template/0903-a-repositorys-answers-record-every-setting-the-baseline-takes-for-it.md),
  [ADR-0904](docs/decisions/project-template/0904-a-public-repository-merges-through-a-merge-queue-and-a-high-churn-file-takes-the-paved-path.md))
- Updated the project to project-template v0.205.0: a Copilot session whose subagent tool can't start the
  repository's custom agents runs each stage of the coordinating commands on a general-purpose subagent on the
  model the stage's agent file names; `/ship-plan` waits for a release workflow run still going on the merge
  commit before it tags or publishes; the planning commands bring a plan branch up to the default branch before
  they read code and before they write `PLAN.md`; `/plan-issue` checks whether an issue's work has already
  landed; `/address-feedback` answers a review bot's question with `Autopilot: not changed`; `/run-issues` waits
  for NCode Review's review of the head before it appends a step, and `/run-issues` and `/ship-plan` merge in a
  head someone else pushed that adds nothing their branch lacks; `.template/check-markdown.mjs` skips a fenced
  block indented under a list item; and `.template/Test-MergeGate.ps1` reads a `required_checks` answer that
  names a check with its comma written twice.
  ([ADR-0905](docs/decisions/project-template/0905-the-evals-sign-in-to-claude-through-workload-identity-federation.md))
- Updated the project to project-template v0.208.0: the Copilot skills read their steps from parts in their own
  `references/` folders, each file within a read limit; `/ship-plan` takes the extra instruction `answered`, which
  `/run-issues`, `/run-feedback` and `/run-epic` give it; `.template/Get-PlanState.ps1` prints `protected-paths`, the
  protected paths a branch changes, which `/ship-plan` lists in the pull request; `/replan-step` reads `PLAN.md`
  itself and `/review-plan-diff` runs every command a plan's Review checklist names; `/plan-issue` acts only on the
  comments of the run's own login or of an owner, member or collaborator; `/run-issues` and `/address-feedback`
  judge a finding about a command's behavior by running the command on a fixture; the Best Practices map answers
  `dynamic_analysis_unsafe` by checking for `unsafe` code; and the Claude Code commands `/plan-fable` and
  `/replan-fable` plan and re-plan on the Fable model when a person starts them.
  ([ADR-0906](docs/decisions/project-template/0906-a-shipped-skill-longer-than-one-read-is-split-into-parts-in-its-own-folder.md),
  [ADR-0907](docs/decisions/project-template/0907-a-split-skills-files-keep-within-a-read-limit-and-a-split-proves-its-text-unchanged.md),
  [ADR-0908](docs/decisions/project-template/0908-a-person-starts-plan-fable-and-replan-fable-to-plan-on-fable.md))

### Fixed

- Options whose minimum character counts add up to more than `MinLength`, and at most `MaxLength`, generate a password every time: `Generate` draws the length from the larger of `MinLength` and that sum, where a shorter draw threw "The provided destination buffer is too small to hold the minimum amount of required characters." ([#55](https://github.com/NCodeGroup/PasswordGenerator/issues/55))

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

[Unreleased]: https://github.com/NCodeGroup/PasswordGenerator/compare/v2.2.1...HEAD
[2.2.1]: https://github.com/NCodeGroup/PasswordGenerator/compare/v2.2.0...v2.2.1
[2.2.0]: https://github.com/NCodeGroup/PasswordGenerator/compare/v2.1.5...v2.2.0
[2.1.5]: https://github.com/NCodeGroup/PasswordGenerator/compare/v2.1.4...v2.1.5
[2.1.4]: https://github.com/NCodeGroup/PasswordGenerator/compare/v2.1.3...v2.1.4
[2.1.3]: https://github.com/NCodeGroup/PasswordGenerator/compare/v2.1.2...v2.1.3
[2.1.2]: https://github.com/NCodeGroup/PasswordGenerator/compare/v2.1.1...v2.1.2
[2.1.1]: https://github.com/NCodeGroup/PasswordGenerator/compare/v2.1.0...v2.1.1
[2.1.0]: https://github.com/NCodeGroup/PasswordGenerator/compare/v2.0.0...v2.1.0
[2.0.0]: https://github.com/NCodeGroup/PasswordGenerator/compare/v1.0.1...v2.0.0
[1.0.1]: https://github.com/NCodeGroup/PasswordGenerator/compare/v1.0.0...v1.0.1
[1.0.0]: https://github.com/NCodeGroup/PasswordGenerator/releases/tag/v1.0.0
