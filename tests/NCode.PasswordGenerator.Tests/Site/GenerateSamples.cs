// Copyright © NCode Group
// SPDX-License-Identifier: Apache-2.0

using System.Buffers;

namespace NCode.PasswordGenerator.Tests.Site;

public class GenerateSamples
{
    #region Constructor Tests

    [Fact]
    public void Constructor_WithOptions_GeneratesWithThoseOptions()
    {
        // begin-snippet: ConstructGenerator
        var options = new PasswordGeneratorOptions().SetExactLength(24);
        var generator = new PasswordGenerator(options);

        string password = generator.Generate();
        // end-snippet

        Assert.Equal(24, password.Length);
    }

    #endregion

    #region Generate Tests

    [Fact]
    public void Generate_WithDefaultGenerator_ReturnsPasswordThatMeetsTheDefaultRules()
    {
        // begin-snippet: GenerateDefault
        string password = PasswordGenerator.Default.Generate();
        // end-snippet

        var defaults = new PasswordGeneratorOptions();
        var isValid = defaults.IsValid(password);

        Assert.True(isValid);
    }

    [Fact]
    public void Generate_WithCallback_ReturnsPasswordThatMeetsTheCallbacksRules()
    {
        // begin-snippet: GenerateWithCallback
        string password = PasswordGenerator.Default.Generate(options => options
            .SetLengthRange(20, 32)
            .SetMinSpecialCharacters(2)
            .SetExcludedCharacters(PasswordGeneratorOptions.AmbiguousCharacters));
        // end-snippet

        var rules = new PasswordGeneratorOptions()
            .SetLengthRange(20, 32)
            .SetMinSpecialCharacters(2)
            .SetExcludedCharacters(PasswordGeneratorOptions.AmbiguousCharacters);
        var isValid = rules.IsValid(password);

        Assert.True(isValid);
    }

    [Fact]
    public void Generate_WithOptions_ReturnsPasswordOfTheExactLength()
    {
        IPasswordGenerator generator = PasswordGenerator.Default;

        // begin-snippet: GenerateWithOptions
        var options = new PasswordGeneratorOptions()
            .SetExactLength(24)
            .SetMinNumericCharacters(3);

        string password = generator.Generate(options);
        // end-snippet

        var isValid = options.IsValid(password);

        Assert.Equal(24, password.Length);
        Assert.True(isValid);
    }

    [Fact]
    public void Generate_IntoSpan_FillsTheWholeSpan()
    {
        IPasswordGenerator generator = PasswordGenerator.Default;

        // begin-snippet: GenerateIntoSpan
        Span<char> buffer = stackalloc char[20];
        generator.Generate(buffer);
        // end-snippet

        var defaults = new PasswordGeneratorOptions();
        var isValid = defaults.IsValid(buffer);

        Assert.True(isValid);
    }

    #endregion

    #region GeneratePinned Tests

    [Fact]
    public void GeneratePinned_WithDefaultGenerator_ReturnsPasswordThatMeetsTheDefaultRules()
    {
        IPasswordGenerator generator = PasswordGenerator.Default;

        // begin-snippet: GeneratePinned
        using IMemoryOwner<char> owner = generator.GeneratePinned();
        ReadOnlySpan<char> password = owner.Memory.Span;
        // end-snippet

        var defaults = new PasswordGeneratorOptions();
        var isValid = defaults.IsValid(password);

        Assert.True(isValid);
    }

    #endregion

    #region GetEnumerator Tests

    [Fact]
    public void GetEnumerator_WithTake_YieldsTheRequestedPasswords()
    {
        IPasswordGenerator generator = PasswordGenerator.Default;

        // begin-snippet: GenerateMany
        List<string> passwords = generator.Take(5).ToList();
        // end-snippet

        Assert.Equal(5, passwords.Count);
    }

    #endregion
}
