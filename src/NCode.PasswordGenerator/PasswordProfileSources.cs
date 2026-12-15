// Copyright © NCode Group
// SPDX-License-Identifier: Apache-2.0

using Microsoft.Extensions.Configuration;

namespace NCode.PasswordGenerator;

/// <summary>
/// Holds the configuration sections whose children are password profiles.
/// </summary>
internal sealed class PasswordProfileSources
{
    /// <summary>
    /// Gets the configuration sections whose children are password profiles, in the order they were added.
    /// </summary>
    public List<IConfiguration> Sections { get; } = [];
}
