// Copyright © NCode Group
// SPDX-License-Identifier: Apache-2.0

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace NCode.PasswordGenerator;

/// <summary>
/// Provides extension methods for adding <see cref="IPasswordGenerator"/> to the DI container.
/// </summary>
/// <seealso href="/guides/use-dependency-injection/"/>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds <see cref="IPasswordGenerator"/> to the specified <see cref="IServiceCollection"/>.
    /// </summary>
    /// <remarks>
    /// The options are validated when the host starts and when they are first read. Options that can't generate a
    /// password throw an <see cref="OptionsValidationException"/> that lists each problem.
    /// </remarks>
    /// <param name="services">The <see cref="IServiceCollection"/> to add services to.</param>
    /// <returns>The <see cref="IServiceCollection"/> so that additional calls can be chained.</returns>
    public static IServiceCollection AddPasswordGenerator(this IServiceCollection services) =>
        AddPasswordGenerator(services, _ => { });

    /// <summary>
    /// Adds <see cref="IPasswordGenerator"/> to the specified <see cref="IServiceCollection"/>.
    /// </summary>
    /// <remarks>
    /// The options are validated when the host starts and when they are first read. Options that can't generate a
    /// password throw an <see cref="OptionsValidationException"/> that lists each problem.
    /// </remarks>
    /// <param name="services">The <see cref="IServiceCollection" /> to add services to.</param>
    /// <param name="configureOptions">The action used to configure the <see cref="PasswordGeneratorOptions"/>.</param>
    /// <returns>The <see cref="IServiceCollection"/> so that additional calls can be chained.</returns>
    public static IServiceCollection AddPasswordGenerator(this IServiceCollection services, Action<PasswordGeneratorOptions> configureOptions)
    {
        AddServices(services);
        services.AddOptions<PasswordGeneratorOptions>().Configure(configureOptions).ValidateOnStart();
        return services;
    }

    /// <summary>
    /// Adds <see cref="IPasswordGenerator"/> to the specified <see cref="IServiceCollection"/>, with the options of a
    /// profile.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The profile is a name from <see cref="PasswordProfiles.Names"/> or one that
    /// <see cref="AddPasswordProfiles"/> adds, in any case. It is looked up when the options are first read, so
    /// <see cref="AddPasswordProfiles"/> may come after this call. An unknown name throws an
    /// <see cref="ArgumentException"/>.
    /// </para>
    /// <para>
    /// The options are validated when the host starts and when they are first read. Rules that can't generate a
    /// password throw an <see cref="OptionsValidationException"/> that lists each problem.
    /// </para>
    /// </remarks>
    /// <param name="services">The <see cref="IServiceCollection" /> to add services to.</param>
    /// <param name="profile">The name of the profile whose values become the options.</param>
    /// <returns>The <see cref="IServiceCollection"/> so that additional calls can be chained.</returns>
    public static IServiceCollection AddPasswordGenerator(this IServiceCollection services, string profile) =>
        AddPasswordGenerator(services, profile, _ => { });

    /// <summary>
    /// Adds <see cref="IPasswordGenerator"/> to the specified <see cref="IServiceCollection"/>, with the options of a
    /// profile that a callback changes.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The profile is a name from <see cref="PasswordProfiles.Names"/> or one that
    /// <see cref="AddPasswordProfiles"/> adds, in any case. It is looked up when the options are first read, so
    /// <see cref="AddPasswordProfiles"/> may come after this call. An unknown name throws an
    /// <see cref="ArgumentException"/>. The profile is copied first, then <paramref name="configureOptions"/> runs,
    /// then any later configuration.
    /// </para>
    /// <para>
    /// The options are validated when the host starts and when they are first read. Rules that can't generate a
    /// password throw an <see cref="OptionsValidationException"/> that lists each problem.
    /// </para>
    /// </remarks>
    /// <param name="services">The <see cref="IServiceCollection" /> to add services to.</param>
    /// <param name="profile">The name of the profile whose values become the options.</param>
    /// <param name="configureOptions">The action used to change the <see cref="PasswordGeneratorOptions"/>.</param>
    /// <returns>The <see cref="IServiceCollection"/> so that additional calls can be chained.</returns>
    public static IServiceCollection AddPasswordGenerator(
        this IServiceCollection services,
        string profile,
        Action<PasswordGeneratorOptions> configureOptions)
    {
        ArgumentNullException.ThrowIfNull(profile);

        AddServices(services);
        services.AddOptions<PasswordGeneratorOptions>()
            .Configure<IPasswordProfileProvider>((options, profiles) =>
            {
                var profileOptions = profiles.Create(profile);
                options.CopyFrom(profileOptions);
            })
            .Configure(configureOptions)
            .ValidateOnStart();
        return services;
    }

    /// <summary>
    /// Adds the profiles that a configuration section defines.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Each child of the section is a profile named after its key. It takes the keys of
    /// <see cref="PasswordGeneratorOptions"/> that have a getter and a setter, and <c>Base</c>, the name of the profile
    /// to start from. A profile can't take the name of a built-in profile. A name that two calls add comes from the
    /// later call.
    /// </para>
    /// <para>
    /// The profiles are validated when the host starts and when <see cref="IPasswordProfileProvider"/> is first
    /// resolved. A profile that isn't valid throws an <see cref="OptionsValidationException"/> that lists each
    /// problem.
    /// </para>
    /// </remarks>
    /// <param name="services">The <see cref="IServiceCollection" /> to add services to.</param>
    /// <param name="profiles">The configuration section whose children are the profiles.</param>
    /// <returns>The <see cref="IServiceCollection"/> so that additional calls can be chained.</returns>
    public static IServiceCollection AddPasswordProfiles(this IServiceCollection services, IConfiguration profiles)
    {
        ArgumentNullException.ThrowIfNull(profiles);

        AddProfileServices(services);
        services.Configure<PasswordProfileSources>(sources => sources.Sections.Add(profiles));
        return services;
    }

    /// <summary>
    /// Adds the generator, the validator of its options and the services of the profiles, each unless it is already
    /// added.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> to add services to.</param>
    private static void AddServices(IServiceCollection services)
    {
        var generator = ServiceDescriptor.Singleton<IPasswordGenerator, PasswordGenerator>();
        services.TryAdd(generator);
        var validator = ServiceDescriptor.Singleton<IValidateOptions<PasswordGeneratorOptions>, PasswordGeneratorOptionsValidator>();
        services.TryAddEnumerable(validator);
        AddProfileServices(services);
    }

    /// <summary>
    /// Adds the profile provider and the validator of the configured profiles, each unless it is already added, and
    /// has the profiles validated when the host starts.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> to add services to.</param>
    private static void AddProfileServices(IServiceCollection services)
    {
        var provider = ServiceDescriptor.Singleton<IPasswordProfileProvider, DefaultPasswordProfileProvider>();
        services.TryAdd(provider);
        var validator = ServiceDescriptor.Singleton<IValidateOptions<PasswordProfileSources>, PasswordProfileSourcesValidator>();
        services.TryAddEnumerable(validator);
        services.AddOptions<PasswordProfileSources>().ValidateOnStart();
    }
}
