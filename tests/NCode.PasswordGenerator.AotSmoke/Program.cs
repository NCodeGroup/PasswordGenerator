// Copyright © NCode Group
// SPDX-License-Identifier: Apache-2.0

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NCode.PasswordGenerator;

// Exercises the library the way an app publishes it with Native AOT: generation, dependency injection, binding
// the options from configuration and validation. It exits 0 when every check holds.
var failures = new List<string>();

void Check(bool condition, string description)
{
    if (!condition)
    {
        failures.Add(description);
    }
}

var generator = PasswordGenerator.Default;
Check(generator.Generate().Length is >= 16 and <= 64, "default generator");

var options = new PasswordGeneratorOptions().SetExactLength(24).SetMinNumericCharacters(3);
Check(generator.Generate(options) is { Length: 24 } custom && options.IsValid(custom), "options instance");

var spanOptions = options.Clone().SetExactLength(20);
Span<char> span = stackalloc char[20];
generator.Generate(spanOptions, span);
Check(spanOptions.IsValid(span), "span");

using (var owner = generator.GeneratePinned())
{
    Check(owner.Memory.Length >= 16, "pinned buffer");
}

Check(generator.Take(3).Count() == 3, "enumeration");
Check(options.EstimateEntropyBits(24) > 100, "entropy");

var configuration = new ConfigurationBuilder()
    .AddInMemoryCollection(new Dictionary<string, string?>
    {
        ["PasswordGenerator:MinLength"] = "20",
        ["PasswordGenerator:MaxLength"] = "32",
        ["PasswordGenerator:MinSpecialCharacters"] = "2",
        ["PasswordGenerator:ExcludedCharacters"] = PasswordGeneratorOptions.AmbiguousCharacters,
    })
    .Build();

var services = new ServiceCollection();
services.AddPasswordGenerator();
services.Configure<PasswordGeneratorOptions>(configuration.GetSection("PasswordGenerator"));
using var provider = services.BuildServiceProvider();

var bound = provider.GetRequiredService<IOptions<PasswordGeneratorOptions>>().Value;
Check(bound is { MinLength: 20, MaxLength: 32, MinSpecialCharacters: 2 }, "configuration binding");

var injected = provider.GetRequiredService<IPasswordGenerator>().Generate();
Check(injected.Length is >= 20 and <= 32 && bound.IsValid(injected), "dependency injection");

var invalid = new ServiceCollection();
invalid.AddPasswordGenerator(o => o.MinLength = 0);
using var invalidProvider = invalid.BuildServiceProvider();
try
{
    _ = invalidProvider.GetRequiredService<IOptions<PasswordGeneratorOptions>>().Value;
    failures.Add("invalid options accepted");
}
catch (OptionsValidationException)
{
}

foreach (var failure in failures)
{
    Console.Error.WriteLine($"Failed: {failure}");
}

return failures.Count == 0 ? 0 : 1;
