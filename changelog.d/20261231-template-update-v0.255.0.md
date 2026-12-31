### Changed

- Updated the project to project-template v0.255.0 from v0.252.0. A commit's first line and a pull request's title
  follow Conventional Commits, which `.githooks/commit-msg` checks
  ([ADR-0978](docs/decisions/project-template/0978-commit-subjects-and-pull-request-titles-follow-conventional-commits.md));
  `.template/check-instructions.mjs` fails when the instruction files fill an agent's context
  ([ADR-0976](docs/decisions/project-template/0976-an-instruction-file-loads-with-the-files-its-rules-govern-within-a-size-limit.md));
  the plan format opens with a checklist and numbers its long bullets
  ([ADR-0971](docs/decisions/project-template/0971-the-plan-formats-long-bullets-are-numbered-items-under-a-checklist.md));
  and every `*.lock.json` file is a protected path
  ([ADR-0974](docs/decisions/project-template/0974-a-lock-file-that-pins-vendored-files-by-hash-is-a-protected-path.md)).
