### Changed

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
