# 1007. The documentation site is served at passwordgenerator.ncode.io

- **Status:** Accepted
- **Date:** 2026-12-14
- **Deciders:** NCode Group maintainers

## Context

One readme can't hold the concepts and a guide for each task. NCode Group serves each library's documentation under
`ncode.io`, one subdomain per library, built with the NCodeGroup/docs toolchain on Astro Starlight
([project-template ADR-0095](project-template/0095-a-web-frontend-uses-typescript-react-and-mui-and-a-documentation-site-uses-starlight.md)).
The zone's records are DNS only and the organization has verified `ncode.io` for GitHub Pages. A pull request's build,
and the package's project website, read `site.url` in `docs/site/site.config.json`
([project-template ADR-0152](project-template/0152-a-packages-project-page-is-its-documentation-site.md)).

## Decision

**The documentation site is served at https://passwordgenerator.ncode.io/, from the root path, and built from
`docs/site/` by the NCodeGroup/docs toolchain that `.github/workflows/docs.yml` pins by commit.**

1. `passwordgenerator.ncode.io` is a CNAME record to `ncodegroup.github.io`, DNS only; the Pages source is GitHub
   Actions, the custom domain has HTTPS enforced, and the `github-pages` environment deploys from `main` only.
2. `site.url` is `https://passwordgenerator.ncode.io`, and no project file sets `PackageProjectUrl`, so the package's
   project website is the site. The `docs_url` answer is `https://passwordgenerator.ncode.io/`.
3. Every C# sample on the site is a test's region, between `// begin-snippet: <Key>` and `// end-snippet`, that the
   site's build includes by its key, so each sample compiles and runs with the tests.
4. The workflow pins the toolchain at the newest release at least three days old, as
   [project-template ADR-0009](project-template/0009-new-dependency-versions-wait-a-cooldown.md) says; Dependabot
   moves the pin.

## Options considered

- **The readmes alone.** Rejected: they can't hold the concepts and a guide for each task.
- **A subdomain of `ncode.io` named for the library (chosen)**, as NCodeGroup/Secrets chose `secrets.ncode.io`.

## Consequences

- GitHub Pages redirects `https://ncodegroup.github.io/PasswordGenerator/` to the site, and nuget.org shows the site
  as the package's project website from the next published release.
- A pull request that removes a test region a page includes fails the site's build.
- The test project references `Microsoft.Extensions.Configuration.Json`, which only the configuration sample reads.
- `node build/site.mjs build` and `node build/site.mjs check` build and check the site locally, from the main checkout
  or any worktree, with the toolchain in the `docs` folder beside the main checkout. `build/site.mjs` is a copy of the
  toolchain's `fixture/build/site.mjs`.

## References

- `.github/workflows/docs.yml`, `build/site.mjs`, `docs/site/site.config.json`, `tests/NCode.PasswordGenerator.Tests/Site/`
