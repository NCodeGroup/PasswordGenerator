# NCode.PasswordGenerator

[![CI](https://github.com/NCodeGroup/PasswordGenerator/actions/workflows/ci.yml/badge.svg)](https://github.com/NCodeGroup/PasswordGenerator/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/v/NCode.PasswordGenerator)](https://www.nuget.org/packages/NCode.PasswordGenerator)
[![OpenSSF Scorecard](https://api.scorecard.dev/projects/github.com/NCodeGroup/PasswordGenerator/badge)](https://scorecard.dev/viewer/?uri=github.com/NCodeGroup/PasswordGenerator)
[![OpenSSF Best Practices](https://www.bestpractices.dev/projects/17267/badge)](https://www.bestpractices.dev/projects/17267)

NCode.PasswordGenerator is a .NET library that generates cryptographically random passwords that meet configurable
rules. You can use it with dependency injection or on its own.

## Requirements

.NET 10 or later. The package targets `net10.0`. Version 1.x targets .NET Standard 2.1, for apps on older runtimes.

## Installation

```shell
dotnet add package NCode.PasswordGenerator
```

## Quick start

With dependency injection, register the generator and take `IPasswordGenerator` in a constructor:

```csharp
using NCode.PasswordGenerator;

builder.Services.AddPasswordGenerator();

public class AccountService(IPasswordGenerator passwordGenerator)
{
    public string CreateTemporaryPassword() => passwordGenerator.Generate();
}
```

Without dependency injection, use the default generator:

```csharp
using NCode.PasswordGenerator;

string password = PasswordGenerator.Default.Generate();
```

## Documentation

The [package README](src/NCode.PasswordGenerator/README.md) is the full guide: the options and their defaults,
binding from configuration, spans, pinned buffers, errors and entropy. It is also the page that nuget.org shows.

## Repository layout

| Path | Contents |
| --- | --- |
| `src/NCode.PasswordGenerator/` | The library and its package. |
| `tests/NCode.PasswordGenerator.Tests/` | The unit tests. See its [README](tests/NCode.PasswordGenerator.Tests/README.md). |
| `docs/` | The architecture, the assurance case and the decision records. See its [README](docs/README.md). |
| `build/` | The Definition of Done script and the build helpers. |

## Building from source

From the repository root, in PowerShell 7:

```shell
dotnet build
dotnet test
./build/dod.ps1
```

[CONTRIBUTING.md](CONTRIBUTING.md) lists the prerequisites and describes the workflow.

## Project

- [CONTRIBUTING.md](CONTRIBUTING.md): how to set up, build, test and propose a change.
- [SECURITY.md](SECURITY.md): how to report a vulnerability privately.
- [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md), [GOVERNANCE.md](GOVERNANCE.md) and [ROADMAP.md](ROADMAP.md): how we work together, who decides, and where the project is going.
- [docs/architecture.md](docs/architecture.md) and [docs/assurance-case.md](docs/assurance-case.md): how the project is built, and why it meets its security requirements.
- [docs/decisions/](docs/decisions/README.md): the decisions behind the design, the project's and the template's.
- [CHANGELOG.md](CHANGELOG.md): what changed in each release, in the Keep a Changelog format.
- [LICENSE.txt](LICENSE.txt): the license.

## License

NCode.PasswordGenerator is licensed under the [Apache License 2.0](LICENSE.txt).
