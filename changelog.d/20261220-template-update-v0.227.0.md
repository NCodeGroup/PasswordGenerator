### Changed

- Updated the project to project-template v0.227.0: `.template/check-default-branch.mjs` checks the default branch's
  newest commit for Stop the Line, which `/run-issues`, `/run-issues-all-in`, `/run-feedback` and `/run-epic` run
  instead of reading its runs by hand; `.template/apply-plan-step.mjs` applies a step of a plan as an executor reads
  it, and `.template/read-skill.mjs` gives a skill split into parts as one text; each update writes
  `.template/template-owned.txt`; `.template/check-markdown.mjs` fails a list item that only links a decision record;
  the state script prints its computed line as `in-pre-release:`, reports `tag: taken` when another plan's merge
  landed the plan's version first, and leaves a reverted version out of `releasing`; `.template/Publish-Release.ps1`
  writes its notes with LF line endings and skips a release a later commit reverted before it was tagged; the
  update's package lookups read `IsPackable` through MSBuild; the baseline gives a default-branch ruleset of the
  owner's the merge queue; the planning and run commands handle a plan whose files all lie in another repository; and
  the plan format and the `/plan-issue`, `/replan-step`, `/review-plan-diff`, `/ship-plan`, `/run-issues`,
  `/run-feedback`, `/run-epic` and `/triage-issues` commands cover more cases.
  ([ADR-0920](docs/decisions/project-template/0920-an-outside-plan-commits-in-its-targets-clone-and-lands-through-a-draft-pull-request.md),
  [ADR-0921](docs/decisions/project-template/0921-the-baseline-gives-a-ruleset-of-the-owners-the-merge-gates-queue-merging-as-that-ruleset-allows.md),
  [ADR-0922](docs/decisions/project-template/0922-plan-fable-sizes-the-work-before-fable-designs-it-and-keeps-a-stopped-runs-design-on-the-issue.md),
  [ADR-0923](docs/decisions/project-template/0923-the-state-script-names-its-computed-pre-release-line-in-pre-release.md),
  [ADR-0924](docs/decisions/project-template/0924-a-dev-containers-base-names-its-own-ubuntu-release-never-the-runners.md))
