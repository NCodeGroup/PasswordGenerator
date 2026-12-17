### Changed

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
