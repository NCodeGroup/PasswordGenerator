### Changed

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
