### Changed

- Updated the project to project-template v0.191.0: planning and re-planning run on Opus and every other workflow
  stage on Sonnet, as `AGENTS.md` now says; the runs that open or wait on a pull request watch it until it merges and
  fix what holds it back, and `/run-issues` takes a `parallel:<n>` word; a release from 1.0.0 on runs
  `./build/Update-PublicApi.ps1 -Release`, as `docs/api-compatibility.md` now says; `dotnet pack` fails with
  `PT0205` on a packable project without a description of its own; `.github/workflows/raise-baseline.yml` raises
  the baseline again on the default branch as it is, writes a new major version's suppressions again and retires
  earlier raises, for which `publish.yml` grants it `pull-requests: read`; and a follow-up only a person can do gets
  the `needs-person` label.
  ([ADR-0097](docs/decisions/project-template/0097-planning-runs-on-opus-and-every-other-stage-on-sonnet.md),
  [ADR-0098](docs/decisions/project-template/0098-runs-watch-their-pull-requests-fix-what-blocks-them-and-run-independent-work-side-by-side.md),
  [ADR-0099](docs/decisions/project-template/0099-epic-workers-reach-their-storys-repositories-and-person-only-work-stays-off-the-epic.md),
  [ADR-0205](docs/decisions/project-template/0205-a-package-without-a-description-of-its-own-fails-its-pack.md))
