// Copyright © NCode Group
// SPDX-License-Identifier: Apache-2.0

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace NCode.PasswordGenerator;

/// <summary>
/// Creates the options of the built-in profiles and of the profiles that are read from configuration sections.
/// </summary>
internal class DefaultPasswordProfileProvider(IOptions<PasswordProfileSources> sourcesAccessor) : IPasswordProfileProvider
{
    /// <summary>
    /// The key of a profile in configuration that names the profile it starts from.
    /// </summary>
    private const string BaseKey = "Base";

    /// <summary>
    /// Gets the keys that a profile in configuration can have, in the order that the error for an unknown key lists
    /// them.
    /// </summary>
    private static string[] Keys { get; } =
    [
        BaseKey,
        nameof(PasswordGeneratorOptions.MinLength),
        nameof(PasswordGeneratorOptions.MaxLength),
        nameof(PasswordGeneratorOptions.MinLowercaseCharacters),
        nameof(PasswordGeneratorOptions.MinUppercaseCharacters),
        nameof(PasswordGeneratorOptions.MinNumericCharacters),
        nameof(PasswordGeneratorOptions.MinSpecialCharacters),
        nameof(PasswordGeneratorOptions.SpecialCharacters),
        nameof(PasswordGeneratorOptions.ExcludedCharacters),
        nameof(PasswordGeneratorOptions.MaxConsecutiveIdenticalCharacters),
        nameof(PasswordGeneratorOptions.MaxAttempts),
        nameof(PasswordGeneratorOptions.MaxEnumerations),
    ];

    /// <summary>
    /// Gets the configuration sections whose children are the configured profiles.
    /// </summary>
    private PasswordProfileSources Sources { get; } = sourcesAccessor.Value;

    /// <inheritdoc />
    public IReadOnlyList<string> Names
    {
        get
        {
            var configured = Sources.Sections
                .SelectMany(section => section.GetChildren())
                .Select(child => child.Key)
                .Where(key => !PasswordProfiles.IsBuiltIn(key))
                .Distinct(StringComparer.OrdinalIgnoreCase);

            return [.. PasswordProfiles.Names, .. configured];
        }
    }

    /// <inheritdoc />
    public PasswordGeneratorOptions Create(string name)
    {
        ArgumentNullException.ThrowIfNull(name);

        if (PasswordProfiles.IsBuiltIn(name))
        {
            return PasswordProfiles.Create(name);
        }

        if (FindSection(Sources, name) is null)
        {
            var names = string.Join(", ", Names);
            throw new ArgumentException($"Unknown password profile '{name}'. The profiles are {names}.", nameof(name));
        }

        var build = new PasswordProfileBuild(Sources);
        var options = Build(build, name);
        if (options is null)
        {
            throw new OptionsValidationException(name, typeof(PasswordGeneratorOptions), build.Errors);
        }

        return options;
    }

    /// <summary>
    /// Gets every problem of the profiles that the configuration sections define, each once.
    /// </summary>
    /// <param name="sources">The configuration sections whose children are the profiles.</param>
    /// <returns>The problems, or an empty list when every profile is valid.</returns>
    internal static IReadOnlyList<string> GetErrors(PasswordProfileSources sources)
    {
        var build = new PasswordProfileBuild(sources);
        foreach (var section in sources.Sections)
        {
            foreach (var child in section.GetChildren())
            {
                if (PasswordProfiles.IsBuiltIn(child.Key))
                {
                    build.Errors.Add($"Profile '{child.Key}' has the name of a built-in profile. Give it another name.");
                    continue;
                }

                Build(build, child.Key);
            }
        }

        // A profile that is another's base is built again for itself, so the same problem can be found twice.
        return build.Errors.Distinct().ToList();
    }

    /// <summary>
    /// Finds the section of a configured profile in the last configuration section that defines it.
    /// </summary>
    /// <param name="sources">The configuration sections whose children are the profiles.</param>
    /// <param name="name">The name of the profile, in any case.</param>
    /// <returns>The section of the profile, or <see langword="null"/> when no configuration section defines it.</returns>
    private static IConfigurationSection? FindSection(PasswordProfileSources sources, string name)
    {
        for (var index = sources.Sections.Count - 1; index >= 0; index--)
        {
            var section = sources.Sections[index].GetSection(name);
            if (section.Exists())
            {
                return section;
            }
        }

        return null;
    }

    /// <summary>
    /// Builds the options of a configured profile: the options of its base, changed by its keys and validated.
    /// </summary>
    /// <param name="build">The state of the build, whose errors receive each problem found.</param>
    /// <param name="name">The name of the profile.</param>
    /// <returns>
    /// The options of the profile, or <see langword="null"/> when it has a problem, which the errors of
    /// <paramref name="build"/> then list.
    /// </returns>
    private static PasswordGeneratorOptions? Build(PasswordProfileBuild build, string name)
    {
        var section = FindSection(build.Sources, name);
        if (section is null)
        {
            return null;
        }

        if (section.Value is not null)
        {
            build.Errors.Add($"Profile '{name}' has the value '{section.Value}', but a profile is a section of keys.");
            return null;
        }

        if (build.IsInChain(name))
        {
            var chain = string.Join(" -> ", build.Chain);
            build.Errors.Add($"Profile '{name}' has a cycle of base profiles: {chain} -> {name}.");
            return null;
        }

        var options = CreateBase(build, name, section);
        if (options is null)
        {
            return null;
        }

        var count = build.Errors.Count;
        foreach (var key in section.GetChildren())
        {
            if (!TryApply(options, key, out var problem))
            {
                build.Errors.Add($"Profile '{name}' {problem}");
            }
        }

        if (build.Errors.Count > count)
        {
            return null;
        }

        foreach (var message in options.GetConfigurationErrors())
        {
            build.Errors.Add($"Profile '{name}': {message}");
        }

        return build.Errors.Count > count ? null : options;
    }

    /// <summary>
    /// Creates the options of a configured profile's base: a built-in profile, or another configured profile, built
    /// in turn.
    /// </summary>
    /// <param name="build">The state of the build, whose errors receive each problem found.</param>
    /// <param name="name">The name of the profile whose base is created.</param>
    /// <param name="section">The section of the profile, whose <c>Base</c> key names the base, <c>Default</c> when missing.</param>
    /// <returns>
    /// The options of the base, or <see langword="null"/> when it has a problem, which the errors of
    /// <paramref name="build"/> then list.
    /// </returns>
    private static PasswordGeneratorOptions? CreateBase(PasswordProfileBuild build, string name, IConfigurationSection section)
    {
        var baseName = section[BaseKey] ?? PasswordProfiles.Default;
        if (PasswordProfiles.IsBuiltIn(baseName))
        {
            return PasswordProfiles.Create(baseName);
        }

        if (FindSection(build.Sources, baseName) is null)
        {
            build.Errors.Add($"Profile '{name}' has the base profile '{baseName}', which doesn't exist.");
            return null;
        }

        build.Chain.Add(name);
        var options = Build(build, baseName);
        build.Chain.RemoveAt(build.Chain.Count - 1);
        return options;
    }

    /// <summary>
    /// Applies one key of a configured profile to its options.
    /// </summary>
    /// <param name="options">The options that the key changes.</param>
    /// <param name="key">The key and its value.</param>
    /// <param name="problem">
    /// The problem when the key can't be applied, worded to follow the name of the profile in a message; otherwise
    /// <see langword="null"/>.
    /// </param>
    /// <returns><see langword="true"/> when the key is applied or is <c>Base</c>; otherwise <see langword="false"/>.</returns>
    private static bool TryApply(PasswordGeneratorOptions options, IConfigurationSection key, [NotNullWhen(false)] out string? problem)
    {
        problem = null;
        if (string.Equals(key.Key, BaseKey, StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        var property = FindKey(key.Key);
        if (property is null)
        {
            var keys = string.Join(", ", Keys);
            problem = $"has the unknown key '{key.Key}'. The keys are {keys}.";
            return false;
        }

        var value = key.Value;
        if (value is null)
        {
            problem = $"has no value for '{key.Key}'.";
            return false;
        }

        if (property == nameof(PasswordGeneratorOptions.SpecialCharacters))
        {
            options.SpecialCharacters = value;
            return true;
        }

        if (property == nameof(PasswordGeneratorOptions.ExcludedCharacters))
        {
            options.ExcludedCharacters = value;
            return true;
        }

        if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number))
        {
            problem = $"has the value '{value}' for '{key.Key}', which isn't a whole number.";
            return false;
        }

        SetNumber(options, property, number);
        return true;
    }

    /// <summary>
    /// Finds the key of a configured profile as <see cref="Keys"/> writes it.
    /// </summary>
    /// <param name="key">The key, in any case.</param>
    /// <returns>The key as <see cref="Keys"/> writes it, or <see langword="null"/> when it isn't a key of a profile.</returns>
    private static string? FindKey(string key)
    {
        foreach (var known in Keys)
        {
            if (string.Equals(known, key, StringComparison.OrdinalIgnoreCase))
            {
                return known;
            }
        }

        return null;
    }

    /// <summary>
    /// Sets the whole-number option that a key of a configured profile names.
    /// </summary>
    /// <param name="options">The options to change.</param>
    /// <param name="property">The key as <see cref="Keys"/> writes it.</param>
    /// <param name="number">The value of the option.</param>
    private static void SetNumber(PasswordGeneratorOptions options, string property, int number)
    {
        switch (property)
        {
            case nameof(PasswordGeneratorOptions.MinLength):
                options.MinLength = number;
                break;
            case nameof(PasswordGeneratorOptions.MaxLength):
                options.MaxLength = number;
                break;
            case nameof(PasswordGeneratorOptions.MinLowercaseCharacters):
                options.MinLowercaseCharacters = number;
                break;
            case nameof(PasswordGeneratorOptions.MinUppercaseCharacters):
                options.MinUppercaseCharacters = number;
                break;
            case nameof(PasswordGeneratorOptions.MinNumericCharacters):
                options.MinNumericCharacters = number;
                break;
            case nameof(PasswordGeneratorOptions.MinSpecialCharacters):
                options.MinSpecialCharacters = number;
                break;
            case nameof(PasswordGeneratorOptions.MaxConsecutiveIdenticalCharacters):
                options.MaxConsecutiveIdenticalCharacters = number;
                break;
            case nameof(PasswordGeneratorOptions.MaxAttempts):
                options.MaxAttempts = number;
                break;
            case nameof(PasswordGeneratorOptions.MaxEnumerations):
                options.MaxEnumerations = number;
                break;
        }
    }
}
