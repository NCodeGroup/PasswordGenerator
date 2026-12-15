// Copyright © NCode Group
// SPDX-License-Identifier: Apache-2.0

namespace NCode.PasswordGenerator.Tests;

public class PasswordProfilesTests : BaseTests
{
    private const string OwaspSpecialCharacters = " !\"#$%&'()*+,-./:;<=>?@[\\]^_`{|}~";

    #region Names Property Tests

    [Fact]
    public void Names_WhenRead_ThenListsTheBuiltInProfiles()
    {
        var names = PasswordProfiles.Names;

        Assert.Equal(["Default", "Owasp", "Nist", "PciDss"], names);
    }

    #endregion

    #region Create Tests

    [Theory]
    [InlineData("Default", 16, 64, 1)]
    [InlineData("Owasp", 15, 64, 1)]
    [InlineData("owasp", 15, 64, 1)]
    [InlineData("Nist", 15, 64, 1)]
    [InlineData("PciDss", 12, 64, 0)]
    [InlineData("PCIDSS", 12, 64, 0)]
    public void Create_GivenABuiltInName_ThenReturnsItsRules(string name, int minLength, int maxLength, int special)
    {
        var options = PasswordProfiles.Create(name);

        Assert.Equal(minLength, options.MinLength);
        Assert.Equal(maxLength, options.MaxLength);
        Assert.Equal(special, options.MinSpecialCharacters);
        Assert.Equal(1, options.MinLowercaseCharacters);
        Assert.Equal(1, options.MinUppercaseCharacters);
        Assert.Equal(1, options.MinNumericCharacters);
    }

    [Fact]
    public void Create_GivenOwasp_ThenReturnsOwaspsSpecialCharacters()
    {
        var options = PasswordProfiles.Create(PasswordProfiles.Owasp);

        Assert.Equal(OwaspSpecialCharacters, options.SpecialCharacters);
        Assert.Equal(33, options.SpecialCharacters.Length);
    }

    [Theory]
    [InlineData("Default")]
    [InlineData("Owasp")]
    [InlineData("Nist")]
    [InlineData("PciDss")]
    public void Create_GivenABuiltInName_ThenTheOptionsGenerateAValidPassword(string name)
    {
        var options = PasswordProfiles.Create(name);

        var errors = options.GetConfigurationErrors();
        var password = PasswordGenerator.Default.Generate(options);
        var isValid = options.IsValid(password);

        Assert.Empty(errors);
        Assert.True(isValid);
    }

    [Fact]
    public void Create_GivenAnUnknownName_ThenThrowsAndListsTheNames()
    {
        const string expected = "Unknown password profile 'Strict'. The built-in profiles are Default, Owasp, Nist, PciDss. (Parameter 'name')";

        var exception = Assert.Throws<ArgumentException>(() => PasswordProfiles.Create("Strict"));

        Assert.Equal(expected, exception.Message);
        Assert.Equal("name", exception.ParamName);
    }

    [Fact]
    public void Create_GivenANullName_ThenThrows()
    {
        var exception = Assert.Throws<ArgumentNullException>(() => PasswordProfiles.Create(null!));

        Assert.Equal("name", exception.ParamName);
    }

    #endregion

    #region IsBuiltIn Tests

    [Theory]
    [InlineData("Default", true)]
    [InlineData("OWASP", true)]
    [InlineData("pcidss", true)]
    [InlineData("Admin", false)]
    public void IsBuiltIn_GivenAName_ThenTellsWhetherItIsABuiltInProfile(string name, bool expected)
    {
        var isBuiltIn = PasswordProfiles.IsBuiltIn(name);

        Assert.Equal(expected, isBuiltIn);
    }

    #endregion
}
