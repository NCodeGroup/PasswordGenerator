# Security Policy

## Report a Vulnerability

Report a vulnerability in NCode.PasswordGenerator privately. Never put it in a public issue, pull request or discussion: that tells attackers about it before a fix exists.

On the repository's **Security** tab, choose **Report a vulnerability**, or open <https://github.com/NCodeGroup/PasswordGenerator/security/advisories/new>. The report reaches the maintainers only, and the fix is discussed in a private security advisory until it is released. If the tab has no such button, open an issue that asks for a private contact, and leave out every detail of the vulnerability.

Include:

- what is affected: the package and its version, and the file, endpoint or feature;
- how to reproduce it, as steps or a proof of concept;
- what it lets an attacker do;
- any fix or mitigation you know of, and how you'd like to be credited.

## What to Expect

- An acknowledgement of the report within 14 days, then whether it is confirmed.
- A fix developed in private and released as soon as it is ready, with an entry under `### Security` in the changelog.
- Disclosure coordinated with you: the security advisory is published once the fix is released. Keep the details private until then.
- Credit for the report in the advisory, unless you'd rather not be named.

## Supported Versions

Fixes ship as a patch of the latest minor version of the current major version. Before 1.0.0, only the latest release gets fixes.

| Version | Fixes |
| --- | --- |
| The latest minor of the current major, such as 2.3.x while 2.3 is the newest minor | Yes |
| Every older version | No |

## Verify a Package

The packages are built in CI from a tagged commit of this repository, deterministically and with Source Link. They reach nuget.org through `.github/workflows/publish.yml`, which publishes them from a published GitHub release through nuget.org trusted publishing, from the `nuget` environment, which takes release tags only and waits for no approval: each publication uses a short-lived API key, neither the repository nor its organization stores a nuget.org API key, and each package's version is its release's tag, which `version.json` must hold: the `pack` job fails a release whose packages carry another version.

- Each package's PDB maps every source file to its commit in this repository, and its symbol package (`.snupkg`) is on the nuget.org symbol server. With Source Link and the nuget.org symbol server turned on in your debugger, you step into the exact source a package was built from. NuGet Package Explorer shows whether a package's Source Link and deterministic build are valid.
- nuget.org signs every package it accepts: `dotnet nuget verify --all <package>.nupkg` checks that signature.
- Each release carries build provenance: `gh attestation verify <package>.nupkg --repo NCodeGroup/PasswordGenerator` checks that a package was built by this repository's workflows from the tagged commit.

## Verify a Release

Each release tag from v2.0.0 on is signed by `.github/workflows/tag-release.yml` with [gitsign](https://github.com/sigstore/gitsign), Sigstore's keyless signing, so no key is kept anywhere. In a clone with gitsign installed, this checks that the tag was signed by that workflow on `main`:

```shell
gitsign verify-tag --certificate-identity https://github.com/NCodeGroup/PasswordGenerator/.github/workflows/tag-release.yml@refs/heads/main --certificate-oidc-issuer https://token.actions.githubusercontent.com v2.0.0
```

GitHub shows such a signature as unverified, because its certificate authority isn't GitHub's; `gitsign verify-tag` is the check that counts. The tags of v1.0.0 and v1.0.1 predate it and are unsigned.

## Scope

In scope: the code, build and CI configuration in this repository and the packages built from it, including a vulnerability that comes from how NCode.PasswordGenerator uses a dependency.

Out of scope: a vulnerability in a dependency itself. Report it to that project. Once it publishes a fix, an issue or pull request here that moves to the fixed version is welcome, though Dependabot usually proposes it first.
