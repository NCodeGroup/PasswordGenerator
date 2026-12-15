// Copyright © NCode Group
// SPDX-License-Identifier: Apache-2.0

namespace NCode.PasswordGenerator;

/// <summary>
/// Holds the state of one build of configured profiles: the sections that define them, the profiles whose bases are
/// being built and the problems found.
/// </summary>
/// <param name="sources">The configuration sections whose children are the profiles.</param>
internal sealed class PasswordProfileBuild(PasswordProfileSources sources)
{
    /// <summary>
    /// Gets the configuration sections whose children are the profiles.
    /// </summary>
    public PasswordProfileSources Sources { get; } = sources;

    /// <summary>
    /// Gets the names of the profiles whose bases are being built, outermost first, which shows a cycle of bases.
    /// </summary>
    public List<string> Chain { get; } = [];

    /// <summary>
    /// Gets the problems found, in the order they were found.
    /// </summary>
    public List<string> Errors { get; } = [];

    /// <summary>
    /// Determines whether a profile's base is being built, which shows that the profile is in a cycle of bases.
    /// </summary>
    /// <param name="name">The name of the profile, in any case.</param>
    /// <returns><see langword="true"/> when <see cref="Chain"/> holds <paramref name="name"/>; otherwise <see langword="false"/>.</returns>
    public bool IsInChain(string name)
    {
        foreach (var link in Chain)
        {
            if (string.Equals(link, name, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }
}
