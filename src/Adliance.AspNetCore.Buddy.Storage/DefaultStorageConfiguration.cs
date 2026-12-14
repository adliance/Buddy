using System;
using System.Diagnostics.CodeAnalysis;

namespace Adliance.AspNetCore.Buddy.Storage;

/// <summary>
/// Default <see cref="IStorageConfiguration"/> implementation, bound from an <c>IConfigurationSection</c> (e.g. "Storage")
/// by the <c>AddStorage</c>/<c>AddAzureStorage</c>/<c>AddLocalStorage</c> overloads that take a configuration section.
/// The JSON keys equal the property names.
/// </summary>
[SuppressMessage("ReSharper", "UnusedAutoPropertyAccessor.Global")]
[SuppressMessage("ReSharper", "ClassNeverInstantiated.Global")]
[SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
public class DefaultStorageConfiguration : IStorageConfiguration
{
    /// <inheritdoc />
    /// <remarks>JSON key <c>Type</c>, either <c>"Local"</c> or <c>"Azure"</c>. Defaults to <see cref="StorageType.Local"/>.</remarks>
    public StorageType Type { get; set; }

    /// <inheritdoc />
    public string? LocalStorageBasePath { get; set; }

    /// <inheritdoc />
    public string? AzureStorageConnectionString { get; set; }

    /// <inheritdoc />
    public string? AzureStorageUrl { get; set; }

    /// <inheritdoc />
    public string? UseManagedIdentityClientId { get; set; }

    /// <inheritdoc />
    /// <remarks>Defaults to <c>null</c> (treated as <c>false</c>).</remarks>
    public bool? UseDefaultAzureCredential { get; set; }

    /// <inheritdoc />
    /// <remarks>Defaults to <c>false</c>.</remarks>
    public bool AutomaticallyCreateDirectories { get; set; }

    /// <inheritdoc />
    /// <remarks>Defaults to <c>false</c>.</remarks>
    public bool ConfigureDataProtection { get; set; }

    /// <inheritdoc />
    /// <remarks>Defaults to <c>false</c>.</remarks>
    public bool IgnoreCertificateErrors { get; set; }

    /// <inheritdoc />
    /// <remarks>Defaults to <c>"dataprotection"</c>.</remarks>
    public string? DataProtectionContainer { get; set; } = "dataprotection";

    /// <summary>
    /// <c>true</c> if <see cref="Type"/> is <see cref="StorageType.Azure"/>; otherwise <c>false</c>.
    /// </summary>
    /// <exception cref="Exception">Thrown if <see cref="Type"/> is <see cref="StorageType.Azure"/> but neither
    /// <see cref="AzureStorageConnectionString"/> nor <see cref="AzureStorageUrl"/> is set.</exception>
    public bool UseAzureStorage
    {
        get
        {
            if (Type != StorageType.Azure)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(AzureStorageConnectionString) && string.IsNullOrWhiteSpace(AzureStorageUrl))
            {
                throw new Exception("Azure Storage is configured, but connection information is missing.");
            }

            return true;
        }
    }

    /// <summary>
    /// <c>true</c> if <see cref="Type"/> is <see cref="StorageType.Local"/>; otherwise <c>false</c>.
    /// </summary>
    /// <exception cref="Exception">Thrown if <see cref="Type"/> is <see cref="StorageType.Local"/> but
    /// <see cref="LocalStorageBasePath"/> is not set.</exception>
    public bool UseLocalStorage
    {
        get
        {
            if (Type != StorageType.Local)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(LocalStorageBasePath))
            {
                throw new Exception("Local storage is configured, but base path is missing.");
            }

            return true;
        }
    }
}
