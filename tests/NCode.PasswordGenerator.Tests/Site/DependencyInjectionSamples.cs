// Copyright © NCode Group
// SPDX-License-Identifier: Apache-2.0

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace NCode.PasswordGenerator.Tests.Site;

public class DependencyInjectionSamples
{
    [Fact]
    public void AddPasswordGenerator_WithCallback_ResolvesAServiceThatGeneratesWithThoseOptions()
    {
        // begin-snippet: AddPasswordGenerator
        var services = new ServiceCollection();
        services.AddPasswordGenerator(options => options
            .SetLengthRange(20, 32)
            .SetMinSpecialCharacters(2)
            .SetExcludedCharacters(PasswordGeneratorOptions.AmbiguousCharacters));
        services.AddSingleton<AccountService>();

        using var provider = services.BuildServiceProvider();
        var accountService = provider.GetRequiredService<AccountService>();

        string password = accountService.CreateTemporaryPassword();
        // end-snippet

        Assert.InRange(password.Length, 20, 32);
    }

    [Fact]
    public void AddPasswordGenerator_WithAnIPasswordGeneratorRegisteredEarlier_KeepsIt()
    {
        // begin-snippet: KeepYourOwnRegistration
        var services = new ServiceCollection();
        services.AddSingleton<IPasswordGenerator>(PasswordGenerator.Default);
        services.AddPasswordGenerator();
        // end-snippet

        using var provider = services.BuildServiceProvider();
        var generator = provider.GetRequiredService<IPasswordGenerator>();

        Assert.Same(PasswordGenerator.Default, generator);
    }

    [Fact]
    public void AddPasswordGenerator_WithOptionsThatCannotGenerate_ThrowsOnFirstUseAndListsEveryFailure()
    {
        // begin-snippet: ValidationFailures
        var services = new ServiceCollection();
        services.AddPasswordGenerator(options => options.SetMinLength(0).SetMaxLength(2));
        using var provider = services.BuildServiceProvider();

        IEnumerable<string> failures = [];
        try
        {
            _ = provider.GetRequiredService<IPasswordGenerator>();
        }
        catch (OptionsValidationException exception)
        {
            failures = exception.Failures;
        }
        // end-snippet

        Assert.Equal(
            [
                "MinLength must be at least 1, but is 0.",
                "The minimum character counts add up to 4, more than MaxLength (2).",
            ],
            failures);
    }

    [Fact]
    public void Configure_WithAConfigurationSection_BindsTheOptions()
    {
        // begin-snippet: BindFromConfiguration
        var configuration = new ConfigurationBuilder()
            .AddJsonFile("Site/appsettings.json")
            .Build();

        var services = new ServiceCollection();
        services.AddPasswordGenerator();
        services.Configure<PasswordGeneratorOptions>(configuration.GetSection("PasswordGenerator"));
        // end-snippet

        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptions<PasswordGeneratorOptions>>().Value;

        Assert.Equal(20, options.MinLength);
        Assert.Equal(32, options.MaxLength);
        Assert.Equal(2, options.MinSpecialCharacters);
        Assert.Equal(PasswordGeneratorOptions.AmbiguousCharacters, options.ExcludedCharacters);
    }
}
