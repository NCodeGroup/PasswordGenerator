// Copyright © NCode Group
// SPDX-License-Identifier: Apache-2.0

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace NCode.PasswordGenerator.Tests;

public class DefaultPasswordProfileProviderTests : BaseTests
{
    private const string UnknownKeyMessage =
        "Profile 'Admin' has the unknown key 'MinLenght'. The keys are Base, MinLength, MaxLength, " +
        "MinLowercaseCharacters, MinUppercaseCharacters, MinNumericCharacters, MinSpecialCharacters, " +
        "SpecialCharacters, ExcludedCharacters, MaxConsecutiveIdenticalCharacters, MaxAttempts, MaxEnumerations.";

    private static IConfigurationRoot BuildConfiguration(params (string Key, string? Value)[] settings)
    {
        var pairs = settings.Select(setting => new KeyValuePair<string, string?>(setting.Key, setting.Value));
        return new ConfigurationBuilder()
            .AddInMemoryCollection(pairs)
            .Build();
    }

    private static PasswordProfileSources BuildSources(params IConfiguration[] configurations)
    {
        var sources = new PasswordProfileSources();
        var sections = configurations.Select(configuration => configuration.GetSection("Profiles"));
        sources.Sections.AddRange(sections);
        return sources;
    }

    private static DefaultPasswordProfileProvider BuildProvider(params IConfiguration[] configurations)
    {
        var sources = BuildSources(configurations);
        var accessor = Options.Create(sources);
        return new DefaultPasswordProfileProvider(accessor);
    }

    private static string[] GetFailures(IConfiguration configuration)
    {
        var validator = new PasswordProfileSourcesValidator();
        var sources = BuildSources(configuration);
        var result = validator.Validate(null, sources);

        Assert.True(result.Failed);
        Assert.NotNull(result.Failures);
        return [.. result.Failures];
    }

    #region Names Property Tests

    [Fact]
    public void Names_WhenTwoSectionsDefineTheSameName_ThenListsItOnce()
    {
        var first = BuildConfiguration(("Profiles:Admin:MinLength", "24"));
        var second = BuildConfiguration(("Profiles:ADMIN:MinLength", "28"), ("Profiles:Team:MinLength", "20"));
        var provider = BuildProvider(first, second);
        string[] expected = [.. PasswordProfiles.Names, "Admin", "Team"];

        var names = provider.Names;

        Assert.Equal(expected, names);
    }

    [Fact]
    public void Names_WhenASectionDefinesABuiltInName_ThenListsItOnlyAsBuiltIn()
    {
        var configuration = BuildConfiguration(("Profiles:owasp:MinLength", "24"), ("Profiles:Team:MinLength", "20"));
        var provider = BuildProvider(configuration);
        string[] expected = [.. PasswordProfiles.Names, "Team"];

        var names = provider.Names;

        Assert.Equal(expected, names);
    }

    #endregion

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

        var defaults = new PasswordGeneratorOptions();
        var pciDss = PasswordProfiles.Create(PasswordProfiles.PciDss);
        Assert.NotEqual(defaults.MinLength, pciDss.MinLength);

        var options = provider.Create("Admin");

        Assert.Equal(pciDss.MinLength, options.MinLength);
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
        var first = provider.Create("Admin");
        Assert.Equal(24, first.MinLength);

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

    [Fact]
    public void Create_GivenAnUnknownName_ThenThrowsAndListsTheProfiles()
    {
        var configuration = BuildConfiguration(("Profiles:Admin:MinLength", "24"));
        var provider = BuildProvider(configuration);
        string[] profiles = [.. PasswordProfiles.Names, "Admin"];
        var names = string.Join(", ", profiles);
        var expected = $"Unknown password profile 'Strict'. The profiles are {names}. (Parameter 'name')";

        var exception = Assert.Throws<ArgumentException>(() => provider.Create("Strict"));

        Assert.Equal(expected, exception.Message);
        Assert.Equal("name", exception.ParamName);
    }

    [Fact]
    public void Create_GivenANullName_ThenThrows()
    {
        var provider = BuildProvider();

        var exception = Assert.Throws<ArgumentNullException>(() => provider.Create(null!));

        Assert.Equal("name", exception.ParamName);
    }

    #endregion

    #region Validate Tests

    [Theory]
    [InlineData("Profiles:Admin:MinLenght", "24", UnknownKeyMessage)]
    [InlineData("Profiles:Admin:MinLength", "long", "Profile 'Admin' has the value 'long' for 'MinLength', which isn't a whole number.")]
    [InlineData("Profiles:Admin:MinLength", null, "Profile 'Admin' has no value for 'MinLength'.")]
    [InlineData("Profiles:Admin:Base", "Missing", "Profile 'Admin' has the base profile 'Missing', which doesn't exist.")]
    [InlineData("Profiles:owasp:MinLength", "24", "Profile 'owasp' has the name of a built-in profile. Give it another name.")]
    [InlineData("Profiles:Admin", "24", "Profile 'Admin' has the value '24', but a profile is a section of keys.")]
    public void Validate_WhenAProfileIsNotValid_ThenFailsWithItsMessage(string key, string? value, string expected)
    {
        var configuration = BuildConfiguration((key, value));

        var failures = GetFailures(configuration);

        Assert.Equal([expected], failures);
    }

    [Fact]
    public void Validate_WhenBaseProfilesFormACycle_ThenFails()
    {
        var configuration = BuildConfiguration(("Profiles:Admin:Base", "Team"), ("Profiles:Team:Base", "Admin"));

        var failures = GetFailures(configuration);

        Assert.Equal(
            [
                "Profile 'Admin' has a cycle of base profiles: Admin -> Team -> Admin.",
                "Profile 'Team' has a cycle of base profiles: Team -> Admin -> Team.",
            ],
            failures);
    }

    [Fact]
    public void Validate_WhenTheRulesCannotGenerate_ThenFails()
    {
        const string expected = "Profile 'Admin': MinLength is 80, more than MaxLength (70).";
        var configuration = BuildConfiguration(("Profiles:Admin:MinLength", "80"), ("Profiles:Admin:MaxLength", "70"));

        var failures = GetFailures(configuration);

        Assert.Equal([expected], failures);
    }

    [Fact]
    public void Validate_WhenAProfileIsAnotherProfilesBase_ThenListsItsProblemOnce()
    {
        var configuration = BuildConfiguration(("Profiles:Admin:Base", "Team"), ("Profiles:Team:MaxAttempts", "0"));

        var failures = GetFailures(configuration);

        Assert.Equal(["Profile 'Team': MaxAttempts must be at least 1, but is 0."], failures);
    }

    #endregion
}
