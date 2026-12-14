# NCode.PasswordGenerator.Tests

The unit tests for [NCode.PasswordGenerator](../../src/NCode.PasswordGenerator/README.md). The project isn't packed
(`IsPackable` is `false`), so it never ships to nuget.org.

## What it covers

| File                                        | Covers                                                                           |
|---------------------------------------------|----------------------------------------------------------------------------------|
| `PasswordGeneratorTests.cs`                 | Generation, lengths, retries and errors                                          |
| `PasswordGeneratorPropertyTests.cs`         | FsCheck property tests of the password rules                                     |
| `PasswordGeneratorOptionsTests.cs`          | Options, setters, `IsValid`, `CharacterSet`, exclusions and the entropy estimate |
| `PasswordGeneratorOptionsValidatorTests.cs` | The validation rules                                                             |
| `PasswordProfilesTests.cs`                  | The built-in password profiles                                                   |
| `PasswordProfileProviderTests.cs`           | Profiles that configuration defines, and their validation                        |
| `PinnedPasswordBufferTests.cs`              | The pinned buffer and its zeroing                                                |
| `ServiceCollectionExtensionsTests.cs`       | `AddPasswordGenerator` registration and startup validation                       |
| `BaseTests.cs`                              | The base class that the other test classes inherit                               |
| `Usings.cs`                                 | Global usings for `Xunit` and `Moq`                                              |

## Running the tests

From the repository root:

```shell
# Every test
dotnet test

# One test class
dotnet test tests/NCode.PasswordGenerator.Tests --filter "FullyQualifiedName~PasswordGeneratorOptionsTests"

# The same filter through the project's gate script, which fails when the filter matches no test
./build/dod.ps1 -Fast -Filter 'FullyQualifiedName~PasswordGeneratorOptionsTests'
```

[CONTRIBUTING.md](../../CONTRIBUTING.md) describes the full gate that a change passes before it merges.

## Writing tests

The tests use xUnit 2 (`[Fact]` and `[Theory]`) and Moq.

Inherit `BaseTests`. Its `CreateStrictMock`, `CreateLooseMock` and `CreatePartialMock` methods create their mocks from
one strict `MockRepository`, which `BaseTests` verifies when the test class is disposed.

The library's `AssemblyInfo.cs` grants `InternalsVisibleTo` to this project and to `DynamicProxyGenAssembly2`. Tests can
therefore use internal members, and Moq can override the internal virtual seams of `PasswordGenerator`
(`GetRandomInt32`, `FisherYatesShuffle`, `CreatePinnedBuffer`, `SkipIsValid` and `SkipGenerateCore`) through
`CreatePartialMock`.

The conventions for test code are in
[csharp-tests.instructions.md](../../.github/instructions/csharp-tests.instructions.md).
