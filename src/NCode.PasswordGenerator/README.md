<!-- template:package-header -->
# NCode.PasswordGenerator

[![CI](https://github.com/NCodeGroup/PasswordGenerator/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/NCodeGroup/PasswordGenerator/actions/workflows/ci.yml?query=branch%3Amain) [![Target framework](https://img.shields.io/badge/dynamic/xml?url=https%3A%2F%2Fraw.githubusercontent.com%2FNCodeGroup%2FPasswordGenerator%2Fmain%2Fsrc%2FNCode.PasswordGenerator%2FNCode.PasswordGenerator.csproj&query=%2F%2FTargetFramework%20%7C%20%2F%2FTargetFrameworks&label=target&logo=dotnet&color=512BD4)](https://www.nuget.org/packages/NCode.PasswordGenerator#supportedframeworks-body-tab) [![Documentation](https://img.shields.io/badge/docs-passwordgenerator.ncode.io-512BD4)](https://passwordgenerator.ncode.io/) [![License](https://img.shields.io/github/license/NCodeGroup/PasswordGenerator)](https://github.com/NCodeGroup/PasswordGenerator/blob/main/LICENSE.txt)
<!-- /template:package-header -->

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
- Profiles, which are named sets of rules: built-in ones for OWASP, NIST and PCI DSS, and ones that configuration
  defines.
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

The `MinLength` and `MaxLength` setters accept any value, so a section can set any range, such as a `MinLength` of 80
and a `MaxLength` of 100, whatever the order of its keys. `AddPasswordGenerator` checks the pair when the host starts.

### Profiles

A profile is a named set of rules. The built-in profiles are `Default`; `Owasp`, with 15 to 64 characters and OWASP's 33
special characters; `Nist`, with 15 to 64 characters; and `PciDss`, with 12 to 64 letters and digits. The names are not
case-sensitive:

```csharp
var options = PasswordProfiles.Create(PasswordProfiles.Owasp);

string password = PasswordGenerator.Default.Generate(options);
```

A profile becomes the generator's options when you pass its name to `AddPasswordGenerator`, with an optional callback.
`AddPasswordProfiles` adds the profiles of a configuration section:

```csharp
builder.Services.AddPasswordGenerator("Admin");
builder.Services.AddPasswordProfiles(builder.Configuration.GetSection("PasswordGenerator:Profiles"));
```

```json
{
  "PasswordGenerator": {
    "Profiles": {
      "Admin": {
        "Base": "Owasp",
        "MinLength": 24,
        "ExcludedCharacters": "0O1Il|"
      }
    }
  }
}
```

A profile has a `Base`, which is `Default` when it is missing, and the options' own keys. It can't take the name of a
built-in profile. The profiles are validated when the host starts, and the library reads the keys itself, with no
reflection.

`IPasswordProfileProvider` creates the options of a profile by name:

```csharp
var profiles = provider.GetRequiredService<IPasswordProfileProvider>();
PasswordGeneratorOptions options = profiles.Create("Admin");

string password = generator.Generate(options);
```

## Generating passwords

A generator is safe to share across threads. Don't change an options instance while a generator uses it.

The samples below use a `generator` variable of type `IPasswordGenerator`, such as `PasswordGenerator.Default` or an
instance from dependency injection.

### Strings

`Generate()` uses the generator's own options. The length of the string is drawn at random from `MinLength` to
`MaxLength`, both included, except that it is never below the sum of the minimum character counts:

```csharp
string password = generator.Generate();
```

To change the rules for one call, pass a callback. The callback applies to a copy of the generator's options, so the
generator's own options stay unchanged:

```csharp
string password = generator.Generate(options => options.SetExactLength(32));
```

You can also pass a `PasswordGeneratorOptions` instance:

```csharp
var options = new PasswordGeneratorOptions()
    .SetExactLength(24)
    .SetMinNumericCharacters(3);

string password = generator.Generate(options);
```

Without dependency injection, `new PasswordGenerator(options)` makes a generator whose own options are `options`:

```csharp
var generator = new PasswordGenerator(options);
```

### Into a span

To keep a password out of a `string`, generate it into your own `Span<char>`:

```csharp
Span<char> buffer = stackalloc char[20];
generator.Generate(buffer);
```

The password fills the whole span. The length of the span is the length of the password, and it must be from `MinLength`
to `MaxLength`, or the method throws `InvalidOperationException`. When no valid password is found, the method clears
the span before it throws.

### Pinned buffers

`GeneratePinned()` returns the password in a buffer that you dispose when you finish with it:

```csharp
using System.Buffers;

using IMemoryOwner<char> owner = generator.GeneratePinned();
ReadOnlySpan<char> password = owner.Memory.Span;
```

The buffer is on the pinned object heap, so the garbage collector never copies it, and disposing the owner zeroes it.
`Memory` throws `ObjectDisposedException` after you dispose the owner. The overloads take nothing, a callback, or
options, like `Generate`. An `IPasswordGenerator` that is implemented outside the library throws
`NotSupportedException` from them unless it overrides them.

### Many passwords

A generator is also an `IEnumerable<string>`, so you can use LINQ to take several passwords:

```csharp
using System.Linq;

List<string> passwords = generator.Take(5).ToList();
```

Enumerating a generator yields at most `MaxEnumerations` passwords (100 by default), each with the generator's own
options.

## Options

`PasswordGeneratorOptions` holds the rules. Every setter returns the options, so calls chain.

| Property | Setter | Default | Rule |
| --- | --- | --- | --- |
| `MinLength` | `SetMinLength` | `16` | The shortest password, unless the minimum character counts add up to more. |
| `MaxLength` | `SetMaxLength` | `64` | The longest password. |
| `ExactLength` (set only) | `SetExactLength` | none | Sets both length bounds to one value. |
| `MinLowercaseCharacters` | `SetMinLowercaseCharacters` | `1` | The fewest lowercase characters. |
| `MinUppercaseCharacters` | `SetMinUppercaseCharacters` | `1` | The fewest uppercase characters. |
| `MinNumericCharacters` | `SetMinNumericCharacters` | `1` | The fewest numeric characters. |
| `MinSpecialCharacters` | `SetMinSpecialCharacters` | `1` | The fewest special characters. |
| `SpecialCharacters` | `SetSpecialCharacters` | listed below | The characters that count as special. |
| `ExcludedCharacters` | `SetExcludedCharacters` | empty | Characters that never appear in a password. |
| `MaxConsecutiveIdenticalCharacters` | `SetMaxConsecutiveIdenticalCharacters` | `2` | The longest run of one character. |
| `MaxAttempts` | `SetMaxAttempts` | `10000` | The tries before the generator gives up. |
| `MaxEnumerations` | `SetMaxEnumerations` | `100` | The passwords an enumeration yields. |

`SetLengthRange(min, max)` sets both bounds at once. `Reset()` restores the defaults, and `Clone()` copies the options.
`CharacterSet` is every character that a password can contain. `IsValid(password)` checks a password against the rules,
and rejects one that holds an excluded character.

### Character sets

The lowercase characters are `a` to `z`, the uppercase characters are `A` to `Z`, and the numeric characters are `0` to
`9`. The default special characters are these 29:

```text
!#$%&()*+,-./:;<=>?@[]^_`{|}~
```

`PasswordGeneratorOptions.AmbiguousCharacters` lists the characters that look alike:

```text
0O1Il|
```

A class whose minimum is 0 is left out of `CharacterSet`. Excluded characters are removed from every class.

## Validation and errors

`AddPasswordGenerator` rejects options with `OptionsValidationException` when:

- every minimum count is 0;
- `MinLength` is below 1;
- `MinLength` is greater than `MaxLength`;
- the minimum counts add up to more than `MaxLength`;
- `MaxAttempts` or `MaxConsecutiveIdenticalCharacters` is below 1;
- a class has a minimum above 0 and no character is left after the exclusions.

`SetLengthRange` and `EstimateEntropyBits` throw `ArgumentOutOfRangeException` when:

- `SetLengthRange` gets a minimum above its maximum;
- `EstimateEntropyBits` gets a negative length.

`Generate` and `GeneratePinned` throw `InvalidOperationException` when:

- `MinLength` is greater than `MaxLength`;
- the length is outside the range from `MinLength` to `MaxLength`, or is 0 or less;
- every minimum count is 0;
- the minimum counts don't fit the length;
- no valid password is found in `MaxAttempts` tries (the message is "Too many attempts.").

They throw `ArgumentException` when a class with a minimum above 0 has no character left. This happens only for options
that `AddPasswordGenerator` didn't validate.

## Password strength

`EstimateEntropyBits(length)` returns the length times the base 2 logarithm of the number of distinct characters in
`CharacterSet`. The result is an upper bound, because the minimum counts and the limit on identical characters in a row
narrow the choices.

```csharp
double defaults = new PasswordGeneratorOptions().EstimateEntropyBits(16);
// about 104 bits: 16 characters from a set of 91

double unambiguous = new PasswordGeneratorOptions()
    .SetExcludedCharacters(PasswordGeneratorOptions.AmbiguousCharacters)
    .EstimateEntropyBits(16);
// about 103 bits: 16 characters from a set of 85
```

## Trimming and Native AOT

The package is trim-compatible and Native AOT-compatible: it sets `IsTrimmable` and `IsAotCompatible`, so its build
reports any trim or AOT warning, and it uses no reflection that the trimmer can't see. A smoke application that CI
publishes with `PublishAot` generates passwords, resolves the generator from dependency injection, binds the options
from configuration and checks the validation on every change
([the decision](https://github.com/NCodeGroup/PasswordGenerator/blob/main/docs/decisions/1006-the-library-is-native-aot-compatible-and-ci-publishes-a-smoke-application.md)).

Binding the options from configuration, as in "Binding from configuration" above, is your app's call to
`Configure<PasswordGeneratorOptions>`, which binds without reflection through the configuration binding source
generator. `PublishAot` turns the generator on. An app that only trims turns it on in its project file:

```xml
<PropertyGroup>
  <EnableConfigurationBindingGenerator>true</EnableConfigurationBindingGenerator>
</PropertyGroup>
```

## Learn more

- [Documentation site](https://passwordgenerator.ncode.io/)
- [Repository](https://github.com/NCodeGroup/PasswordGenerator)
- [Changelog](https://github.com/NCodeGroup/PasswordGenerator/blob/main/CHANGELOG.md)
- [Issues and questions](https://github.com/NCodeGroup/PasswordGenerator/issues)
- [Report a vulnerability privately](https://github.com/NCodeGroup/PasswordGenerator/blob/main/SECURITY.md)
- [Contributing](https://github.com/NCodeGroup/PasswordGenerator/blob/main/CONTRIBUTING.md)

## License

NCode.PasswordGenerator is licensed under the
[Apache License 2.0](https://github.com/NCodeGroup/PasswordGenerator/blob/main/LICENSE.txt).
