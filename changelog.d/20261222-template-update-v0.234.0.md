### Changed

- Updated the project to project-template v0.234.0: pull request descriptions name the issues a plan leaves open,
  and a plan's `Issue:` line names only the issues its steps complete; an outside plan's target is the repository
  that holds the story's files; `/run-issues`, `/address-feedback` and `/continue-plan` read every page of a pull
  request's threads and comments; `/replan-step` renumbers and reverts a step a new step runs before; `/ship-plan`
  rewrites a stale `Protected paths changed:` list; the `/plan-issue` and `/plan-bugfix` Copilot skills read from
  more parts; `.template/Update-Project.ps1` reads a relative `-TemplateClone`, `.template/apply-plan-step.mjs`
  fails on a malformed edit and `.template/Publish-Release.ps1` retries a failed repository read; the baseline turns
  off approval settings that block every merge in a ruleset of the owner's; and `docs/api-compatibility.md` says how
  a local pack proves the baseline and how a restore recovers from NU1102.
  ([ADR-0925](docs/decisions/project-template/0925-an-outside-plans-target-is-the-repository-that-holds-the-storys-files.md),
  [ADR-0926](docs/decisions/project-template/0926-the-baseline-turns-off-approval-settings-that-block-every-merge-in-a-ruleset-of-the-owners.md))
