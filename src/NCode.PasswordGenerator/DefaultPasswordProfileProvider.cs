// Copyright © NCode Group
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace NCode.PasswordGenerator;

/// <summary>
/// Creates the options of the built-in profiles and of the profiles that are read from configuration sections.
/// </summary>
internal class DefaultPasswordProfileProvider(IOptions<PasswordProfileSources> sourcesAccessor) : IPasswordProfileProvider
{
    private static string[] Keys { get; } =
    [
        "Base",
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

    private PasswordProfileSources Sources { get; } = sourcesAccessor.Value;

    /// <inheritdoc />
    public IReadOnlyList<string> Names
    {
        get
        {
            var configured = Sources.Sections
                .SelectMany(section => section.GetChildren())
                .Select(child => child.Key)
                .Where(key => !PasswordProfiles.Names.Contains(key, StringComparer.OrdinalIgnoreCase))
                .Distinct(StringComparer.OrdinalIgnoreCase);

            return [.. PasswordProfiles.Names, .. configured];
        }
    }

    /// <inheritdoc />
    public PasswordGeneratorOptions Create(string name)
    {
        ArgumentNullException.ThrowIfNull(name);

        if (PasswordProfiles.Names.Contains(name, StringComparer.OrdinalIgnoreCase))
        {
            return PasswordProfiles.Create(name);
        }

        if (FindSection(name) is null)
        {
            var names = string.Join(", ", Names);
            throw new ArgumentException($"Unknown password profile '{name}'. The profiles are {names}.", nameof(name));
        }

        var errors = new List<string>();
        var options = Build(name, [], errors);
        if (options is null || errors.Count > 0)
        {
            throw new OptionsValidationException(name, typeof(PasswordGeneratorOptions), errors);
        }

        return options;
    }

    internal IReadOnlyList<string> GetErrors()
    {
        var errors = new List<string>();
        foreach (var section in Sources.Sections)
        {
            foreach (var child in section.GetChildren())
            {
                if (PasswordProfiles.Names.Contains(child.Key, StringComparer.OrdinalIgnoreCase))
                {
                    errors.Add($"Profile '{child.Key}' has the name of a built-in profile. Give it another name.");
                    continue;
                }

                Build(child.Key, [], errors);
            }
        }

        // A profile that is another's base is built again for itself, so the same problem can be found twice.
        return errors.Distinct().ToList();
    }

    private IConfigurationSection? FindSection(string name)
    {
        for (var index = Sources.Sections.Count - 1; index >= 0; index--)
        {
            var section = Sources.Sections[index].GetSection(name);
            if (section.Exists())
            {
                return section;
            }
        }

        return null;
    }

    private PasswordGeneratorOptions? Build(string name, List<string> chain, List<string> errors)
    {
        var section = FindSection(name);
        if (section is null)
        {
            return null;
        }

        if (section.Value is not null)
        {
            errors.Add($"Profile '{name}' has the value '{section.Value}', but a profile is a section of keys.");
            return null;
        }

        if (chain.Contains(name, StringComparer.OrdinalIgnoreCase))
        {
            var cycle = string.Join(" -> ", [.. chain, name]);
            errors.Add($"Profile '{name}' has a cycle of base profiles: {cycle}.");
            return null;
        }

        var baseName = section["Base"] ?? PasswordProfiles.Default;
        PasswordGeneratorOptions? options;
        if (PasswordProfiles.Names.Contains(baseName, StringComparer.OrdinalIgnoreCase))
        {
            options = PasswordProfiles.Create(baseName);
        }
        else if (FindSection(baseName) is null)
        {
            errors.Add($"Profile '{name}' has the base profile '{baseName}', which doesn't exist.");
            return null;
        }
        else
        {
            options = Build(baseName, [.. chain, name], errors);
            if (options is null)
            {
                return null;
            }
        }

        var count = errors.Count;
        foreach (var child in section.GetChildren())
        {
            Apply(name, options, child, errors);
        }

        if (errors.Count > count)
        {
            return null;
        }

        foreach (var message in options.GetConfigurationErrors())
        {
            errors.Add($"Profile '{name}': {message}");
        }

        return errors.Count > count ? null : options;
    }

    private static void Apply(string name, PasswordGeneratorOptions options, IConfigurationSection key, List<string> errors)
    {
        if (string.Equals(key.Key, "Base", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var property = Keys.FirstOrDefault(known => string.Equals(known, key.Key, StringComparison.OrdinalIgnoreCase));
        if (property is null)
        {
            var keys = string.Join(", ", Keys);
            errors.Add($"Profile '{name}' has the unknown key '{key.Key}'. The keys are {keys}.");
            return;
        }

        var value = key.Value;
        if (value is null)
        {
            errors.Add($"Profile '{name}' has no value for '{key.Key}'.");
            return;
        }

        if (property == nameof(PasswordGeneratorOptions.SpecialCharacters))
        {
            options.SpecialCharacters = value;
            return;
        }

        if (property == nameof(PasswordGeneratorOptions.ExcludedCharacters))
        {
            options.ExcludedCharacters = value;
            return;
        }

        if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number))
        {
            errors.Add($"Profile '{name}' has the value '{value}' for '{key.Key}', which isn't a whole number.");
            return;
        }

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
