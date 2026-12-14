// Copyright © NCode Group
// SPDX-License-Identifier: Apache-2.0

using FsCheck;
using FsCheck.Fluent;
using FsCheck.Xunit;

namespace NCode.PasswordGenerator.Tests;

public class PasswordGeneratorPropertyTests
{
    // Pins the generated rule sets, so every run checks the same cases; the passwords themselves stay random.
    private const string ReplaySeed = "20261213,20261213";

    private static string[] ExcludableCharacters { get; } = ["0", "O", "1", "I", "l", "|", "a", "Z", "5", "-"];

    private sealed record Rules(
        int MinLength,
        int MaxLength,
        int MinSpecial,
        int MinNumeric,
        int MinLowercase,
        int MinUppercase,
        int MaxConsecutive,
        string Excluded)
    {
        public PasswordGeneratorOptions ToOptions() =>
            new PasswordGeneratorOptions
            {
                MinSpecialCharacters = MinSpecial,
                MinNumericCharacters = MinNumeric,
                MinLowercaseCharacters = MinLowercase,
                MinUppercaseCharacters = MinUppercase,
                MaxConsecutiveIdenticalCharacters = MaxConsecutive,
                ExcludedCharacters = Excluded,
            }.SetLengthRange(MinLength, MaxLength);
    }

    // Every rule set is one the library accepts: the minimum counts add up to at most MaxLength, and the excluded
    // characters leave every character class a large enough pool.
    private static Arbitrary<Rules> RulesArbitrary { get; } = Arb.From(
        from minSpecial in Gen.Choose(0, 3)
        from minNumeric in Gen.Choose(0, 3)
        from minLowercase in Gen.Choose(0, 3)
        from minUppercase in Gen.Choose(0, 3)
        let minimumCount = minSpecial + minNumeric + minLowercase + minUppercase
        where minimumCount > 0
        from minLength in Gen.Choose(1, 24)
        let lowestMaxLength = Math.Max(minLength, minimumCount)
        from maxLength in Gen.Choose(lowestMaxLength, 32)
        from maxConsecutive in Gen.Choose(1, 4)
        from excluded in Gen.SubListOf(ExcludableCharacters)
        let excludedCharacters = string.Concat(excluded)
        select new Rules(
            minLength,
            maxLength,
            minSpecial,
            minNumeric,
            minLowercase,
            minUppercase,
            maxConsecutive,
            excludedCharacters));

    #region Generate Tests

    [Property(Replay = ReplaySeed)]
    public Property Generate_GivenAnyValidRules_ReturnsPasswordInRange() =>
        Prop.ForAll(RulesArbitrary, rules =>
        {
            var options = rules.ToOptions();

            var password = new PasswordGenerator().Generate(options);

            return password.Length >= rules.MinLength && password.Length <= rules.MaxLength;
        });

    [Property(Replay = ReplaySeed)]
    public Property Generate_GivenAnyValidRules_ReturnsValidPassword() =>
        Prop.ForAll(RulesArbitrary, rules =>
        {
            var options = rules.ToOptions();

            var password = new PasswordGenerator().Generate(options);

            return options.IsValid(password);
        });

    [Property(Replay = ReplaySeed)]
    public Property Generate_GivenExcludedCharacters_NeverReturnsOne() =>
        Prop.ForAll(RulesArbitrary, rules =>
        {
            var options = rules.ToOptions();

            var password = new PasswordGenerator().Generate(options);

            return password.AsSpan().IndexOfAny(rules.Excluded) < 0;
        });

    [Property(Replay = ReplaySeed)]
    public Property Generate_GivenMaxConsecutiveIdenticalCharacters_NeverRepeatsMore() =>
        Prop.ForAll(RulesArbitrary, rules =>
        {
            var options = rules.ToOptions();

            var password = new PasswordGenerator().Generate(options);

            var longestRun = 1;
            var run = 1;
            for (var i = 1; i < password.Length; ++i)
            {
                run = password[i] == password[i - 1] ? run + 1 : 1;
                longestRun = Math.Max(longestRun, run);
            }

            return longestRun <= rules.MaxConsecutive;
        });

    [Property(Replay = ReplaySeed)]
    public Property Generate_GivenMinimumCounts_ReturnsAtLeastThatManyOfEachClass() =>
        Prop.ForAll(RulesArbitrary, rules =>
        {
            var options = rules.ToOptions();

            var password = new PasswordGenerator().Generate(options);

            var specialCount = password.Count(options.SpecialCharacters.Contains);
            var numericCount = password.Count(char.IsAsciiDigit);
            var lowercaseCount = password.Count(char.IsAsciiLetterLower);
            var uppercaseCount = password.Count(char.IsAsciiLetterUpper);

            var special = Prop.Label(specialCount >= rules.MinSpecial, "special");
            var numeric = Prop.Label(numericCount >= rules.MinNumeric, "numeric");
            var lowercase = Prop.Label(lowercaseCount >= rules.MinLowercase, "lowercase");
            var uppercase = Prop.Label(uppercaseCount >= rules.MinUppercase, "uppercase");

            var specialAndNumeric = Prop.And(special, numeric);
            var lowercaseAndUppercase = Prop.And(lowercase, uppercase);

            return Prop.And(specialAndNumeric, lowercaseAndUppercase);
        });

    #endregion
}
