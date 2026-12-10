### Changed

- Updated the project to project-template v0.203.0: every public repository merges through a merge queue once
  each required check runs on `merge_group`, and `.template/Test-MergeGate.ps1` counts a queue that merges one pull
  request at a time in place of the up-to-date requirement; `.template/find-merge-hotspots.mjs` lists the files the
  merges change and conflict in most; a plan lists work only a CI run can do under `## After the first CI run`, and
  the runs re-run each failed check once before judging it; a `protected:yes` word authorizes protected paths from
  the start; the `required_checks` and `mutable_releases` answers record the checks the merge gate requires and
  mutable releases; and `.github/workflows/code-review.yml` runs NCode Review v1.8.0.
  ([ADR-0900](docs/decisions/project-template/0900-the-templates-every-project-records-continue-from-0900.md),
  [ADR-0901](docs/decisions/project-template/0901-a-protected-yes-word-in-the-request-authorizes-protected-paths-from-the-start.md),
  [ADR-0902](docs/decisions/project-template/0902-the-shipped-commands-improve-through-measured-changes-to-their-text.md),
  [ADR-0903](docs/decisions/project-template/0903-a-repositorys-answers-record-every-setting-the-baseline-takes-for-it.md),
  [ADR-0904](docs/decisions/project-template/0904-a-public-repository-merges-through-a-merge-queue-and-a-high-churn-file-takes-the-paved-path.md))
