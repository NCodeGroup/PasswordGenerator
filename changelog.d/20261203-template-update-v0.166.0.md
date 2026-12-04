### Changed

- Updated the project to project-template v0.166.0: `./.template/Publish-Release.ps1 -Notes <version> -OutFile <file>`
  writes a release's notes from `CHANGELOG.md` and the entry files in `changelog.d/`, and tags and publishes nothing,
  as `changelog.d/README.md` now says; and the comments above the step that reads whether the repository is public,
  in `scorecard.yml`, `dependency-review.yml` and `tag-release.yml`, say where a project lists its own copies of
  that step.
  ([ADR-0087](docs/decisions/project-template/0087-notes-come-from-publish-release-and-release-none-folds-every-entry-file.md))
