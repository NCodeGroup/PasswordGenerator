### Changed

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
