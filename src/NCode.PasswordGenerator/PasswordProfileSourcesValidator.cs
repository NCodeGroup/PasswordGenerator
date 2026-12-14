// Copyright © NCode Group
// SPDX-License-Identifier: Apache-2.0

using Microsoft.Extensions.Options;

namespace NCode.PasswordGenerator;

/// <summary>
/// Validates the profiles that are read from configuration sections and reports every problem that they have.
/// </summary>
internal class PasswordProfileSourcesValidator : IValidateOptions<PasswordProfileSources>
{
    /// <inheritdoc />
    public ValidateOptionsResult Validate(string? name, PasswordProfileSources options)
    {
        var accessor = Options.Create(options);
        var provider = new DefaultPasswordProfileProvider(accessor);
        var errors = provider.GetErrors();
        return errors.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(errors);
    }
}
