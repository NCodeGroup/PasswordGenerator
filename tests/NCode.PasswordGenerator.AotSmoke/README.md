# NCode.PasswordGenerator.AotSmoke

The Native AOT smoke application for [NCode.PasswordGenerator](../../src/NCode.PasswordGenerator/README.md). The
project isn't packed (`IsPackable` is `false`), so it never ships to nuget.org.

## What it checks

[Program.cs](Program.cs) runs the library as an app that publishes with `PublishAot` does: it generates passwords as a
string, into a span and into a pinned buffer, enumerates the generator, estimates the entropy, binds
`PasswordGeneratorOptions` from configuration, resolves `IPasswordGenerator` from dependency injection, reads a
built-in profile and a profile that configuration defines, and checks that invalid options throw
`OptionsValidationException`. It exits 0 when every check holds, and prints each failed check to the error stream and
exits 1 otherwise.

The project sets no `EnableConfigurationBindingGenerator`: `PublishAot` turns the configuration binding source
generator on, and the binding check fails if it doesn't.

## Running it

Native AOT links with the platform's native toolchain: the "Desktop development with C++" workload of Visual Studio
or its Build Tools on Windows, or `clang` and `zlib1g-dev` on Ubuntu. From the repository root:

```shell
./build/Test-Aot.ps1
```

The script publishes the application into `artifacts/NCode.PasswordGenerator.AotSmoke`, which it empties first,
checks that the output is a native executable, runs it and fails unless it exits 0. With `-Output <folder>`, it
publishes into that folder's `NCode.PasswordGenerator.AotSmoke` subfolder and leaves the rest of the folder as it is.
CI runs it in the `native-aot` job of `.github/workflows/ci.yml`. The decision is
[ADR-1006](../../docs/decisions/1006-the-library-is-native-aot-compatible-and-ci-publishes-a-smoke-application.md).
