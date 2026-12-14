// Copyright © NCode Group
// SPDX-License-Identifier: Apache-2.0

namespace NCode.PasswordGenerator.Tests.Site;

public class RulesSamples
{
    [Fact]
    public void SetLengthRange_GeneratesWithinTheRange()
    {
        // begin-snippet: RulesLengthRange
        var options = new PasswordGeneratorOptions().SetLengthRange(20, 32);

        string password = PasswordGenerator.Default.Generate(options);
        // end-snippet

        Assert.InRange(password.Length, 20, 32);
    }

    [Fact]
    public void SetMinimumCounts_GeneratesAtLeastThoseCounts()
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
    public void SetSpecialCharacters_GeneratesOnlyFromTheGivenSpecialCharacters()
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
    public void SetExcludedCharacters_GeneratesNoExcludedCharacter()
    {
        // begin-snippet: RulesExcludeAmbiguous
        var options = new PasswordGeneratorOptions()
            .SetExcludedCharacters(PasswordGeneratorOptions.AmbiguousCharacters);

        string password = PasswordGenerator.Default.Generate(options);
        // end-snippet

        Assert.DoesNotContain(password, PasswordGeneratorOptions.AmbiguousCharacters.Contains);
    }

    [Fact]
    public void SetMinSpecialCharacters_WithZero_GeneratesNoSpecialCharacter()
    {
        // begin-snippet: RulesNoSpecial
        var options = new PasswordGeneratorOptions().SetMinSpecialCharacters(0);

        string password = PasswordGenerator.Default.Generate(options);
        // end-snippet

        var hasSpecial = password.Any(c => options.SpecialCharacters.Contains(c));

        Assert.False(hasSpecial);
    }

    [Fact]
    public void IsValid_ChecksAPasswordAgainstTheRules()
    {
        // begin-snippet: RulesIsValid
        var options = new PasswordGeneratorOptions().SetLengthRange(8, 12);

        bool accepted = options.IsValid("Abcdef1!x");
        bool tooShort = options.IsValid("Ab1!");
        // end-snippet

        Assert.True(accepted);
        Assert.False(tooShort);
    }

    [Fact]
    public void EstimateEntropyBits_ReturnsTheUpperBound()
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
}
