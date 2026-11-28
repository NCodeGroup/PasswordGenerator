# NCode.PasswordGenerator

[![CI](https://github.com/NCodeGroup/PasswordGenerator/actions/workflows/ci.yml/badge.svg)](https://github.com/NCodeGroup/PasswordGenerator/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/v/NCode.PasswordGenerator)](https://www.nuget.org/packages/NCode.PasswordGenerator)

NCode.PasswordGenerator is a .NET library that generates cryptographically random passwords that meet configurable
rules. You can use it with dependency injection or on its own.

## Features

- Every random choice (length, characters and order) comes from
  `System.Security.Cryptography.RandomNumberGenerator`.
- Rules for a length range, minimum counts of lowercase, uppercase, numeric and special characters, a custom set of
  special characters, the longest run of identical characters, and characters to exclude.
  `PasswordGeneratorOptions.AmbiguousCharacters` lists the characters that look alike.
- A password is returned only after `PasswordGeneratorOptions.IsValid` accepts it. The generator retries up to
  `MaxAttempts` times.
- Output as a `string`, into your own `Span<char>`, or into a pinned buffer that is zeroed when you dispose it.
- `AddPasswordGenerator` registers the generator with dependency injection, and the options are validated when the
  host starts.
- An estimate of a password's entropy in bits.
- Trim-compatible and Native AOT-compatible.

## Requirements

.NET 10 or later. The package targets `net10.0`. Version 1.x targets .NET Standard 2.1, for apps on older runtimes.

## Installation

```shell
dotnet add package NCode.PasswordGenerator
```

## Getting started

```csharp
using NCode.PasswordGenerator;

string password = PasswordGenerator.Default.Generate();
```

The defaults give a password of 16 to 64 characters with at least one lowercase, one uppercase, one numeric and one
special character, and at most 2 identical characters in a row.

## Dependency injection

Register the generator with `AddPasswordGenerator`, and pass a callback to set the options:

```csharp
using NCode.PasswordGenerator;

builder.Services.AddPasswordGenerator(options => options
    .SetLengthRange(20, 32)
    .SetMinSpecialCharacters(2)
    .SetExcludedCharacters(PasswordGeneratorOptions.AmbiguousCharacters));

public class AccountService(IPasswordGenerator passwordGenerator)
{
    public string CreateTemporaryPassword() => passwordGenerator.Generate();
}
```

`AddPasswordGenerator()` without arguments uses the defaults. It registers `PasswordGenerator` as the singleton
`IPasswordGenerator`, and leaves an `IPasswordGenerator` that you registered earlier in place.

The options are validated when the host starts (`ValidateOnStart`), and when `IOptions<PasswordGeneratorOptions>` is
first read, as in an app without a host. Options that can't generate a password throw `OptionsValidationException`,
which lists every problem. The rules are under "Validation and errors" below.

### Binding from configuration

To read the options from configuration, register the generator and bind a configuration section:

```csharp
builder.Services.AddPasswordGenerator();
builder.Services.Configure<PasswordGeneratorOptions>(builder.Configuration.GetSection("PasswordGenerator"));
```

```json
{
  "PasswordGenerator": {
    "MinLength": 20,
    "MaxLength": 32,
    "MinSpecialCharacters": 2,
    "ExcludedCharacters": "0O1Il|"
  }
}
```

`Configure` with an `IConfiguration` comes from `Microsoft.Extensions.Options.ConfigurationExtensions`, which
ASP.NET Core and the .NET Generic Host already reference.

The `MinLength` and `MaxLength` setters each reject a value on the wrong side of the other bound's current value
(`ArgumentOutOfRangeException`), and `MaxLength` starts at 64, so binding a `MinLength` above 64 throws. For such a
range, call `SetLengthRange(min, max)` in code.
