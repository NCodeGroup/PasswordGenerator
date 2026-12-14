# 1006. The library is Native AOT compatible, and CI publishes a smoke application to prove it

- **Status:** Accepted
- **Date:** 2026-12-13
- **Deciders:** NCode Group maintainers

## Context

An app that publishes with trimming or Native AOT fails at run time, not at build time, when a library uses
reflection that the trimmer cannot see. The library declares `IsAotCompatible`
([ADR-1000](1000-the-library-targets-the-newest-dotnet-lts-release.md)), which turns on the trim, AOT and single-file
analyzers in its build. An analyzer sees the library's own code, not how an app wires it: dependency injection,
options binding and validation. Nothing runs the library in a native image.

The repository has one package, NCode.PasswordGenerator. It uses no reflection: it generates with spans over
`RandomNumberGenerator`, and `AddPasswordGenerator` registers closed generic types, which the trimmer sees. Binding
the options from configuration is the app's own call to `Configure<T>(IConfiguration)` from
`Microsoft.Extensions.Options.ConfigurationExtensions`, which binds with reflection unless the configuration binding
source generator rewrites the call.

## Decision

The package NCode.PasswordGenerator is trim and Native AOT compatible. Its project sets `IsTrimmable` and
`IsAotCompatible`, and a trim or AOT finding is fixed in the code and never suppressed. A finding that cannot be fixed
is annotated with `RequiresUnreferencedCode` or `RequiresDynamicCode` and its reason, and a new record then says which
APIs are no longer compatible.

A smoke application, [tests/NCode.PasswordGenerator.AotSmoke](../../tests/NCode.PasswordGenerator.AotSmoke/README.md),
is published with `PublishAot` and run by [build/Test-Aot.ps1](../../build/Test-Aot.ps1) in the `native-aot` job of
CI. It generates passwords as a string, into a span and into a pinned buffer, resolves the generator from dependency
injection, binds the options from configuration with the configuration binding source generator, and checks that
invalid options are refused. The job fails on a trim or AOT warning (warnings are errors), a publish that fails, or an
exit code other than 0.

## Options considered

- **A smoke application published and run in CI (chosen).** It proves the native image works, including the
  framework pieces the library depends on, and a regression fails before it merges.
- **The analyzers alone.** They see only the library's code, so a registration or binding pattern that breaks in a
  native image passes the build.
- **The check inside `build/dod.ps1`.** The template owns that script, and it would make every contributor install the
  native toolchain to run the gate.

## Consequences

- A change that breaks trimming or Native AOT fails CI.
- The smoke application is in the solution, so restoring the solution downloads the ILCompiler packages, and
  `dotnet build` analyzes it with the AOT analyzers.
- Running `./build/Test-Aot.ps1` locally needs the platform's native toolchain.
- A change that adds an API that could use reflection, such as dependency injection, options or serialization, adds a
  call to the smoke application.
- Apps that trim without Native AOT turn on `EnableConfigurationBindingGenerator` to bind the options from
  configuration; the package README says so.

## References

- [Program.cs](../../tests/NCode.PasswordGenerator.AotSmoke/Program.cs): the smoke application.
- [ADR-1000](1000-the-library-targets-the-newest-dotnet-lts-release.md): the library declares `IsAotCompatible`.
- [NCodeGroup/Secrets#103](https://github.com/NCodeGroup/Secrets/issues/103): the same decision for the Secrets
  packages.
- [Native AOT deployment](https://learn.microsoft.com/dotnet/core/deploying/native-aot): the toolchain and the
  limitations of Native AOT (read 2026-12-13).
