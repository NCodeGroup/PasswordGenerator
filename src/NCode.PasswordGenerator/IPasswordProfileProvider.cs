// Copyright © NCode Group
// SPDX-License-Identifier: Apache-2.0

using Microsoft.Extensions.Options;

namespace NCode.PasswordGenerator;

/// <summary>
/// Creates the <see cref="PasswordGeneratorOptions"/> of a password profile by name. The profiles are the built-in
/// profiles of <see cref="PasswordProfiles"/> and the profiles that were added from configuration.
/// </summary>
/// <seealso href="/guides/use-a-profile/"/>
public interface IPasswordProfileProvider
{
    /// <summary>
    /// Gets the names of the profiles: the built-in profiles, then the configured profiles.
    /// </summary>
    IReadOnlyList<string> Names { get; }

    /// <summary>
    /// Creates the <see cref="PasswordGeneratorOptions"/> of a profile.
    /// </summary>
    /// <param name="name">The name of the profile, in any case.</param>
    /// <returns>A new <see cref="PasswordGeneratorOptions"/> that holds the values of the profile.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="name"/> isn't the name of a profile.</exception>
    /// <exception cref="OptionsValidationException">The configured profile isn't valid.</exception>
    PasswordGeneratorOptions Create(string name);
}
