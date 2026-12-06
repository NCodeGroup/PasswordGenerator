### Changed

- Updated the project to project-template v0.181.0: a template update's plan writes its changelog entries right
  before its gate, and a plan step that changes no file says `- Files: none` and gets no commit; the workflow
  commands quote every `gh api` path that holds `{owner}` and `{repo}`; `/run-issues`, `/run-issues-all-in` and
  `/run-feedback` recommend no merge until every check run on the pull request's head has passed;
  `/run-issues-all-in` takes the maintainer's word in the session as authorizing protected paths;
  `./build/dod.ps1` checks the Markdown links in a `Markdown` stage, in `-Fast` too, when Node.js is on `PATH`,
  and `CONTRIBUTING.md` says so and names PowerShell 7.6 or later throughout; `build/Update-PublicApi.ps1` lists
  each RS0017 symbol only under the project whose build reported it, and `docs/api-compatibility.md` says an
  extension-block member takes both its member line and its static form; and a decision record sets the stack of
  a web frontend.
  ([ADR-0094](docs/decisions/project-template/0094-a-maintainers-word-in-the-session-authorizes-protected-paths-in-a-filter-run.md),
  [ADR-0095](docs/decisions/project-template/0095-a-web-frontend-uses-typescript-react-and-mui-and-a-documentation-site-uses-starlight.md))
