using System;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

// ReSharper disable UnusedType.Global
// ReSharper disable MemberCanBePrivate.Global
// ReSharper disable UnusedMember.Global

namespace Adliance.AspNetCore.Buddy.Highcharts.Extensions;

/// <summary>Extension methods for registering <see cref="HighchartsServer"/> in the DI container.</summary>
public static class BuddyServiceCollectionExtensions
{
    /// <summary>
    /// Registers <paramref name="configuration"/> as singleton <see cref="IHighchartsServerSettings"/> and <see cref="HighchartsServer"/> as transient.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The settings instance providing the export server URL.</param>
    /// <returns>The same <paramref name="services"/> for chaining.</returns>
    public static IServiceCollection AddHighchartsServer(
        this IServiceCollection services,
        IHighchartsServerSettings configuration)
    {
        services.AddSingleton(configuration);
        return AddHighchartsServer(services);
    }

    /// <summary>
    /// Binds <paramref name="configurationSection"/> to <see cref="HighchartsServerDefaultSettings"/> (key <c>HighchartsServerUrl</c>), registers
    /// the bound instance as singleton <see cref="IHighchartsServerSettings"/>, also registers it as
    /// <c>IOptions&lt;HighchartsServerDefaultSettings&gt;</c>, and registers <see cref="HighchartsServer"/> as transient.
    /// The settings are read once at registration time.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configurationSection">The configuration section, e.g. <c>configuration.GetSection("Highcharts")</c>.</param>
    /// <returns>The same <paramref name="services"/> for chaining.</returns>
    /// <exception cref="ArgumentNullException">The section does not exist or has no values, so binding returned <c>null</c>.</exception>
    /// <example>
    /// <code>
    /// builder.Services.AddHighchartsServer(builder.Configuration.GetSection("Highcharts"));
    /// </code>
    /// </example>
    public static IServiceCollection AddHighchartsServer(
        this IServiceCollection services,
        IConfigurationSection configurationSection)
    {
        var options = configurationSection.Get<HighchartsServerDefaultSettings>();
        services.Configure<HighchartsServerDefaultSettings>(configurationSection);
        ArgumentNullException.ThrowIfNull(options, "Highchart Configuration");
        return AddHighchartsServer(services, options);
    }

    /// <summary>
    /// Registers only <see cref="HighchartsServer"/> as transient. An <see cref="IHighchartsServerSettings"/> implementation must be registered
    /// separately, otherwise resolving <see cref="HighchartsServer"/> fails.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same <paramref name="services"/> for chaining.</returns>
    public static IServiceCollection AddHighchartsServer(
        this IServiceCollection services)
    {
        services.AddTransient<HighchartsServer>();
        return services;
    }
}
