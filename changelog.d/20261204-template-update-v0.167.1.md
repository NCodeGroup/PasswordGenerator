### Changed

- Updated the project to project-template v0.167.1: `/run-epic` asks once whether to run one pass or run on
  autopilot, passes back to back until the epic closes or every story left waits on a person, and `mode:pass` or
  `mode:autopilot` answers up front; and a pull request that a renumber or merge step merged the default branch into
  merges with a merge commit, else a squash, never by rebasing.
  ([ADR-0088](docs/decisions/project-template/0088-the-epic-runner-asks-once-whether-to-run-one-pass-or-run-on-autopilot.md),
  [ADR-0089](docs/decisions/project-template/0089-a-pull-request-holding-a-merge-of-the-default-branch-never-lands-by-rebasing.md))
