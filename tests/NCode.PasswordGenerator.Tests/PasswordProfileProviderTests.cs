// Copyright © NCode Group
// SPDX-License-Identifier: Apache-2.0

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace NCode.PasswordGenerator.Tests;

public class PasswordProfileProviderTests : BaseTests
{
    private const string UnknownKeyMessage =
        "Profile 'Admin' has the unknown key 'MinLenght'. The keys are Base, MinLength, MaxLength, " +
        "MinLowercaseCharacters, MinUppercaseCharacters, MinNumericCharacters, MinSpecialCharacters, " +
        "SpecialCharacters, ExcludedCharacters, MaxConsecutiveIdenticalCharacters, MaxAttempts, MaxEnumerations.";

    private static IConfigurationRoot BuildConfiguration(params (string Key, string? Value)[] settings) =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(settings.Select(setting => new KeyValuePair<string, string?>(setting.Key, setting.Value)))
            .Build();

    private static PasswordProfileSources BuildSources(params IConfiguration[] configurations)
    {
        var sources = new PasswordProfileSources();
        sources.Sections.AddRange(configurations.Select(configuration => configuration.GetSection("Profiles")));
        return sources;
    }

    private static PasswordProfileProvider BuildProvider(params IConfiguration[] configurations) =>
        new(Options.Create(BuildSources(configurations)));

    #region Create Tests

    [Fact]
    public void Create_GivenAProfileWithoutABase_ThenStartsFromTheDefaultOptions()
    {
        var configuration = BuildConfiguration(("Profiles:Admin:MinLength", "24"), ("Profiles:Admin:MaxLength", "32"));
        var provider = BuildProvider(configuration);
        var defaults = new PasswordGeneratorOptions();

        var options = provider.Create("Admin");

        Assert.Equal(24, options.MinLength);
        Assert.Equal(32, options.MaxLength);
        Assert.Equal(defaults.MinSpecialCharacters, options.MinSpecialCharacters);
        Assert.Equal(defaults.SpecialCharacters, options.SpecialCharacters);
    }

    [Fact]
    public void Create_GivenAConfiguredBase_ThenStartsFromTheBasesBase()
    {
        var configuration = BuildConfiguration(
            ("Profiles:Admin:Base", "Team"),
            ("Profiles:Admin:MaxLength", "40"),
            ("Profiles:Team:Base", "PciDss"),
            ("Profiles:Team:MinSpecialCharacters", "2"));
        var provider = BuildProvider(configuration);

        var options = provider.Create("Admin");

        Assert.Equal(12, options.MinLength);
        Assert.Equal(40, options.MaxLength);
        Assert.Equal(2, options.MinSpecialCharacters);
    }

    [Fact]
    public void Create_GivenEveryKeyInAnyCase_ThenSetsEachOption()
    {
        var configuration = BuildConfiguration(
            ("Profiles:Admin:minlength", "10"),
            ("Profiles:Admin:MaxLength", "50"),
            ("Profiles:Admin:MinLowercaseCharacters", "2"),
            ("Profiles:Admin:MinUppercaseCharacters", "3"),
            ("Profiles:Admin:MinNumericCharacters", "4"),
            ("Profiles:Admin:MinSpecialCharacters", "5"),
            ("Profiles:Admin:SpecialCharacters", "!?"),
            ("Profiles:Admin:ExcludedCharacters", "xyz"),
            ("Profiles:Admin:MaxConsecutiveIdenticalCharacters", "3"),
            ("Profiles:Admin:MaxAttempts", "77"),
            ("Profiles:Admin:MaxEnumerations", "5"));
        var provider = BuildProvider(configuration);

        var options = provider.Create("ADMIN");

        Assert.Equal(10, options.MinLength);
        Assert.Equal(50, options.MaxLength);
        Assert.Equal(2, options.MinLowercaseCharacters);
        Assert.Equal(3, options.MinUppercaseCharacters);
        Assert.Equal(4, options.MinNumericCharacters);
        Assert.Equal(5, options.MinSpecialCharacters);
        Assert.Equal("!?", options.SpecialCharacters);
        Assert.Equal("xyz", options.ExcludedCharacters);
        Assert.Equal(3, options.MaxConsecutiveIdenticalCharacters);
        Assert.Equal(77, options.MaxAttempts);
        Assert.Equal(5, options.MaxEnumerations);
    }

    [Fact]
    public void Create_WhenTwoSectionsDefineTheSameName_ThenTakesTheLaterSection()
    {
        var first = BuildConfiguration(("Profiles:Admin:MinLength", "24"));
        var second = BuildConfiguration(("Profiles:Admin:MinLength", "28"));
        var provider = BuildProvider(first, second);

        var options = provider.Create("Admin");

        Assert.Equal(28, options.MinLength);
    }

    [Fact]
    public void Create_WhenTheConfigurationChangesAfterwards_ThenFollowsIt()
    {
        var configuration = BuildConfiguration(("Profiles:Admin:MinLength", "24"));
        var provider = BuildProvider(configuration);
        Assert.Equal(24, provider.Create("Admin").MinLength);

        configuration["Profiles:Admin:MinLength"] = "30";
        var options = provider.Create("Admin");

        Assert.Equal(30, options.MinLength);
    }

    [Fact]
    public void Create_WhenTheConfigurationChangesToAnInvalidProfile_ThenThrowsAndNamesTheKey()
    {
        var configuration = BuildConfiguration(("Profiles:Admin:MinLength", "24"));
        var provider = BuildProvider(configuration);

        configuration["Profiles:Admin:MinLenght"] = "30";
        var exception = Assert.Throws<OptionsValidationException>(() => provider.Create("Admin"));

        Assert.Equal([UnknownKeyMessage], exception.Failures);
        Assert.Equal("Admin", exception.OptionsName);
    }

    #endregion
}
