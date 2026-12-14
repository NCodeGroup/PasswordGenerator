// Copyright © NCode Group
// SPDX-License-Identifier: Apache-2.0

namespace NCode.PasswordGenerator.Tests.Site;

public class RulesSamples
{
    #region Generate Tests

    [Fact]
    public void Generate_WithLengthRange_ReturnsPasswordWithinTheRange()
    {
        // begin-snippet: RulesLengthRange
        var options = new PasswordGeneratorOptions().SetLengthRange(20, 32);

        string password = PasswordGenerator.Default.Generate(options);
        // end-snippet

        Assert.InRange(password.Length, 20, 32);
    }

    [Fact]
    public void Generate_WithMinimumCounts_ReturnsPasswordWithAtLeastThoseCounts()
    {
        // begin-snippet: RulesMinimumCounts
        var options = new PasswordGeneratorOptions()
            .SetMinLowercaseCharacters(2)
            .SetMinUppercaseCharacters(2)
            .SetMinNumericCharacters(2)
            .SetMinSpecialCharacters(2);

        string password = PasswordGenerator.Default.Generate(options);
        // end-snippet

        var isValid = options.IsValid(password);

        Assert.True(isValid);
    }

    [Fact]
    public void Generate_WithSpecialCharacters_ReturnsOnlyThoseSpecialCharacters()
    {
        // begin-snippet: RulesSpecialCharacters
        var options = new PasswordGeneratorOptions()
            .SetMinSpecialCharacters(3)
            .SetSpecialCharacters("!@#$");

        string password = PasswordGenerator.Default.Generate(options);
        // end-snippet

        var isValid = options.IsValid(password);
        var onlyAllowed = password.All(c => char.IsLetterOrDigit(c) || "!@#$".Contains(c));

        Assert.True(isValid);
        Assert.True(onlyAllowed);
    }

    [Fact]
    public void Generate_WithOwaspSpecialCharacters_ReturnsOnlyThoseSpecialCharacters()
    {
        // begin-snippet: OwaspSpecialCharacters
        var options = new PasswordGeneratorOptions()
            .SetMinSpecialCharacters(2)
            .SetSpecialCharacters(" !\"#$%&'()*+,-./:;<=>?@[\\]^_`{|}~");

        string password = PasswordGenerator.Default.Generate(options);
        // end-snippet

        var isValid = options.IsValid(password);
        var onlyAllowed = password.All(c => char.IsLetterOrDigit(c) || options.SpecialCharacters.Contains(c));

        Assert.Equal(33, options.SpecialCharacters.Length);
        Assert.True(isValid);
        Assert.True(onlyAllowed);
    }

    [Fact]
    public void Generate_WithAmbiguousCharactersExcluded_ReturnsNoAmbiguousCharacter()
    {
        // begin-snippet: RulesExcludeAmbiguous
        var options = new PasswordGeneratorOptions()
            .SetExcludedCharacters(PasswordGeneratorOptions.AmbiguousCharacters);

        string password = PasswordGenerator.Default.Generate(options);
        // end-snippet

        Assert.DoesNotContain(password, PasswordGeneratorOptions.AmbiguousCharacters.Contains);
    }

    [Fact]
    public void Generate_WithNoMinSpecialCharacters_ReturnsNoSpecialCharacter()
    {
        // begin-snippet: RulesNoSpecial
        var options = new PasswordGeneratorOptions().SetMinSpecialCharacters(0);

        string password = PasswordGenerator.Default.Generate(options);
        // end-snippet

        var hasSpecial = password.Any(c => options.SpecialCharacters.Contains(c));

        Assert.False(hasSpecial);
    }

    #endregion

    #region IsValid Tests

    [Fact]
    public void IsValid_WithLengthRange_AcceptsOnlyPasswordsInTheRange()
    {
        // begin-snippet: RulesIsValid
        var options = new PasswordGeneratorOptions().SetLengthRange(8, 12);

        bool accepted = options.IsValid("Abcdef1!x");
        bool tooShort = options.IsValid("Ab1!");
        // end-snippet

        Assert.True(accepted);
        Assert.False(tooShort);
    }

    #endregion

    #region EstimateEntropyBits Tests

    [Fact]
    public void EstimateEntropyBits_WithAndWithoutAmbiguousCharacters_ReturnsTheUpperBound()
    {
        // begin-snippet: EstimateEntropy
        double defaults = new PasswordGeneratorOptions().EstimateEntropyBits(16);

        double unambiguous = new PasswordGeneratorOptions()
            .SetExcludedCharacters(PasswordGeneratorOptions.AmbiguousCharacters)
            .EstimateEntropyBits(16);
        // end-snippet

        Assert.InRange(defaults, 104.0, 104.2);
        Assert.InRange(unambiguous, 102.5, 102.6);
    }

    #endregion
}
