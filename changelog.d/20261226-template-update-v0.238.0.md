### Added

- A `Code review pin` job in `.github/workflows/code-review-pin.yml` loads the NCode Review release a pull request
  pins, so a release whose action file doesn't load can't merge itself; the merge gate requires the job once the
  repository's baseline has run ([ADR-0944](docs/decisions/project-template/0944-a-pin-update-of-ncode-review-loads-the-release-before-it-merges.md)).
- A plan can hold its pull request for a person's check with a `Hold:` line, which no run lands
  ([ADR-0943](docs/decisions/project-template/0943-a-plan-can-hold-its-pull-request-for-a-persons-check.md)).

### Changed

- Updated the project to project-template v0.238.0 from v0.234.0: the baseline sets more of the repository's settings
  than it only named, such as who may create issues and pull requests, advanced CodeQL setup under an owner's switch
  and CodeQL's languages ([ADR-0928](docs/decisions/project-template/0928-the-baseline-sets-codeqls-languages-where-its-default-setup-analyzes-none.md),
  [ADR-0929](docs/decisions/project-template/0929-the-baseline-sets-who-may-create-issues-and-pull-requests.md),
  [ADR-0931](docs/decisions/project-template/0931-an-owner-has-the-baseline-allow-advanced-setup-with-a-switch.md));
  a labelled tag such as `v1.0.0-rc.1` is a prerelease a person publishes by hand
  ([ADR-0934](docs/decisions/project-template/0934-a-release-candidate-is-a-prerelease-a-person-makes-by-hand.md));
  and the landing check compares a pull request's `Release:` line with its `version.json`
  ([ADR-0945](docs/decisions/project-template/0945-the-landing-check-compares-a-pull-requests-release-line-with-its-heads-version.md)).
