namespace Adliance.AspNetCore.Buddy.Storage;

/// <summary>
/// Settings that select and configure the storage backend (local file system or Azure Blob Storage).
/// The default implementation <see cref="DefaultStorageConfiguration"/> is bound from configuration by
/// <see cref="Extensions.BuddyServiceCollectionExtensions.AddStorage(Abstractions.IBuddyServiceCollection, Microsoft.Extensions.Configuration.IConfigurationSection)"/>.
/// </summary>
public interface IStorageConfiguration
{
    /// <summary>
    /// The storage backend to use. <see cref="StorageType.Local"/> requires <see cref="LocalStorageBasePath"/>,
    /// <see cref="StorageType.Azure"/> requires either <see cref="AzureStorageUrl"/> or <see cref="AzureStorageConnectionString"/>.
    /// </summary>
    StorageType Type { get; }

    /// <summary>
    /// The local directory under which all files are stored (only used for <see cref="StorageType.Local"/>).
    /// Each container becomes a sub-directory of this path.
    /// </summary>
    string? LocalStorageBasePath { get; }

    /// <summary>
    /// The Azure Storage connection string, if you want to use authentication via access keys.
    /// Only used when <see cref="AzureStorageUrl"/> is empty. Also required by <see cref="IStorage.GetDownloadUrl(string, System.DateTimeOffset, string[])"/>
    /// on Azure, because the SAS token is signed with the account key from this connection string.
    /// </summary>
    string? AzureStorageConnectionString { get; }

    /// <summary>
    /// The Azure Blob Storage service URL (e.g. "https://your-storage-account.blob.core.windows.net"), if you want to
    /// authenticate via Microsoft Entra ID (managed identity or <c>DefaultAzureCredential</c>).
    /// If set, it takes precedence over <see cref="AzureStorageConnectionString"/>.
    /// </summary>
    string? AzureStorageUrl { get; }

    /// <summary>
    /// The client ID of a user-assigned managed identity to authenticate with when <see cref="AzureStorageUrl"/> is used.
    /// Leave empty to use the system-assigned managed identity. Ignored if <see cref="UseDefaultAzureCredential"/> is <c>true</c>.
    /// </summary>
    string? UseManagedIdentityClientId { get; }

    /// <summary>
    /// If <c>true</c> and <see cref="AzureStorageUrl"/> is used, authenticates with <c>Azure.Identity.DefaultAzureCredential</c>
    /// (e.g. Visual Studio or Azure CLI sign-in, useful for local development) instead of a managed identity.
    /// </summary>
    bool? UseDefaultAzureCredential { get; }

    /// <summary>
    /// If <c>true</c>, missing directories (local) or blob containers (Azure) are created automatically when a file
    /// is accessed. Otherwise, writing to a missing directory/container fails.
    /// </summary>
    bool AutomaticallyCreateDirectories { get; }

    /// <summary>
    /// If <c>true</c>, ASP.NET Core Data Protection keys are persisted to the storage when the storage is registered:
    /// as blob <c>aspnetcore-keys</c> in the container <see cref="DataProtectionContainer"/> (Azure), or in the
    /// directory <see cref="LocalStorageBasePath"/>/<see cref="DataProtectionContainer"/> (local).
    /// </summary>
    bool ConfigureDataProtection { get; }

    /// <summary>
    /// If <c>true</c>, TLS certificate validation is disabled for all Azure Blob Storage requests.
    /// Only intended for test environments with self-signed certificates (e.g. Azurite); never enable this in production.
    /// </summary>
    bool IgnoreCertificateErrors { get; }

    /// <summary>
    /// The container (Azure) or directory name (local) used for Data Protection keys when <see cref="ConfigureDataProtection"/> is <c>true</c>.
    /// Data Protection is not configured if this is empty.
    /// </summary>
    string? DataProtectionContainer { get; }

    /// <summary>
    /// Whether Azure Blob Storage is selected and configured.
    /// </summary>
    /// <exception cref="System.Exception">Implementations may throw if Azure is selected but no connection information is set.</exception>
    bool UseAzureStorage { get; }

    /// <summary>
    /// Whether local file system storage is selected and configured.
    /// </summary>
    /// <exception cref="System.Exception">Implementations may throw if local storage is selected but no base path is set.</exception>
    bool UseLocalStorage { get; }
}

/// <summary>
/// The available storage backends.
/// </summary>
public enum StorageType
{
    /// <summary>Files are stored on the local file system below <see cref="IStorageConfiguration.LocalStorageBasePath"/> (<see cref="Local.LocalStorage"/>). This is the default value.</summary>
    Local,

    /// <summary>Files are stored in Azure Blob Storage (<see cref="Azure.AzureStorage"/>).</summary>
    Azure
}
