### Changed

- Updated the project to project-template v0.245.0 from v0.238.0. Copilot CLI starts on the model
  `.github/copilot/settings.json` names and adds no co-author trailer
  ([ADR-0948](docs/decisions/project-template/0948-copilot-clis-co-author-trailer-stays-off-too.md)); runs wait on
  pull requests with `.template/watch-pull-requests.mjs`, which spends no model turns; a Claude Code command longer
  than one read is split into parts
  ([ADR-0953](docs/decisions/project-template/0953-a-claude-code-command-longer-than-one-read-is-split-as-a-skill-is.md));
  and a review whose reviewer failed is no review
  ([ADR-0957](docs/decisions/project-template/0957-a-review-whose-reviewer-failed-is-no-review.md)).
