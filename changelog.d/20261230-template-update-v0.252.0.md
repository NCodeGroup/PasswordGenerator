### Changed

- Updated the project to project-template v0.252.0 from v0.245.0. Copilot CLI starts with the long context tier
  `.github/copilot/settings.json` names
  ([ADR-0972](docs/decisions/project-template/0972-a-repository-that-names-copilot-clis-model-names-its-context-tier-too.md));
  a planning command stops when an open pull request already makes a step's change; `.template/Test-NestedCalls.ps1`
  names an anonymous object passed inside another call's arguments; and the landing check refuses a release another
  landing pull request names
  ([ADR-0969](docs/decisions/project-template/0969-the-landing-check-refuses-a-release-another-landing-pull-request-names.md)).

### Fixed

- Each agent tool loads each instruction file once: `AGENTS.md` and `CLAUDE.md` import no file, and Claude Code reads
  the shared instructions through `.claude/rules/agents.md`
  ([ADR-0970](docs/decisions/project-template/0970-each-agent-tool-loads-each-instruction-file-once.md)).
- The tag workflow queues every waiting run, so a merge that lands while another releases keeps its run
  ([ADR-0962](docs/decisions/project-template/0962-the-tag-workflow-queues-every-push-run.md)).
