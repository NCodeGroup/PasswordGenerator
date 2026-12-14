### Added

- A Native AOT smoke application, `tests/NCode.PasswordGenerator.AotSmoke`, that CI publishes with `PublishAot` and runs: it generates passwords, resolves the generator from dependency injection, binds the options from configuration and checks that invalid options are refused, so a change that breaks trimming or Native AOT fails the build. ([ADR-1006](docs/decisions/1006-the-library-is-native-aot-compatible-and-ci-publishes-a-smoke-application.md))

### Changed

- The package README has a "Trimming and Native AOT" section: what is compatible, and how to bind the options from configuration in a trimmed or Native AOT app with the configuration binding source generator. ([ADR-1006](docs/decisions/1006-the-library-is-native-aot-compatible-and-ci-publishes-a-smoke-application.md))
