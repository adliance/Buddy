using System;
using System.IO;
using Adliance.AspNetCore.Buddy.Abstractions;
using Adliance.AspNetCore.Buddy.Storage.Azure;
using Adliance.AspNetCore.Buddy.Storage.Local;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

// ReSharper disable UnusedType.Global
// ReSharper disable MemberCanBePrivate.Global
// ReSharper disable UnusedMember.Global

namespace Adliance.AspNetCore.Buddy.Storage.Extensions;

/// <summary>
/// Extension methods for <see cref="IBuddyServiceCollection"/>.
/// </summary>
public static class BuddyServiceCollectionExtensions
{
    /// <summary>
    /// Registers <paramref name="configuration"/> as singleton <see cref="IStorageConfiguration"/> and, depending on
    /// <see cref="IStorageConfiguration.Type"/>, <see cref="AzureStorage"/> or <see cref="LocalStorage"/> as transient
    /// <see cref="IStorage"/> (see <see cref="AddAzureStorage(IBuddyServiceCollection, IStorageConfiguration)"/> and
    /// <see cref="AddLocalStorage(IBuddyServiceCollection, IStorageConfiguration)"/>, including the optional Data Protection key storage).
    /// </summary>
    /// <param name="buddyServices">The <see cref="IBuddyServiceCollection" /> to add services to.</param>
    /// <param name="configuration">The <see cref="IStorageConfiguration"/> instance.</param>
    /// <returns>The <see cref="IBuddyServiceCollection" /> so that additional calls can be chained.</returns>
    /// <exception cref="Exception">Thrown if the selected storage type lacks its required settings ("No storage configured.",
    /// or the exceptions of <see cref="IStorageConfiguration.UseAzureStorage"/>/<see cref="IStorageConfiguration.UseLocalStorage"/>).</exception>
    /// <example>
    /// <code>
    /// builder.Services.AddBuddy().AddStorage(new DefaultStorageConfiguration
    /// {
    ///     Type = StorageType.Local,
    ///     LocalStorageBasePath = "/var/app-data/",
    ///     AutomaticallyCreateDirectories = true
    /// });
    /// </code>
    /// </example>
    public static IBuddyServiceCollection AddStorage(
        this IBuddyServiceCollection buddyServices,
        IStorageConfiguration configuration)
    {
        buddyServices.Services.AddSingleton(configuration);

        if (configuration.UseAzureStorage)
        {
            AddAzureStorage(buddyServices, configuration);
        }
        else if (configuration.UseLocalStorage)
        {
            AddLocalStorage(buddyServices, configuration);
        }
        else
        {
            throw new Exception("No storage configured.");
        }

        return buddyServices;
    }

    /// <summary>
    /// Binds <paramref name="configurationSection"/> to a <see cref="DefaultStorageConfiguration"/> (also registered as
    /// <c>IOptions&lt;DefaultStorageConfiguration&gt;</c>) and calls <see cref="AddStorage(IBuddyServiceCollection, IStorageConfiguration)"/> with it.
    /// </summary>
    /// <param name="buddyServices">The <see cref="IBuddyServiceCollection" /> to add services to.</param>
    /// <param name="configurationSection">The configuration section, e.g. <c>builder.Configuration.GetSection("Storage")</c>; keys as in <see cref="DefaultStorageConfiguration"/>.</param>
    /// <returns>The <see cref="IBuddyServiceCollection" /> so that additional calls can be chained.</returns>
    /// <exception cref="ArgumentNullException">Thrown if the section does not exist or is empty.</exception>
    /// <exception cref="Exception">Thrown if the selected storage type lacks its required settings.</exception>
    /// <example>
    /// <code>
    /// builder.Services.AddBuddy().AddStorage(builder.Configuration.GetSection("Storage"));
    /// </code>
    /// </example>
    public static IBuddyServiceCollection AddStorage(
        this IBuddyServiceCollection buddyServices,
        IConfigurationSection configurationSection)
    {
        var configuration = configurationSection.Get<DefaultStorageConfiguration>();
        buddyServices.Services.Configure<DefaultStorageConfiguration>(configurationSection);
        ArgumentNullException.ThrowIfNull(configuration, "Storage Configuration");
        return AddStorage(buddyServices, configuration);
    }

    /// <summary>
    /// Binds <paramref name="configurationSection"/> to a <see cref="DefaultStorageConfiguration"/> (also registered as
    /// <c>IOptions&lt;DefaultStorageConfiguration&gt;</c>) and calls <see cref="AddAzureStorage(IBuddyServiceCollection, IStorageConfiguration)"/> with it.
    /// </summary>
    /// <param name="buddyServices">The <see cref="IBuddyServiceCollection" /> to add services to.</param>
    /// <param name="configurationSection">The configuration section; <c>Type</c> must be <c>"Azure"</c>.</param>
    /// <returns>The <see cref="IBuddyServiceCollection" /> so that additional calls can be chained.</returns>
    /// <exception cref="ArgumentNullException">Thrown if the section does not exist or is empty.</exception>
    /// <exception cref="Exception">Thrown if <c>Type</c> is not <c>"Azure"</c> or no Azure connection information is configured.</exception>
    public static IBuddyServiceCollection AddAzureStorage(
        this IBuddyServiceCollection buddyServices,
        IConfigurationSection configurationSection)
    {
        var configuration = configurationSection.Get<DefaultStorageConfiguration>();
        buddyServices.Services.Configure<DefaultStorageConfiguration>(configurationSection);
        ArgumentNullException.ThrowIfNull(configuration, "Storage Configuration");

        if (!configuration.UseAzureStorage)
        {
            throw new Exception("Azure Storage configuration missing.");
        }

        return AddAzureStorage(buddyServices, configuration);
    }

    /// <summary>
    /// Registers <see cref="AzureStorage"/> as transient <see cref="IStorage"/> and as itself if
    /// <see cref="IStorageConfiguration.UseAzureStorage"/> is <c>true</c>; does nothing otherwise. If
    /// <see cref="IStorageConfiguration.ConfigureDataProtection"/> is set, also calls <c>AddDataProtection()</c> and persists the key
    /// ring to the blob <c>aspnetcore-keys</c> in the container <see cref="IStorageConfiguration.DataProtectionContainer"/>
    /// (using the same authentication as the storage).
    /// </summary>
    /// <remarks>
    /// Unlike <see cref="AddStorage(IBuddyServiceCollection, IStorageConfiguration)"/>, this does not register
    /// <see cref="IStorageConfiguration"/>, which <see cref="AzureStorage"/> needs; register it yourself
    /// (e.g. <c>services.AddSingleton&lt;IStorageConfiguration&gt;(configuration)</c>).
    /// </remarks>
    /// <param name="buddyServices">The <see cref="IBuddyServiceCollection" /> to add services to.</param>
    /// <param name="configuration">The storage configuration.</param>
    /// <returns>The <see cref="IBuddyServiceCollection" /> so that additional calls can be chained.</returns>
    /// <exception cref="Exception">Thrown if <c>Type</c> is Azure but no Azure connection information is configured.</exception>
    public static IBuddyServiceCollection AddAzureStorage(
        this IBuddyServiceCollection buddyServices,
        IStorageConfiguration configuration)
    {
        if (configuration.UseAzureStorage)
        {
            buddyServices.Services.AddTransient<IStorage, AzureStorage>();
            buddyServices.Services.AddTransient<AzureStorage>();

            if (configuration is { ConfigureDataProtection: true } && !string.IsNullOrWhiteSpace(configuration.DataProtectionContainer))
            {
                buddyServices.Services.AddDataProtection().PersistKeysToAzureBlobStorage(_ => AzureStorage.GetBlobClient(configuration, configuration.DataProtectionContainer, "aspnetcore-keys"));
            }
        }

        return buddyServices;
    }

    /// <summary>
    /// Binds <paramref name="configurationSection"/> to a <see cref="DefaultStorageConfiguration"/> (also registered as
    /// <c>IOptions&lt;DefaultStorageConfiguration&gt;</c>) and calls <see cref="AddLocalStorage(IBuddyServiceCollection, IStorageConfiguration)"/> with it.
    /// </summary>
    /// <param name="buddyServices">The <see cref="IBuddyServiceCollection" /> to add services to.</param>
    /// <param name="configurationSection">The configuration section; <c>Type</c> must be <c>"Local"</c> (the default).</param>
    /// <returns>The <see cref="IBuddyServiceCollection" /> so that additional calls can be chained.</returns>
    /// <exception cref="ArgumentNullException">Thrown if the section does not exist or is empty.</exception>
    /// <exception cref="Exception">Thrown if <c>Type</c> is not <c>"Local"</c> or <c>LocalStorageBasePath</c> is not configured.</exception>
    public static IBuddyServiceCollection AddLocalStorage(
        this IBuddyServiceCollection buddyServices,
        IConfigurationSection configurationSection)
    {
        var configuration = configurationSection.Get<DefaultStorageConfiguration>();
        buddyServices.Services.Configure<DefaultStorageConfiguration>(configurationSection);
        ArgumentNullException.ThrowIfNull(configuration, "Storage Configuration");

        if (!configuration.UseLocalStorage)
        {
            throw new Exception("Local storage configuration missing.");
        }

        return AddLocalStorage(buddyServices, configuration);
    }

    /// <summary>
    /// Registers <see cref="LocalStorage"/> as transient <see cref="IStorage"/> and as itself if
    /// <see cref="IStorageConfiguration.UseLocalStorage"/> is <c>true</c>; does nothing otherwise. If
    /// <see cref="IStorageConfiguration.ConfigureDataProtection"/> is set, also calls <c>AddDataProtection()</c> and persists the keys
    /// to the directory <see cref="IStorageConfiguration.LocalStorageBasePath"/>/<see cref="IStorageConfiguration.DataProtectionContainer"/>,
    /// which is created immediately if missing.
    /// </summary>
    /// <remarks>
    /// Unlike <see cref="AddStorage(IBuddyServiceCollection, IStorageConfiguration)"/>, this does not register
    /// <see cref="IStorageConfiguration"/>, which <see cref="LocalStorage"/> needs; register it yourself
    /// (e.g. <c>services.AddSingleton&lt;IStorageConfiguration&gt;(configuration)</c>).
    /// </remarks>
    /// <param name="buddyServices">The <see cref="IBuddyServiceCollection" /> to add services to.</param>
    /// <param name="configuration">The storage configuration.</param>
    /// <returns>The <see cref="IBuddyServiceCollection" /> so that additional calls can be chained.</returns>
    /// <exception cref="Exception">Thrown if <c>Type</c> is Local but <c>LocalStorageBasePath</c> is not configured.</exception>
    public static IBuddyServiceCollection AddLocalStorage(
        this IBuddyServiceCollection buddyServices,
        IStorageConfiguration configuration)
    {
        if (configuration.UseLocalStorage)
        {
            buddyServices.Services.AddTransient<IStorage, LocalStorage>();
            buddyServices.Services.AddTransient<LocalStorage>();

            if (configuration is { ConfigureDataProtection: true } && !string.IsNullOrWhiteSpace(configuration.DataProtectionContainer))
            {
                var directory = new DirectoryInfo(Path.Combine(configuration.LocalStorageBasePath ?? "", configuration.DataProtectionContainer));
                if (!directory.Exists)
                {
                    directory.Create();
                }

                buddyServices.Services.AddDataProtection().PersistKeysToFileSystem(directory);
            }
        }

        return buddyServices;
    }
}
