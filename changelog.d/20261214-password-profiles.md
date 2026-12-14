### Added

- Password profiles, named sets of rules. `PasswordProfiles` creates the options of the built-in profiles `Default`, `Owasp`, `Nist` and `PciDss`, which follow OWASP ASVS 5.0, NIST SP 800-63B-4 and PCI DSS 4.0. `AddPasswordProfiles` adds the profiles that a configuration section defines, each starting from a `Base` profile, and `AddPasswordGenerator(profile)` makes a profile the options of the generator. `IPasswordProfileProvider` creates the options of a profile by name. A misspelled key, a missing base or rules that can't generate a password fail when the host starts. A guide and a reference page on the documentation site describe them. ([ADR-1008](docs/decisions/1008-password-profiles-are-named-option-sets-and-configuration-defines-them-without-reflection.md))

### Changed

- The package depends on `Microsoft.Extensions.Configuration.Abstractions`, which uses no reflection, to read profiles from configuration. ([ADR-1008](docs/decisions/1008-password-profiles-are-named-option-sets-and-configuration-defines-them-without-reflection.md))
