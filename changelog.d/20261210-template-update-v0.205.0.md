### Changed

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
