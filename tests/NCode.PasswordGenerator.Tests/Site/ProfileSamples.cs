// Copyright © NCode Group
// SPDX-License-Identifier: Apache-2.0

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace NCode.PasswordGenerator.Tests.Site;

public class ProfileSamples
{
    #region Create Tests

    [Fact]
    public void Create_WithABuiltInProfile_ReturnsOptionsThatGenerateAPassword()
    {
        // begin-snippet: UseABuiltInProfile
        var options = PasswordProfiles.Create(PasswordProfiles.Owasp);

        string password = PasswordGenerator.Default.Generate(options);
        // end-snippet
        var isValid = options.IsValid(password);

        Assert.InRange(password.Length, 15, 64);
        Assert.True(isValid);
    }

    #endregion

    #region AddPasswordProfiles Tests

    [Fact]
    public async Task AddPasswordProfiles_WithAConfigurationSection_CreatesTheProfilesItDefines()
    {
        // begin-snippet: ProfilesFromConfiguration
        var configuration = new ConfigurationBuilder()
            .AddJsonFile("Site/profiles.json")
            .Build();
        var section = configuration.GetSection("PasswordGenerator:Profiles");

        var services = new ServiceCollection();
        services.AddPasswordGenerator();
        services.AddPasswordProfiles(section);

        await using var provider = services.BuildServiceProvider();
        var profiles = provider.GetRequiredService<IPasswordProfileProvider>();
        var generator = provider.GetRequiredService<IPasswordGenerator>();

        var adminOptions = profiles.Create("Admin");
        string password = generator.Generate(adminOptions);
        // end-snippet

        var wifiOptions = profiles.Create("Wifi");
        var isValid = adminOptions.IsValid(password);

        Assert.Equal(24, adminOptions.MinLength);
        Assert.Equal(33, adminOptions.SpecialCharacters.Length);
        Assert.Equal(PasswordGeneratorOptions.AmbiguousCharacters, adminOptions.ExcludedCharacters);
        Assert.True(isValid);
        Assert.Equal(12, wifiOptions.MaxLength);
        Assert.Equal(0, wifiOptions.MinSpecialCharacters);
        Assert.Equal(["Default", "Owasp", "Nist", "PciDss", "Admin", "Wifi"], profiles.Names);
    }

    #endregion
}
