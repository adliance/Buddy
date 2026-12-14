using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.Identity;
using Azure.Storage;
using Azure.Storage.Blobs;
using Azure.Storage.Sas;

namespace Adliance.AspNetCore.Buddy.Storage.Azure;

/// <summary>
/// <see cref="IStorage"/> implementation for Azure Blob Storage. The first path segment is the blob container, the remaining
/// segments are joined with <c>/</c> to form the blob name, so every path needs at least two segments.
/// </summary>
/// <remarks>
/// Authenticates via Microsoft Entra ID if <see cref="IStorageConfiguration.AzureStorageUrl"/> is set (system-assigned managed
/// identity by default, a user-assigned one via <see cref="IStorageConfiguration.UseManagedIdentityClientId"/>, or
/// <c>DefaultAzureCredential</c> via <see cref="IStorageConfiguration.UseDefaultAzureCredential"/>), otherwise via
/// <see cref="IStorageConfiguration.AzureStorageConnectionString"/>. A new <see cref="BlobServiceClient"/> is created for every
/// operation. Registered as transient by <see cref="Extensions.BuddyServiceCollectionExtensions.AddAzureStorage(Abstractions.IBuddyServiceCollection, IStorageConfiguration)"/>.
/// </remarks>
/// <param name="configuration">The storage configuration.</param>
public class AzureStorage(IStorageConfiguration configuration) : IStorage
{
    /// <inheritdoc cref="IStorage.Save(byte[],bool,string[])"/>
    public Task Save(byte[] bytes, bool overwrite = true, params string[] path)
    {
        return Save(bytes, overwrite, path, CancellationToken.None);
    }

    /// <inheritdoc cref="IStorage.Save(byte[],bool,string[],CancellationToken)"/>
    public async Task Save(byte[] bytes, bool overwrite, string[] path, CancellationToken cancellationToken)
    {
        await using var ms = new MemoryStream();
        ms.Write(bytes);
        ms.Seek(0, SeekOrigin.Begin);
        await Save(ms, overwrite, path, cancellationToken);
    }

    /// <inheritdoc cref="IStorage.Save(System.IO.Stream,bool,string[])"/>
    public Task Save(Stream stream, bool overwrite = true, params string[] path)
    {
        return Save(stream, overwrite, path, CancellationToken.None);
    }

    /// <inheritdoc cref="IStorage.Save(System.IO.Stream,bool,string[],CancellationToken)"/>
    public async Task Save(Stream stream, bool overwrite, string[] path, CancellationToken cancellationToken)
    {
        await GetBlobClient(path, cancellationToken).UploadAsync(stream, overwrite, cancellationToken);
    }

    /// <inheritdoc cref="IStorage.Load(string[])"/>
    public Task<byte[]?> Load(params string[] path)
    {
        return Load(path, CancellationToken.None);
    }

    /// <inheritdoc cref="IStorage.Load(string[],CancellationToken)"/>
    public async Task<byte[]?> Load(string[] path, CancellationToken cancellationToken)
    {
        if (await Exists(path, cancellationToken))
        {
            // ReSharper disable once ConvertToUsingDeclaration
            await using (var ms = new MemoryStream())
            {
                await Load(ms, path, cancellationToken);
                return ms.ToArray();
            }
        }

        return null;
    }

    /// <inheritdoc />
    public Task<DateTime?> GetUpdatedUtc(params string[] path)
    {
        return GetUpdatedUtc(path, CancellationToken.None);
    }

    /// <inheritdoc />
    public async Task<DateTime?> GetUpdatedUtc(string[] path, CancellationToken cancellationToken)
    {
        if (await Exists(path, cancellationToken))
        {
            return (await GetBlobClient(path, cancellationToken).GetPropertiesAsync(cancellationToken: cancellationToken)).Value.LastModified.UtcDateTime;
        }

        return null;
    }

    /// <inheritdoc />
    public Task<DateTime?> GetCreatedUtc(params string[] path)
    {
        return GetCreatedUtc(path, CancellationToken.None);
    }

    /// <inheritdoc />
    public async Task<DateTime?> GetCreatedUtc(string[] path, CancellationToken cancellationToken)
    {
        if (await Exists(path, cancellationToken))
        {
            return (await GetBlobClient(path, cancellationToken).GetPropertiesAsync(cancellationToken: cancellationToken)).Value.CreatedOn.UtcDateTime;
        }

        return null;
    }

    /// <inheritdoc cref="IStorage.Load(System.IO.Stream,string[])"/>
    public Task Load(Stream stream, params string[] path)
    {
        return Load(stream, path, CancellationToken.None);
    }

    /// <inheritdoc cref="IStorage.Load(System.IO.Stream,string[],CancellationToken)"/>
    public async Task Load(Stream stream, string[] path, CancellationToken cancellationToken)
    {
        if (await Exists(path, cancellationToken))
        {
            await GetBlobClient(path, cancellationToken).DownloadToAsync(stream, cancellationToken);
        }
    }

    /// <inheritdoc />
    public Task<bool> Exists(params string[] path)
    {
        return Exists(path, CancellationToken.None);
    }

    /// <inheritdoc />
    public async Task<bool> Exists(string[] path, CancellationToken cancellationToken)
    {
        return await GetBlobClient(path, cancellationToken).ExistsAsync(cancellationToken);
    }

    /// <inheritdoc />
    public Task Delete(params string[] path)
    {
        return Delete(path, CancellationToken.None);
    }

    /// <inheritdoc />
    public async Task Delete(string[] path, CancellationToken cancellationToken)
    {
        await GetBlobClient(path, cancellationToken).DeleteIfExistsAsync(cancellationToken: cancellationToken);
    }

    /// <inheritdoc cref="IStorage.List(string)" />
    public Task<IList<IStorageFile>> List(string path)
    {
        return List(path, CancellationToken.None);
    }

    /// <inheritdoc cref="IStorage.List(string,CancellationToken)" />
    /// <remarks>Uses a flat blob listing, so blobs in virtual sub-folders are included. <see cref="IStorageFile.Path"/> is the container
    /// name followed by the blob name split at <c>/</c>.</remarks>
    public async Task<IList<IStorageFile>> List(string path, CancellationToken cancellationToken)
    {
        var containerClient = GetContainerClient(configuration, path, cancellationToken);

        var result = new List<IStorageFile>();
        await foreach (var b in containerClient.GetBlobsAsync(cancellationToken: cancellationToken))
        {
            var blobPath = path + "/" + b.Name;
            result.Add(new AzureStorageFile
            {
                Path = blobPath.Split('/'),
                UpdatedUtc = b.Properties.LastModified?.UtcDateTime ?? default,
                CreatedUtc = b.Properties.CreatedOn?.UtcDateTime ?? default,
                SizeBytes = b.Properties.ContentLength ?? 0
            });
        }

        return result;
    }

    /// <inheritdoc />
    public Task<IList<string>> ListContainers()
    {
        return ListContainers(CancellationToken.None);
    }

    /// <inheritdoc />
    public async Task<IList<string>> ListContainers(CancellationToken cancellationToken)
    {
        var serviceClient = GetServiceClient(configuration);
        IList<string> result = [];
        await foreach (var container in serviceClient.GetBlobContainersAsync(cancellationToken: cancellationToken))
        {
            result.Add(container.Name);
        }

        return result;
    }

    /// <inheritdoc />
    public Task<Uri?> GetDownloadUrl(string niceName, DateTimeOffset expiresOn, params string[] path)
    {
        return GetDownloadUrl(niceName, expiresOn, path, CancellationToken.None);
    }

    /// <inheritdoc />
    /// <remarks>The SAS token is signed with the <c>AccountName</c>/<c>AccountKey</c> of
    /// <see cref="IStorageConfiguration.AzureStorageConnectionString"/>, is valid from one minute before the call until
    /// <paramref name="expiresOn"/>, grants read permission only and sets the Content-Disposition to
    /// <c>attachment;filename="</c><paramref name="niceName"/><c>"</c> (URL-encoded).</remarks>
    public async Task<Uri?> GetDownloadUrl(string niceName, DateTimeOffset expiresOn, string[] path, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(configuration.AzureStorageConnectionString))
        {
            throw new Exception("A configured Azure Storage Connection String is required to build an SAS download URL.");
        }

        if (await Exists(path, cancellationToken))
        {
            if (string.IsNullOrWhiteSpace(niceName))
            {
                niceName = "unknown";
            }

            niceName = WebUtility.UrlEncode(niceName);
            var blobClient = GetBlobClient(path, cancellationToken);
            var sasBuilder = new BlobSasBuilder
            {
                StartsOn = DateTime.UtcNow.AddMinutes(-1),
                ExpiresOn = expiresOn,
                BlobContainerName = blobClient.BlobContainerName,
                BlobName = blobClient.Name,
                ContentDisposition = "attachment;filename=\"" + niceName + "\""
            };
            sasBuilder.SetPermissions(BlobSasPermissions.Read);

            var accountName = Regex.Match(configuration.AzureStorageConnectionString, "AccountName=(.*?);", RegexOptions.IgnoreCase).Groups[1].Value;
            var accountKey = Regex.Match(configuration.AzureStorageConnectionString, "AccountKey=(.*?);", RegexOptions.IgnoreCase).Groups[1].Value;
            var sasToken = sasBuilder.ToSasQueryParameters(new StorageSharedKeyCredential(accountName, accountKey));
            return new Uri(blobClient.Uri + "?" + sasToken);
        }

        return null;
    }

    private BlobClient GetBlobClient(string[] path, CancellationToken cancellationToken)
    {
        return GetBlobClient(configuration, path, cancellationToken);
    }

    /// <summary>
    /// Creates a <see cref="BlobContainerClient"/> for <paramref name="container"/>. If
    /// <see cref="IStorageConfiguration.AutomaticallyCreateDirectories"/> is set, the container is created if it does not
    /// exist (this calls Azure synchronously).
    /// </summary>
    /// <param name="configuration">The storage configuration that provides the connection information.</param>
    /// <param name="container">The name of the blob container.</param>
    /// <returns>A client for the container.</returns>
    /// <exception cref="Exception">Thrown if no Azure connection information is configured.</exception>
    public static BlobContainerClient GetContainerClient(IStorageConfiguration configuration, string container)
    {
        return GetContainerClient(configuration, container, CancellationToken.None);
    }

    /// <summary>
    /// Creates a <see cref="BlobContainerClient"/> for <paramref name="container"/>. If
    /// <see cref="IStorageConfiguration.AutomaticallyCreateDirectories"/> is set, the container is created if it does not
    /// exist (this calls Azure synchronously).
    /// </summary>
    /// <param name="configuration">The storage configuration that provides the connection information.</param>
    /// <param name="container">The name of the blob container.</param>
    /// <param name="cancellationToken">A token to cancel the existence check and creation of the container.</param>
    /// <returns>A client for the container.</returns>
    /// <exception cref="Exception">Thrown if no Azure connection information is configured.</exception>
    public static BlobContainerClient GetContainerClient(IStorageConfiguration configuration, string container, CancellationToken cancellationToken)
    {
        var serviceClient = GetServiceClient(configuration);
        var containerClient = serviceClient.GetBlobContainerClient(container);
        if (configuration.AutomaticallyCreateDirectories && !containerClient.Exists(cancellationToken))
        {
            containerClient.Create(cancellationToken: cancellationToken);
        }

        return containerClient;
    }

    /// <summary>
    /// Creates a <see cref="BlobServiceClient"/> from <paramref name="configuration"/>: with an Entra ID credential for
    /// <see cref="IStorageConfiguration.AzureStorageUrl"/> if set (<c>DefaultAzureCredential</c> if
    /// <see cref="IStorageConfiguration.UseDefaultAzureCredential"/> is <c>true</c>, else the user-assigned managed identity
    /// <see cref="IStorageConfiguration.UseManagedIdentityClientId"/>, else the system-assigned managed identity), otherwise
    /// with <see cref="IStorageConfiguration.AzureStorageConnectionString"/>. Honors <see cref="IStorageConfiguration.IgnoreCertificateErrors"/>.
    /// </summary>
    /// <param name="configuration">The storage configuration that provides the connection information.</param>
    /// <returns>A new service client.</returns>
    /// <exception cref="Exception">Thrown if neither <see cref="IStorageConfiguration.AzureStorageUrl"/> nor
    /// <see cref="IStorageConfiguration.AzureStorageConnectionString"/> is configured.</exception>
    public static BlobServiceClient GetServiceClient(IStorageConfiguration configuration)
    {
        BlobServiceClient? client;

        var blobClientOptions = new BlobClientOptions();

        if (configuration.IgnoreCertificateErrors)
        {
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
            };

            var transport = new HttpClientTransport(new HttpClient(handler));

            blobClientOptions = new BlobClientOptions
            {
                Transport = transport
            };
        }

        if (!string.IsNullOrWhiteSpace(configuration.AzureStorageUrl))
        {
            var url = configuration.AzureStorageUrl?.Trim('/');
            if (string.IsNullOrWhiteSpace(url))
            {
                throw new Exception("Azure Storage URL is not configured.");
            }

            TokenCredential credential;

            if (configuration.UseDefaultAzureCredential == true)
            {
                credential = new DefaultAzureCredential();
            }
            else if (!string.IsNullOrWhiteSpace(configuration.UseManagedIdentityClientId))
            {
                credential = new ManagedIdentityCredential(ManagedIdentityId.FromUserAssignedClientId(configuration.UseManagedIdentityClientId));
            }
            else
            {
                credential = new ManagedIdentityCredential(ManagedIdentityId.SystemAssigned);
            }

            client = new BlobServiceClient(new Uri($"{url}"), credential, blobClientOptions);
        }
        else if (!string.IsNullOrWhiteSpace(configuration.AzureStorageConnectionString))
        {
            client = new BlobServiceClient(configuration.AzureStorageConnectionString, blobClientOptions);
        }
        else
        {
            throw new Exception("Azure Storage connection information (either AzureStorageUrl for access via Entra-ID, or AzureStorageConnectionString) is not configured.");
        }

        return client;
    }

    /// <summary>
    /// Creates a <see cref="BlobClient"/> for the blob at <paramref name="path"/> (first segment: container, rest: blob name).
    /// Creates the container if <see cref="IStorageConfiguration.AutomaticallyCreateDirectories"/> is set.
    /// </summary>
    /// <param name="configuration">The storage configuration that provides the connection information.</param>
    /// <param name="path">The path segments; at least two are required.</param>
    /// <returns>A client for the blob; the blob itself does not need to exist.</returns>
    /// <exception cref="Exception">Thrown if <paramref name="path"/> has fewer than two segments or no Azure connection information is configured.</exception>
    public static BlobClient GetBlobClient(IStorageConfiguration configuration, params string[] path)
    {
        return GetBlobClient(configuration, path, CancellationToken.None);
    }

    /// <summary>
    /// Creates a <see cref="BlobClient"/> for the blob at <paramref name="path"/> (first segment: container, rest: blob name).
    /// Creates the container if <see cref="IStorageConfiguration.AutomaticallyCreateDirectories"/> is set.
    /// </summary>
    /// <param name="configuration">The storage configuration that provides the connection information.</param>
    /// <param name="path">The path segments; at least two are required.</param>
    /// <param name="cancellationToken">A token to cancel the container existence check and creation.</param>
    /// <returns>A client for the blob; the blob itself does not need to exist.</returns>
    /// <exception cref="Exception">Thrown if <paramref name="path"/> has fewer than two segments or no Azure connection information is configured.</exception>
    public static BlobClient GetBlobClient(IStorageConfiguration configuration, string[] path, CancellationToken cancellationToken)
    {
        if (path.Length < 2)
        {
            throw new Exception($"Path is not complete, it needs to consist of at least 2 parts, but only has {path.Length}.");
        }

        var fileName = string.Join('/', path.Skip(1));
        return GetContainerClient(configuration, path.First(), cancellationToken).GetBlobClient(fileName);
    }
}
