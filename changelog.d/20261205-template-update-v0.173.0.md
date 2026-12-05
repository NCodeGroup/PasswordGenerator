### Changed

- Updated the project to project-template v0.173.0: Claude Code keeps no auto memory, and a lesson no change holds
  goes into an issue; `build/Install-Dotnet.ps1`, `build/Test-DotnetSupport.ps1`, `build/Update-Baseline.ps1` and
  `.template/Test-ReproducibleBuild.ps1` need PowerShell 7.6 or later, as `CONTRIBUTING.md`'s prerequisites now
  say; `.template/Test-MergeGate.ps1 -Landing -PullRequest <number>` counts NCode Review's approver as set up when
  its approval of the pull request's head is the evidence it can read; the planning commands stop on a story a
  `/run-epic` run holds; and the workflow commands hand work over as one command or one decision.
  ([ADR-0090](docs/decisions/project-template/0090-claude-codes-auto-memory-is-off-and-a-lesson-no-change-holds-is-an-issue.md),
  [ADR-0091](docs/decisions/project-template/0091-the-landing-check-counts-the-approvers-approval-of-the-head-where-its-secret-cant-be-read.md))
