// Copyright © NCode Group
// SPDX-License-Identifier: Apache-2.0

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NCode.PasswordGenerator;

// Exercises the library the way an app publishes it with Native AOT: generation, dependency injection, binding
// the options from configuration, validation and profiles. It exits 0 when every check holds.
const string configurationSection = "PasswordGenerator";

var failures = new List<string>();

void Check(bool condition, string description)
{
    if (!condition)
    {
        failures.Add(description);
    }
}

var generator = PasswordGenerator.Default;
var defaultPassword = generator.Generate();
Check(defaultPassword.Length is >= 16 and <= 64, "default generator");

var options = new PasswordGeneratorOptions().SetExactLength(24).SetMinNumericCharacters(3);
var customPassword = generator.Generate(options);
var customIsValid = options.IsValid(customPassword);
Check(customPassword.Length == 24 && customIsValid, "options instance");

var spanOptions = options.Clone().SetExactLength(20);
Span<char> span = stackalloc char[20];
generator.Generate(spanOptions, span);
var spanIsValid = spanOptions.IsValid(span);
Check(spanIsValid, "span");

using var owner = generator.GeneratePinned();
Check(owner.Memory.Length >= 16, "pinned buffer");

var enumerated = generator.Take(3).Count();
Check(enumerated == 3, "enumeration");

var entropy = options.EstimateEntropyBits(24);
Check(entropy > 100, "entropy");

var settings = new Dictionary<string, string?>
{
    [$"{configurationSection}:MinLength"] = "20",
    [$"{configurationSection}:MaxLength"] = "32",
    [$"{configurationSection}:MinSpecialCharacters"] = "2",
    [$"{configurationSection}:ExcludedCharacters"] = PasswordGeneratorOptions.AmbiguousCharacters,
};
var configuration = new ConfigurationBuilder().AddInMemoryCollection(settings).Build();
var section = configuration.GetSection(configurationSection);

var services = new ServiceCollection();
services.AddPasswordGenerator();
services.Configure<PasswordGeneratorOptions>(section);
using var provider = services.BuildServiceProvider();

var bound = provider.GetRequiredService<IOptions<PasswordGeneratorOptions>>().Value;
Check(bound is { MinLength: 20, MaxLength: 32, MinSpecialCharacters: 2 }, "configuration binding");

var injected = provider.GetRequiredService<IPasswordGenerator>().Generate();
var injectedIsValid = bound.IsValid(injected);
Check(injected.Length is >= 20 and <= 32 && injectedIsValid, "dependency injection");

var invalid = new ServiceCollection();
invalid.AddPasswordGenerator(o => o.MinLength = 0);
using var invalidProvider = invalid.BuildServiceProvider();
var invalidRefused = false;
try
{
    _ = invalidProvider.GetRequiredService<IOptions<PasswordGeneratorOptions>>().Value;
}
catch (OptionsValidationException)
{
    invalidRefused = true;
}

Check(invalidRefused, "invalid options refused");

var profileSettings = new Dictionary<string, string?>
{
    ["Profiles:Admin:Base"] = "Owasp",
    ["Profiles:Admin:MinLength"] = "24",
};
var profileConfiguration = new ConfigurationBuilder().AddInMemoryCollection(profileSettings).Build();

var profileSection = profileConfiguration.GetSection("Profiles");

var profileServices = new ServiceCollection();
profileServices.AddPasswordGenerator("Admin");
profileServices.AddPasswordProfiles(profileSection);
using var profileProvider = profileServices.BuildServiceProvider();

var profiles = profileProvider.GetRequiredService<IPasswordProfileProvider>();
var admin = profiles.Create("Admin");
var pciDss = profiles.Create(PasswordProfiles.PciDss);
Check(admin is { MinLength: 24, MaxLength: 64 } && pciDss is { MinLength: 12, MinSpecialCharacters: 0 }, "profiles");

var profilePassword = profileProvider.GetRequiredService<IPasswordGenerator>().Generate();
var profilePasswordIsValid = admin.IsValid(profilePassword);
Check(profilePasswordIsValid, "profile as the default options");

foreach (var failure in failures)
{
    Console.Error.WriteLine($"Failed: {failure}");
}

return failures.Count == 0 ? 0 : 1;
