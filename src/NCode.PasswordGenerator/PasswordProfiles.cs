// Copyright © NCode Group
// SPDX-License-Identifier: Apache-2.0

namespace NCode.PasswordGenerator;

/// <summary>
/// Provides the built-in password profiles: named sets of <see cref="PasswordGeneratorOptions"/> values that follow
/// OWASP ASVS 5.0, NIST SP 800-63B-4 and PCI DSS 4.0.
/// </summary>
/// <seealso href="/reference/profiles/"/>
public static class PasswordProfiles
{
    /// <summary>
    /// The name of the profile that holds the default <see cref="PasswordGeneratorOptions"/> values.
    /// </summary>
    public const string Default = "Default";

    /// <summary>
    /// The name of the profile that follows OWASP ASVS 5.0: 15 to 64 characters, with OWASP's 33 special characters.
    /// </summary>
    public const string Owasp = "Owasp";

    /// <summary>
    /// The name of the profile that follows NIST SP 800-63B-4: 15 to 64 characters.
    /// </summary>
    public const string Nist = "Nist";

    /// <summary>
    /// The name of the profile that follows PCI DSS 4.0: 12 to 64 characters, with no special characters required.
    /// </summary>
    public const string PciDss = "PciDss";

    /// <summary>
    /// The special characters of OWASP's list, the space included, which the <see cref="Owasp"/> profile uses.
    /// </summary>
    private const string OwaspSpecialCharacters = " !\"#$%&'()*+,-./:;<=>?@[\\]^_`{|}~";

    /// <summary>
    /// Gets the names of the built-in profiles.
    /// </summary>
    public static IReadOnlyList<string> Names { get; } = [Default, Owasp, Nist, PciDss];

    /// <summary>
    /// Determines whether a name is the name of a built-in profile, in any case.
    /// </summary>
    /// <param name="name">The name to look up.</param>
    /// <returns>
    /// <see langword="true"/> when <paramref name="name"/> names a built-in profile; otherwise <see langword="false"/>.
    /// </returns>
    internal static bool IsBuiltIn(string name)
    {
        for (var index = 0; index < Names.Count; index++)
        {
            if (string.Equals(Names[index], name, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Creates the <see cref="PasswordGeneratorOptions"/> of a built-in profile.
    /// </summary>
    /// <param name="name">The name of the built-in profile, in any case.</param>
    /// <returns>A new <see cref="PasswordGeneratorOptions"/> that holds the values of the profile.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="name"/> isn't the name of a built-in profile.</exception>
    public static PasswordGeneratorOptions Create(string name)
    {
        ArgumentNullException.ThrowIfNull(name);

        if (string.Equals(name, Default, StringComparison.OrdinalIgnoreCase))
        {
            return new PasswordGeneratorOptions();
        }

        if (string.Equals(name, Owasp, StringComparison.OrdinalIgnoreCase))
        {
            return new PasswordGeneratorOptions()
                .SetLengthRange(15, 64)
                .SetSpecialCharacters(OwaspSpecialCharacters);
        }

        if (string.Equals(name, Nist, StringComparison.OrdinalIgnoreCase))
        {
            return new PasswordGeneratorOptions()
                .SetLengthRange(15, 64);
        }

        if (string.Equals(name, PciDss, StringComparison.OrdinalIgnoreCase))
        {
            return new PasswordGeneratorOptions()
                .SetLengthRange(12, 64)
                .SetMinSpecialCharacters(0);
        }

        var names = string.Join(", ", Names);
        throw new ArgumentException($"Unknown password profile '{name}'. The built-in profiles are {names}.", nameof(name));
    }
}
