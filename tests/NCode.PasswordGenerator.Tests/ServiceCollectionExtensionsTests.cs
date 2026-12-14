// Copyright © NCode Group
// SPDX-License-Identifier: Apache-2.0

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace NCode.PasswordGenerator.Tests;

public class ServiceCollectionExtensionsTests : BaseTests
{
    private const string MaxAttemptsMessage = "MaxAttempts must be at least 1, but is 0.";

    private static ServiceProvider BuildBoundProvider(string minLength, string maxLength)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection([new("MinLength", minLength), new("MaxLength", maxLength)])
            .Build();
        var services = new ServiceCollection().AddPasswordGenerator();
        services.Configure<PasswordGeneratorOptions>(configuration);
        return services.BuildServiceProvider();
    }

    #region AddPasswordGenerator Tests

    [Fact]
    public async Task AddPasswordGenerator_GivenConfiguredOptions_ThenGeneratorUsesThem()
    {
        await using var provider = new ServiceCollection()
            .AddPasswordGenerator(options => options.SetExactLength(20))
            .BuildServiceProvider();
        var generator = provider.GetRequiredService<IPasswordGenerator>();

        var password = generator.Generate();

        Assert.Equal(20, password.Length);
    }

    [Fact]
    public async Task AddPasswordGenerator_GivenDefaultOptions_ThenStartupValidationSucceeds()
    {
        await using var provider = new ServiceCollection()
            .AddPasswordGenerator()
            .BuildServiceProvider();
        var startupValidator = provider.GetRequiredService<IAsyncStartupValidator>();

        var exception = await Record.ExceptionAsync(() => startupValidator.ValidateAsync(CancellationToken.None));

        Assert.Null(exception);
    }

    [Fact]
    public async Task AddPasswordGenerator_WhenOptionsInvalid_ThenStartupValidationThrows()
    {
        await using var provider = new ServiceCollection()
            .AddPasswordGenerator(options => options.MaxAttempts = 0)
            .BuildServiceProvider();
        var startupValidator = provider.GetRequiredService<IAsyncStartupValidator>();

        var exception = await Assert.ThrowsAsync<OptionsValidationException>(
            () => startupValidator.ValidateAsync(CancellationToken.None));

        Assert.Contains(MaxAttemptsMessage, exception.Failures);
    }

    [Fact]
    public async Task AddPasswordGenerator_WhenOptionsInvalid_ThenReadingOptionsThrows()
    {
        await using var provider = new ServiceCollection()
            .AddPasswordGenerator(options => options.MaxAttempts = 0)
            .BuildServiceProvider();
        var accessor = provider.GetRequiredService<IOptions<PasswordGeneratorOptions>>();

        var exception = Assert.Throws<OptionsValidationException>(() => accessor.Value);

        Assert.Contains(MaxAttemptsMessage, exception.Failures);
    }

    [Fact]
    public async Task AddPasswordGenerator_CalledTwice_ThenRegistersValidatorOnce()
    {
        await using var provider = new ServiceCollection()
            .AddPasswordGenerator()
            .AddPasswordGenerator()
            .BuildServiceProvider();

        var validators = provider.GetServices<IValidateOptions<PasswordGeneratorOptions>>();
        Assert.Single(validators);
    }

    [Fact]
    public async Task AddPasswordGenerator_WhenBoundMinLengthAboveDefaultMaxLength_ThenUsesBoundRange()
    {
        await using var provider = BuildBoundProvider("80", "100");
        var accessor = provider.GetRequiredService<IOptions<PasswordGeneratorOptions>>();

        var options = accessor.Value;

        Assert.Equal(80, options.MinLength);
        Assert.Equal(100, options.MaxLength);
    }

    [Fact]
    public async Task AddPasswordGenerator_WhenBoundMinLengthAboveBoundMaxLength_ThenStartupValidationThrows()
    {
        const string expected = "MinLength is 80, more than MaxLength (70).";
        await using var provider = BuildBoundProvider("80", "70");
        var startupValidator = provider.GetRequiredService<IAsyncStartupValidator>();

        var exception = await Assert.ThrowsAsync<OptionsValidationException>(
            () => startupValidator.ValidateAsync(CancellationToken.None));

        Assert.Contains(expected, exception.Failures);
    }

    [Fact]
    public async Task AddPasswordGenerator_GivenAProfileAndACallback_ThenTheCallbackChangesTheProfile()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection([new("Profiles:Admin:MinLength", "24"), new("Profiles:Admin:SpecialCharacters", "!?")])
            .Build();
        var section = configuration.GetSection("Profiles");
        var services = new ServiceCollection().AddPasswordGenerator("Admin", options => options.SetExactLength(20));
        services.AddPasswordProfiles(section);
        await using var provider = services.BuildServiceProvider();
        var accessor = provider.GetRequiredService<IOptions<PasswordGeneratorOptions>>();

        var options = accessor.Value;

        Assert.Equal(20, options.MinLength);
        Assert.Equal(20, options.MaxLength);
        Assert.Equal("!?", options.SpecialCharacters);
    }

    [Fact]
    public async Task AddPasswordGenerator_GivenAProfileAndConfigureAfterwards_ThenConfigureChangesTheProfile()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection([new("Profiles:Admin:MinLength", "24"), new("Profiles:Admin:SpecialCharacters", "!?")])
            .Build();
        var section = configuration.GetSection("Profiles");
        var services = new ServiceCollection().AddPasswordGenerator("Admin");
        services.AddPasswordProfiles(section);
        services.Configure<PasswordGeneratorOptions>(options => options.MinLength = 30);
        await using var provider = services.BuildServiceProvider();
        var accessor = provider.GetRequiredService<IOptions<PasswordGeneratorOptions>>();

        var options = accessor.Value;

        Assert.Equal(30, options.MinLength);
        Assert.Equal("!?", options.SpecialCharacters);
    }

    [Fact]
    public async Task AddPasswordGenerator_GivenAProfileThatTheConfigurationDefines_ThenGeneratorUsesIt()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection([new("Profiles:Admin:Base", "Owasp"), new("Profiles:Admin:MinLength", "40")])
            .Build();
        var section = configuration.GetSection("Profiles");
        var services = new ServiceCollection().AddPasswordGenerator("Admin");
        services.AddPasswordProfiles(section);
        await using var provider = services.BuildServiceProvider();
        var generator = provider.GetRequiredService<IPasswordGenerator>();

        var password = generator.Generate();

        Assert.InRange(password.Length, 40, 64);
    }

    [Fact]
    public async Task AddPasswordGenerator_GivenAnUnknownProfile_ThenReadingOptionsThrows()
    {
        await using var provider = new ServiceCollection()
            .AddPasswordGenerator("Strict")
            .BuildServiceProvider();
        var accessor = provider.GetRequiredService<IOptions<PasswordGeneratorOptions>>();

        var exception = Assert.Throws<ArgumentException>(() => accessor.Value);

        Assert.Equal("name", exception.ParamName);
        Assert.StartsWith("Unknown password profile 'Strict'.", exception.Message);
    }

    [Fact]
    public void AddPasswordGenerator_GivenANullProfile_ThenThrows()
    {
        var services = new ServiceCollection();

        var exception = Assert.Throws<ArgumentNullException>(() => services.AddPasswordGenerator(null!, _ => { }));

        Assert.Equal("profile", exception.ParamName);
    }

    #endregion

    #region AddPasswordProfiles Tests

    [Fact]
    public async Task AddPasswordProfiles_WhenAProfileIsInvalid_ThenStartupValidationThrows()
    {
        const string expected = "Profile 'Admin' has the base profile 'Missing', which doesn't exist.";
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection([new("Profiles:Admin:Base", "Missing")])
            .Build();
        var section = configuration.GetSection("Profiles");
        await using var provider = new ServiceCollection()
            .AddPasswordProfiles(section)
            .BuildServiceProvider();
        var startupValidator = provider.GetRequiredService<IAsyncStartupValidator>();

        var exception = await Assert.ThrowsAsync<OptionsValidationException>(
            () => startupValidator.ValidateAsync(CancellationToken.None));

        Assert.Equal([expected], exception.Failures);
    }

    [Fact]
    public async Task AddPasswordProfiles_WhenAProfileIsInvalid_ThenResolvingTheProviderThrows()
    {
        const string expected = "Profile 'Admin' has no value for 'MinLength'.";
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection([new("Profiles:Admin:MinLength", null)])
            .Build();
        var section = configuration.GetSection("Profiles");
        await using var provider = new ServiceCollection()
            .AddPasswordProfiles(section)
            .BuildServiceProvider();

        var exception = Assert.Throws<OptionsValidationException>(() => provider.GetRequiredService<IPasswordProfileProvider>());

        Assert.Equal([expected], exception.Failures);
    }

    [Fact]
    public async Task AddPasswordProfiles_WhenTheProfilesAreValid_ThenStartupValidationSucceeds()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection([new("Profiles:Admin:MinLength", "24")])
            .Build();
        var section = configuration.GetSection("Profiles");
        await using var provider = new ServiceCollection()
            .AddPasswordProfiles(section)
            .BuildServiceProvider();
        var startupValidator = provider.GetRequiredService<IAsyncStartupValidator>();

        var exception = await Record.ExceptionAsync(() => startupValidator.ValidateAsync(CancellationToken.None));

        Assert.Null(exception);
    }

    [Fact]
    public void AddPasswordProfiles_GivenANullSection_ThenThrows()
    {
        var services = new ServiceCollection();

        var exception = Assert.Throws<ArgumentNullException>(() => services.AddPasswordProfiles(null!));

        Assert.Equal("profiles", exception.ParamName);
    }

    #endregion
}
