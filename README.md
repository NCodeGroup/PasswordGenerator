<!-- template:readme-header -->
<p align="center">
  <img src="NCodeGroup.png" alt="NCode Group" width="96" height="96">
</p>

<h1 align="center">NCode.PasswordGenerator</h1>

<p align="center">
  <a href="https://www.nuget.org/packages/NCode.PasswordGenerator/"><img alt="NuGet version" src="https://img.shields.io/nuget/v/NCode.PasswordGenerator?logo=nuget"></a>
  <a href="https://www.nuget.org/packages/NCode.PasswordGenerator/"><img alt="NuGet downloads" src="https://img.shields.io/nuget/dt/NCode.PasswordGenerator?logo=nuget"></a>
  <a href="https://github.com/NCodeGroup/PasswordGenerator/actions/workflows/ci.yml?query=branch%3Amain"><img alt="CI" src="https://github.com/NCodeGroup/PasswordGenerator/actions/workflows/ci.yml/badge.svg?branch=main"></a>
  <a href="https://www.nuget.org/packages/NCode.PasswordGenerator#supportedframeworks-body-tab"><img alt="Target framework" src="https://img.shields.io/badge/dynamic/xml?url=https%3A%2F%2Fraw.githubusercontent.com%2FNCodeGroup%2FPasswordGenerator%2Fmain%2Fsrc%2FNCode.PasswordGenerator%2FNCode.PasswordGenerator.csproj&query=%2F%2FTargetFramework%20%7C%20%2F%2FTargetFrameworks&label=target&logo=dotnet&color=512BD4"></a>
  <a href="https://passwordgenerator.ncode.io/"><img alt="Documentation" src="https://img.shields.io/badge/docs-passwordgenerator.ncode.io-512BD4"></a>
  <a href="LICENSE.txt"><img alt="License" src="https://img.shields.io/github/license/NCodeGroup/PasswordGenerator"></a>
  <a href="https://scorecard.dev/viewer/?uri=github.com/NCodeGroup/PasswordGenerator"><img alt="OpenSSF Scorecard" src="https://api.scorecard.dev/projects/github.com/NCodeGroup/PasswordGenerator/badge"></a>
  <a href="https://www.bestpractices.dev/projects/17267"><img alt="OpenSSF Best Practices" src="https://www.bestpractices.dev/projects/17267/badge"></a>
</p>
<!-- /template:readme-header -->

NCode.PasswordGenerator is a .NET library that generates cryptographically random passwords that meet configurable
rules. You can use it with dependency injection or on its own.

Issues and discussion are welcome, and code is by invitation while the design settles, as
[CONTRIBUTING.md](CONTRIBUTING.md) says.

## Installation

.NET 10 or later. The package targets `net10.0`. Version 1.x targets .NET Standard 2.1, for apps on older runtimes.

Add the package to a project:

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

## Usage

### Set the rules for one call

```csharp
using NCode.PasswordGenerator;

string password = PasswordGenerator.Default.Generate(options => options
    .SetLengthRange(20, 32)
    .SetMinSpecialCharacters(2)
    .SetExcludedCharacters(PasswordGeneratorOptions.AmbiguousCharacters));
```

The callback applies to a copy of the generator's options, so the generator's own options stay unchanged.

### Trimming and Native AOT

The package is trim-compatible and Native AOT-compatible, and CI publishes and runs a Native AOT smoke application
to prove it. The [package README](src/NCode.PasswordGenerator/README.md#trimming-and-native-aot) says how to bind
the options from configuration in a trimmed or Native AOT app.

### More

The [documentation site](https://passwordgenerator.ncode.io/) has the concepts, a guide for each task, the security
guarantees and the reference. The [package README](src/NCode.PasswordGenerator/README.md) is the page that nuget.org
shows: the options and their defaults, binding from configuration, spans, pinned buffers, errors and entropy.

## Repository layout

| Path | Contents |
| --- | --- |
| `src/NCode.PasswordGenerator/` | The library and its package. |
| `tests/NCode.PasswordGenerator.Tests/` | The unit tests. See its [README](tests/NCode.PasswordGenerator.Tests/README.md). |
| `tests/NCode.PasswordGenerator.AotSmoke/` | The Native AOT smoke application. See its [README](tests/NCode.PasswordGenerator.AotSmoke/README.md). |
| `docs/` | The architecture, the assurance case and the decision records. See its [README](docs/README.md). |
| `docs/site/` | The pages of the documentation site. |
| `build/` | The Definition of Done script, the Native AOT check and the build helpers. |

## Building from source

The quickest way to start is the dev container: open the repository in a GitHub Codespace, or in VS Code with the Dev
Containers extension, and [.devcontainer/devcontainer.json](.devcontainer/devcontainer.json) installs PowerShell 7 and
the project's tools and packages, so the commands below run as they are.

From the repository root, in PowerShell 7.6 or later:

```shell
dotnet build
dotnet test
./build/dod.ps1
```

[CONTRIBUTING.md](CONTRIBUTING.md) lists the prerequisites and describes the workflow.

## Project

<!-- template:readme-project -->
- [Documentation site](https://passwordgenerator.ncode.io/): the guides and the API reference.
- [Issues](https://github.com/NCodeGroup/PasswordGenerator/issues): report a bug or ask for a feature.
- [CONTRIBUTING.md](CONTRIBUTING.md): how to set up, build, test and propose a change.
- [SECURITY.md](SECURITY.md): how to report a vulnerability privately.
- [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md), [GOVERNANCE.md](GOVERNANCE.md) and [ROADMAP.md](ROADMAP.md): how we work together, who decides, and where the project is going.
- [docs/architecture.md](docs/architecture.md) and [docs/assurance-case.md](docs/assurance-case.md): how the project is built, and why it meets its security requirements.
- [docs/decisions/](docs/decisions/README.md): the decisions behind the design, the project's and the template's.
- [docs/replies.md](docs/replies.md): the replies the maintainers post to people outside the project.
- [CHANGELOG.md](CHANGELOG.md): in the Keep a Changelog format, what changed in each release.
- [LICENSE.txt](LICENSE.txt): the license.
<!-- /template:readme-project -->

## License

NCode.PasswordGenerator is licensed under the [Apache License 2.0](LICENSE.txt).
