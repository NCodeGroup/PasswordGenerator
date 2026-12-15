# 1008. Password profiles are named option sets, and configuration defines them without reflection

- **Status:** Accepted
- **Date:** 2026-12-14
- **Deciders:** NCode Group maintainers

## Context

OWASP ASVS 5.0, NIST SP 800-63B-4 and PCI DSS 4.0 each state their password rules as a bundle, so apps repeat the same
options, and teams want bundles of their own in configuration. `PasswordGeneratorOptions` already holds every rule.

Binding options from configuration is the app's own `Configure<T>(IConfiguration)` call. It uses reflection unless the
binding source generator rewrites it ([ADR-1006](1006-the-library-is-native-aot-compatible-and-ci-publishes-a-smoke-application.md)),
and the binder ignores a misspelled key.

## Decision

A profile is a name plus option values. The static class `PasswordProfiles` has the built-in profiles `Default`,
`Owasp`, `Nist` and `PciDss`, which it matches in any case.

`AddPasswordProfiles` takes a configuration section whose children are profiles. Each profile has the options' keys and
`Base`, which is `Default` when missing. The library reads the keys itself with
`Microsoft.Extensions.Configuration.Abstractions`, with no binder. It refuses an unknown key, a value that isn't a whole
number, a missing `Base`, a cycle, a built-in name and rules that can't generate. Every problem is reported in one
`OptionsValidationException`, at host start and at the provider's first resolve.

`IPasswordProfileProvider` creates options by name and reads the section on every call. `AddPasswordGenerator(profile)`
makes a profile the generator's options. `IPasswordGenerator` gets no member.

## Options considered

- **Static built-ins plus a provider that reads configuration itself (chosen).** The library reads the keys without
  reflection, a misspelled key fails at startup, and a profile has a `Base`.
- **Named options filled by the binder.** It needs no library code, but a misspelled key is ignored and there is no
  `Base`.
- **A new `IPasswordGenerator` member.** It breaks implementers, or it is a default that throws as `GeneratePinned`
  does ([ADR-1001](1001-pinned-password-buffers-are-default-interface-members.md)).
- **A separate configuration package.** It keeps the dependency out of the core package, and it adds a package to
  publish.
- **No built-in profiles.** Each app copies a standard's numbers, and they drift.

## Consequences

- The package depends on `Microsoft.Extensions.Configuration.Abstractions`, which has no reflection, and the AOT smoke
  application reads profiles.
- A new option needs a line in the provider's key list and a test.
- A built-in profile's values change only with its standard.
- A configured profile can't reuse a built-in name.
- The profiles claim no compliance.

## References

- [PasswordProfiles.cs](../../src/NCode.PasswordGenerator/PasswordProfiles.cs): the built-in profiles.
- [DefaultPasswordProfileProvider.cs](../../src/NCode.PasswordGenerator/DefaultPasswordProfileProvider.cs): the provider
  that reads configuration.
- [ADR-1002](1002-password-generator-options-are-validated-when-the-host-starts.md): the options are validated when the
  host starts.
- [project-template ADR-0131](project-template/0131-public-api-is-tracked-and-evolves-compatibly.md): the public API is
  tracked and evolves compatibly.
