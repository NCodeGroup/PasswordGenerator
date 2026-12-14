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
    public Property Generate_GivenAnyValidRules_ReturnsPasswordInRangeThatIsValid() =>
        Prop.ForAll(RulesArbitrary, rules =>
        {
            var options = rules.ToOptions();

            var password = new PasswordGenerator().Generate(options);

            return password.Length >= rules.MinLength &&
                   password.Length <= rules.MaxLength &&
                   options.IsValid(password);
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

            return password.Count(options.SpecialCharacters.Contains) >= rules.MinSpecial &&
                   password.Count(char.IsAsciiDigit) >= rules.MinNumeric &&
                   password.Count(char.IsAsciiLetterLower) >= rules.MinLowercase &&
                   password.Count(char.IsAsciiLetterUpper) >= rules.MinUppercase;
        });

    #endregion
}
