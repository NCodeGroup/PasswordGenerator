// Copyright © NCode Group
// SPDX-License-Identifier: Apache-2.0

namespace NCode.PasswordGenerator.Tests;

public class PasswordGeneratorOptionsTests : BaseTests
{
    [Fact]
    public void MinLength_WhenSetAboveMaxLength_ThenKeepsValue()
    {
        var options = new PasswordGeneratorOptions { MinLength = 80 };

        Assert.Equal(80, options.MinLength);
        Assert.Equal(64, options.MaxLength);
    }

    [Fact]
    public void MaxLength_WhenSetBelowMinLength_ThenKeepsValue()
    {
        var options = new PasswordGeneratorOptions { MaxLength = 8 };

        Assert.Equal(16, options.MinLength);
        Assert.Equal(8, options.MaxLength);
    }

    [Fact]
    public void ExactLength_Valid()
    {
        var options = new PasswordGeneratorOptions
        {
            MinLength = 5,
            MaxLength = 10
        };

        options.ExactLength = options.MinLength - 1;

        Assert.Equal(4, options.MinLength);
        Assert.Equal(4, options.MaxLength);

        options.ExactLength = options.MaxLength + 1;

        Assert.Equal(5, options.MinLength);
        Assert.Equal(5, options.MaxLength);
    }

    [Fact]
    public void SetLengthRange_Valid()
    {
        var options = new PasswordGeneratorOptions
        {
            MinLength = 5,
            MaxLength = 10
        };

        options.SetLengthRange(1, 3);

        Assert.Equal(1, options.MinLength);
        Assert.Equal(3, options.MaxLength);

        options.SetLengthRange(13, 17);

        Assert.Equal(13, options.MinLength);
        Assert.Equal(17, options.MaxLength);
    }

    [Fact]
    public void IsValid_WhenSpecialCharactersChangedAfterUse_ThenUsesNewSpecialCharacters()
    {
        const string password = "ab!";

        var options = new PasswordGeneratorOptions
        {
            MinNumericCharacters = 0,
            MinUppercaseCharacters = 0,
            SpecialCharacters = "!",
        };

        options.SetLengthRange(1, 64);

        var isValidBefore = options.IsValid(password);
        Assert.True(isValidBefore);

        options.SpecialCharacters = "?";

        var isValidAfter = options.IsValid(password);
        Assert.False(isValidAfter);
    }

    [Fact]
    public void IsValid_WhenPasswordContainsExcludedCharacter_ThenFalse()
    {
        const string password = "aB3!xY7#";

        var control = new PasswordGeneratorOptions().SetExactLength(8);
        var controlResult = control.IsValid(password);

        Assert.True(controlResult);

        var options = new PasswordGeneratorOptions().SetExactLength(8).SetExcludedCharacters("x");

        var result = options.IsValid(password);

        Assert.False(result);
    }

    [Fact]
    public void IsValid_WhenNothingExcluded_ThenSamePasswordIsTrue()
    {
        const string password = "aB3!xY7#";

        var options = new PasswordGeneratorOptions().SetExactLength(8);

        var result = options.IsValid(password);

        Assert.True(result);
    }

    [Fact]
    public void SetLengthRange_GivenMinLengthGreaterThanMaxLength_ThenThrowsArgumentOutOfRangeException()
    {
        var options = new PasswordGeneratorOptions();

        var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
            options.SetLengthRange(7, 5));

        Assert.Equal("minLength", exception.ParamName);
        Assert.Equal(7, exception.ActualValue);
        Assert.StartsWith("minLength cannot be greater than maxLength.", exception.Message);
        Assert.Equal(16, options.MinLength);
        Assert.Equal(64, options.MaxLength);
    }

    [Fact]
    public void CharacterSet_Valid()
    {
        var options = new PasswordGeneratorOptions
        {
            MinLowercaseCharacters = 0,
            MinUppercaseCharacters = 0,
            MinNumericCharacters = 0,
            MinSpecialCharacters = 0
        };

        Assert.Empty(options.CharacterSet);

        options.MinLowercaseCharacters = 1;
        Assert.Equal("abcdefghijklmnopqrstuvwxyz", options.CharacterSet);

        options.MinUppercaseCharacters = 1;
        Assert.Equal("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ", options.CharacterSet);

        options.MinNumericCharacters = 1;
        Assert.Equal("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789", options.CharacterSet);

        options.MinSpecialCharacters = 1;
        Assert.Equal("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!#$%&()*+,-./:;<=>?@[]^_`{|}~", options.CharacterSet);
    }

    [Fact]
    public void SpecialCharacters_Default_HasNoDuplicateCharacters()
    {
        var special = new PasswordGeneratorOptions().SpecialCharacters;

        var distinctCount = new HashSet<char>(special).Count;

        Assert.Equal(special.Length, distinctCount);
    }

    [Fact]
    public void ExcludedCharacters_Default_IsEmpty()
    {
        var options = new PasswordGeneratorOptions();

        Assert.Empty(options.ExcludedCharacters);
    }

    [Fact]
    public void CharacterSet_WhenAmbiguousCharactersExcluded_ThenOmitsThem()
    {
        var options = new PasswordGeneratorOptions()
            .SetExcludedCharacters(PasswordGeneratorOptions.AmbiguousCharacters);

        var ambiguous = options.CharacterSet.Intersect(PasswordGeneratorOptions.AmbiguousCharacters);

        Assert.Empty(ambiguous);
        Assert.Equal(85, options.CharacterSet.Length);
    }

    [Fact]
    public void Clone_CopiesExcludedCharacters()
    {
        const string excluded = "xyz";

        var options = new PasswordGeneratorOptions().SetExcludedCharacters(excluded);

        var clone = options.Clone();

        Assert.Equal(excluded, clone.ExcludedCharacters);
    }

    [Fact]
    public void Reset_ClearsExcludedCharacters()
    {
        var options = new PasswordGeneratorOptions().SetExcludedCharacters("xyz");

        options.Reset();

        Assert.Empty(options.ExcludedCharacters);
    }

    [Fact]
    public void MinimumCharacterCount_GivenEachMinimum_ThenSumsThem()
    {
        var options = new PasswordGeneratorOptions
        {
            MinLowercaseCharacters = 1,
            MinUppercaseCharacters = 2,
            MinNumericCharacters = 3,
            MinSpecialCharacters = 4,
        };

        var count = options.MinimumCharacterCount;

        Assert.Equal(10, count);
    }

    [Theory]
    [InlineData(2, "__", -1)]
    [InlineData(2, "___", 2)]
    [InlineData(2, "012345___", 8)]
    [InlineData(3, "012345aaa____", 12)]
    public void AreIdentical_Valid(int maxConsecutive, string password, int duplicateIndex)
    {
        var options = new PasswordGeneratorOptions
        {
            MaxConsecutiveIdenticalCharacters = maxConsecutive
        };

        Assert.True(duplicateIndex < password.Length);

        for (var i = 0; i < password.Length; ++i)
        {
            var result = options.AreIdentical(i, password);
            Assert.Equal(i == duplicateIndex, result);
        }
    }

    [Theory]
    [MemberData(nameof(IsValidTestData))]
    public void IsValid(PasswordGeneratorOptions options, string password, bool expected)
    {
        var result = options.IsValid(password);
        Assert.Equal(expected, result);
    }

    public static IEnumerable<object[]> IsValidTestData()
    {
        yield return new object[]
        {
            new PasswordGeneratorOptions(),
            string.Empty,
            false
        };

        yield return new object[]
        {
            new PasswordGeneratorOptions { MinLength = 1, MaxLength = 7 },
            new string('a', 8),
            false
        };

        yield return new object[]
        {
            new PasswordGeneratorOptions { MinLength = 1, MaxLength = 10 },
            "aB1%",
            true
        };

        yield return new object[]
        {
            new PasswordGeneratorOptions { MinLength = 1, MaxLength = 10, MinLowercaseCharacters = 0 },
            "B1%",
            true
        };

        yield return new object[]
        {
            new PasswordGeneratorOptions { MinLength = 1, MaxLength = 10, MinUppercaseCharacters = 0 },
            "a1%",
            true
        };

        yield return new object[]
        {
            new PasswordGeneratorOptions { MinLength = 1, MaxLength = 10, MinNumericCharacters = 0 },
            "aB%",
            true
        };

        yield return new object[]
        {
            new PasswordGeneratorOptions { MinLength = 1, MaxLength = 10, MinSpecialCharacters = 0 },
            "aB1",
            true
        };

        yield return new object[]
        {
            new PasswordGeneratorOptions { MinLength = 1, MaxLength = 10, SpecialCharacters = "^" },
            "aB1%",
            false
        };

        yield return new object[]
        {
            new PasswordGeneratorOptions { MinLength = 1, MaxLength = 10, SpecialCharacters = "^" },
            "aB1^",
            true
        };

        yield return new object[]
        {
            new PasswordGeneratorOptions
            {
                MinLength = 1,
                MaxLength = 10,
                MinUppercaseCharacters = 0,
                MinNumericCharacters = 0,
                MinSpecialCharacters = 0,
                MaxConsecutiveIdenticalCharacters = 2
            },
            "aa",
            true
        };

        yield return new object[]
        {
            new PasswordGeneratorOptions
            {
                MinLength = 1,
                MaxLength = 10,
                MinUppercaseCharacters = 0,
                MinNumericCharacters = 0,
                MinSpecialCharacters = 0,
                MaxConsecutiveIdenticalCharacters = 2
            },
            "aaa",
            false
        };
    }

    [Fact]
    public void EstimateEntropyBits_GivenDefaultOptions_ThenUsesDistinctCharacters()
    {
        var options = new PasswordGeneratorOptions();

        var bits = options.EstimateEntropyBits(16);
        var expected = 16 * Math.Log2(91);

        Assert.Equal(expected, bits, 10);
    }

    [Fact]
    public void EstimateEntropyBits_WhenAmbiguousDigitsExcluded_ThenCountsRemainingDigits()
    {
        var options = new PasswordGeneratorOptions
        {
            MinLowercaseCharacters = 0,
            MinUppercaseCharacters = 0,
            MinNumericCharacters = 1,
            MinSpecialCharacters = 0,
        };
        options.SetExcludedCharacters(PasswordGeneratorOptions.AmbiguousCharacters);

        var bits = options.EstimateEntropyBits(4);

        Assert.Equal(12.0, bits, 10);
    }

    [Fact]
    public void EstimateEntropyBits_WhenCharacterSetEmpty_ThenZero()
    {
        var options = new PasswordGeneratorOptions
        {
            MinLowercaseCharacters = 0,
            MinUppercaseCharacters = 0,
            MinNumericCharacters = 0,
            MinSpecialCharacters = 0,
        };

        var bits = options.EstimateEntropyBits(16);

        Assert.Equal(0.0, bits);
    }

    [Fact]
    public void EstimateEntropyBits_GivenNegativeLength_ThenThrows()
    {
        var options = new PasswordGeneratorOptions();

        Assert.Throws<ArgumentOutOfRangeException>(() => options.EstimateEntropyBits(-1));
    }

    [Fact]
    public void SetMaxEnumerations_GivenValue_ThenSetsAndReturnsSameInstance()
    {
        var options = new PasswordGeneratorOptions();

        var result = options.SetMaxEnumerations(7);

        Assert.Same(options, result);
        Assert.Equal(7, options.MaxEnumerations);
    }

    [Fact]
    public void SetMaxAttempts_GivenValue_ThenSetsAndReturnsSameInstance()
    {
        var options = new PasswordGeneratorOptions();

        var result = options.SetMaxAttempts(7);

        Assert.Same(options, result);
        Assert.Equal(7, options.MaxAttempts);
    }

    [Fact]
    public void SetMinLength_GivenValue_ThenSetsAndReturnsSameInstance()
    {
        var options = new PasswordGeneratorOptions();

        var result = options.SetMinLength(7);

        Assert.Same(options, result);
        Assert.Equal(7, options.MinLength);
        Assert.Equal(64, options.MaxLength);
    }

    [Fact]
    public void SetMaxLength_GivenValue_ThenSetsAndReturnsSameInstance()
    {
        var options = new PasswordGeneratorOptions();

        var result = options.SetMaxLength(70);

        Assert.Same(options, result);
        Assert.Equal(16, options.MinLength);
        Assert.Equal(70, options.MaxLength);
    }

    [Fact]
    public void SetMaxConsecutiveIdenticalCharacters_GivenValue_ThenSetsAndReturnsSameInstance()
    {
        var options = new PasswordGeneratorOptions();

        var result = options.SetMaxConsecutiveIdenticalCharacters(7);

        Assert.Same(options, result);
        Assert.Equal(7, options.MaxConsecutiveIdenticalCharacters);
    }

    [Fact]
    public void SetMinLowercaseCharacters_GivenValue_ThenSetsAndReturnsSameInstance()
    {
        var options = new PasswordGeneratorOptions();

        var result = options.SetMinLowercaseCharacters(7);

        Assert.Same(options, result);
        Assert.Equal(7, options.MinLowercaseCharacters);
    }

    [Fact]
    public void SetMinUppercaseCharacters_GivenValue_ThenSetsAndReturnsSameInstance()
    {
        var options = new PasswordGeneratorOptions();

        var result = options.SetMinUppercaseCharacters(7);

        Assert.Same(options, result);
        Assert.Equal(7, options.MinUppercaseCharacters);
    }

    [Fact]
    public void SetMinNumericCharacters_GivenValue_ThenSetsAndReturnsSameInstance()
    {
        var options = new PasswordGeneratorOptions();

        var result = options.SetMinNumericCharacters(7);

        Assert.Same(options, result);
        Assert.Equal(7, options.MinNumericCharacters);
    }

    [Fact]
    public void SetMinSpecialCharacters_GivenValue_ThenSetsAndReturnsSameInstance()
    {
        var options = new PasswordGeneratorOptions();

        var result = options.SetMinSpecialCharacters(7);

        Assert.Same(options, result);
        Assert.Equal(7, options.MinSpecialCharacters);
    }

    [Fact]
    public void SetSpecialCharacters_GivenValue_ThenSetsAndReturnsSameInstance()
    {
        var options = new PasswordGeneratorOptions();

        var result = options.SetSpecialCharacters("!?");

        Assert.Same(options, result);
        Assert.Equal("!?", options.SpecialCharacters);
    }
}
