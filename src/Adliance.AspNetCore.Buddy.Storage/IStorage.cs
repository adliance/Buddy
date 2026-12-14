using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Adliance.AspNetCore.Buddy.Storage;

/// <summary>
/// Backend-independent file storage. Implemented by <see cref="Azure.AzureStorage"/> (Azure Blob Storage) and
/// <see cref="Local.LocalStorage"/> (local file system); register one with
/// <see cref="Extensions.BuddyServiceCollectionExtensions.AddStorage(Abstractions.IBuddyServiceCollection, IStorageConfiguration)"/>.
/// </summary>
/// <remarks>
/// <para>
/// Files are addressed by path segments: the first segment is the container (Azure) or top-level directory below
/// <see cref="IStorageConfiguration.LocalStorageBasePath"/> (local), the remaining segments form the file name,
/// e.g. <c>Save(bytes, true, "invoices", "2026", "invoice.pdf")</c>. Azure requires at least two segments.
/// </para>
/// <para>
/// Only the overloads taking a <see cref="CancellationToken"/> need to be implemented; all other overloads are default
/// interface methods that forward to them with <see cref="CancellationToken.None"/> or with <see cref="IStorageFile.Path"/>.
/// </para>
/// </remarks>
public interface IStorage
{
    /// <summary>
    /// Stores <paramref name="bytes"/> as a file at <paramref name="path"/>.
    /// </summary>
    /// <param name="bytes">The file content as byte array.</param>
    /// <param name="overwrite">Whether an existing file is overwritten. If <c>false</c> and the file exists, an exception is thrown
    /// (<c>Azure.RequestFailedException</c> on Azure, <see cref="IOException"/> locally). The default value is <c>true</c>.</param>
    /// <param name="path">The path segments of the file to store, starting with the container/top-level directory.</param>
    public Task Save(byte[] bytes, bool overwrite = true, params string[] path)
    {
        return Save(bytes, overwrite, path, CancellationToken.None);
    }

    /// <summary>
    /// Stores <paramref name="bytes"/> as a file at <paramref name="path"/>.
    /// </summary>
    /// <param name="bytes">The file content as byte array.</param>
    /// <param name="overwrite">Whether an existing file is overwritten. If <c>false</c> and the file exists, an exception is thrown
    /// (<c>Azure.RequestFailedException</c> on Azure, <see cref="IOException"/> locally).</param>
    /// <param name="path">The path segments of the file to store, starting with the container/top-level directory.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    Task Save(byte[] bytes, bool overwrite, string[] path, CancellationToken cancellationToken);

    /// <summary>
    /// Stores <paramref name="bytes"/> at the location of <paramref name="file"/> (its <see cref="IStorageFile.Path"/>).
    /// </summary>
    /// <param name="bytes">The file content as byte array.</param>
    /// <param name="overwrite">Whether an existing file is overwritten; if <c>false</c> and the file exists, an exception is thrown.</param>
    /// <param name="file">The file whose <see cref="IStorageFile.Path"/> is used.</param>
    public Task Save(byte[] bytes, bool overwrite, IStorageFile file)
    {
        return Save(bytes, overwrite, file.Path, CancellationToken.None);
    }

    /// <summary>
    /// Stores <paramref name="bytes"/> at the location of <paramref name="file"/> (its <see cref="IStorageFile.Path"/>).
    /// </summary>
    /// <param name="bytes">The file content as byte array.</param>
    /// <param name="overwrite">Whether an existing file is overwritten; if <c>false</c> and the file exists, an exception is thrown.</param>
    /// <param name="file">The file whose <see cref="IStorageFile.Path"/> is used.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    public Task Save(byte[] bytes, bool overwrite, IStorageFile file, CancellationToken cancellationToken)
    {
        return Save(bytes, overwrite, file.Path, cancellationToken);
    }

    /// <summary>
    /// Stores the content of <paramref name="stream"/> as a file at <paramref name="path"/>.
    /// The stream is read from its current position to the end and is not disposed.
    /// </summary>
    /// <param name="stream">The file content as stream.</param>
    /// <param name="overwrite">Whether an existing file is overwritten. If <c>false</c> and the file exists, an exception is thrown
    /// (<c>Azure.RequestFailedException</c> on Azure, <see cref="IOException"/> locally). The default value is <c>true</c>.</param>
    /// <param name="path">The path segments of the file to store, starting with the container/top-level directory.</param>
    public Task Save(Stream stream, bool overwrite = true, params string[] path)
    {
        return Save(stream, overwrite, path, CancellationToken.None);
    }

    /// <summary>
    /// Stores the content of <paramref name="stream"/> as a file at <paramref name="path"/>.
    /// The stream is read from its current position to the end and is not disposed.
    /// </summary>
    /// <param name="stream">The file content as stream.</param>
    /// <param name="overwrite">Whether an existing file is overwritten. If <c>false</c> and the file exists, an exception is thrown
    /// (<c>Azure.RequestFailedException</c> on Azure, <see cref="IOException"/> locally).</param>
    /// <param name="path">The path segments of the file to store, starting with the container/top-level directory.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    Task Save(Stream stream, bool overwrite, string[] path, CancellationToken cancellationToken);

    /// <summary>
    /// Stores the content of <paramref name="stream"/> at the location of <paramref name="file"/> (its <see cref="IStorageFile.Path"/>).
    /// </summary>
    /// <param name="stream">The file content as stream, read from its current position.</param>
    /// <param name="overwrite">Whether an existing file is overwritten; if <c>false</c> and the file exists, an exception is thrown.</param>
    /// <param name="file">The file whose <see cref="IStorageFile.Path"/> is used.</param>
    public Task Save(Stream stream, bool overwrite, IStorageFile file)
    {
        return Save(stream, overwrite, file.Path, CancellationToken.None);
    }

    /// <summary>
    /// Stores the content of <paramref name="stream"/> at the location of <paramref name="file"/> (its <see cref="IStorageFile.Path"/>).
    /// </summary>
    /// <param name="stream">The file content as stream, read from its current position.</param>
    /// <param name="overwrite">Whether an existing file is overwritten; if <c>false</c> and the file exists, an exception is thrown.</param>
    /// <param name="file">The file whose <see cref="IStorageFile.Path"/> is used.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    public Task Save(Stream stream, bool overwrite, IStorageFile file, CancellationToken cancellationToken)
    {
        return Save(stream, overwrite, file.Path, cancellationToken);
    }

    /// <summary>
    /// Loads the complete content of the file at <paramref name="path"/> into memory.
    /// </summary>
    /// <param name="path">The path segments of the file to load.</param>
    /// <returns>The file content, or <c>null</c> if the file does not exist.</returns>
    public Task<byte[]?> Load(params string[] path)
    {
        return Load(path, CancellationToken.None);
    }

    /// <summary>
    /// Loads the complete content of the file at <paramref name="path"/> into memory.
    /// </summary>
    /// <param name="path">The path segments of the file to load.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The file content, or <c>null</c> if the file does not exist.</returns>
    Task<byte[]?> Load(string[] path, CancellationToken cancellationToken);

    /// <summary>
    /// Loads the complete content of <paramref name="file"/> into memory.
    /// </summary>
    /// <param name="file">The file whose <see cref="IStorageFile.Path"/> is used.</param>
    /// <returns>The file content, or <c>null</c> if the file does not exist.</returns>
    public Task<byte[]?> Load(IStorageFile file)
    {
        return Load(file.Path, CancellationToken.None);
    }

    /// <summary>
    /// Loads the complete content of <paramref name="file"/> into memory.
    /// </summary>
    /// <param name="file">The file whose <see cref="IStorageFile.Path"/> is used.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The file content, or <c>null</c> if the file does not exist.</returns>
    public Task<byte[]?> Load(IStorageFile file, CancellationToken cancellationToken)
    {
        return Load(file.Path, cancellationToken);
    }

    /// <summary>
    /// Gets the time the file at <paramref name="path"/> was last modified.
    /// </summary>
    /// <param name="path">The path segments of the file.</param>
    /// <returns>The last modification time in UTC (blob <c>LastModified</c> on Azure, last write time locally), or <c>null</c> if the file does not exist.</returns>
    public Task<DateTime?> GetUpdatedUtc(params string[] path)
    {
        return GetUpdatedUtc(path, CancellationToken.None);
    }

    /// <summary>
    /// Gets the time the file at <paramref name="path"/> was last modified.
    /// </summary>
    /// <param name="path">The path segments of the file.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The last modification time in UTC (blob <c>LastModified</c> on Azure, last write time locally), or <c>null</c> if the file does not exist.</returns>
    Task<DateTime?> GetUpdatedUtc(string[] path, CancellationToken cancellationToken);

    /// <summary>
    /// Gets the time <paramref name="file"/> was last modified.
    /// </summary>
    /// <param name="file">The file whose <see cref="IStorageFile.Path"/> is used.</param>
    /// <returns>The last modification time in UTC, or <c>null</c> if the file does not exist.</returns>
    public Task<DateTime?> GetUpdatedUtc(IStorageFile file)
    {
        return GetUpdatedUtc(file.Path, CancellationToken.None);
    }

    /// <summary>
    /// Gets the time <paramref name="file"/> was last modified.
    /// </summary>
    /// <param name="file">The file whose <see cref="IStorageFile.Path"/> is used.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The last modification time in UTC, or <c>null</c> if the file does not exist.</returns>
    public Task<DateTime?> GetUpdatedUtc(IStorageFile file, CancellationToken cancellationToken)
    {
        return GetUpdatedUtc(file.Path, cancellationToken);
    }

    /// <summary>
    /// Gets the time the file at <paramref name="path"/> was created.
    /// </summary>
    /// <param name="path">The path segments of the file.</param>
    /// <returns>The creation time in UTC (blob <c>CreatedOn</c> on Azure, file system creation time locally), or <c>null</c> if the file does not exist.</returns>
    public Task<DateTime?> GetCreatedUtc(params string[] path)
    {
        return GetCreatedUtc(path, CancellationToken.None);
    }

    /// <summary>
    /// Gets the time the file at <paramref name="path"/> was created.
    /// </summary>
    /// <param name="path">The path segments of the file.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The creation time in UTC (blob <c>CreatedOn</c> on Azure, file system creation time locally), or <c>null</c> if the file does not exist.</returns>
    Task<DateTime?> GetCreatedUtc(string[] path, CancellationToken cancellationToken);

    /// <summary>
    /// Gets the time <paramref name="file"/> was created.
    /// </summary>
    /// <param name="file">The file whose <see cref="IStorageFile.Path"/> is used.</param>
    /// <returns>The creation time in UTC, or <c>null</c> if the file does not exist.</returns>
    public Task<DateTime?> GetCreatedUtc(IStorageFile file)
    {
        return GetCreatedUtc(file.Path, CancellationToken.None);
    }

    /// <summary>
    /// Gets the time <paramref name="file"/> was created.
    /// </summary>
    /// <param name="file">The file whose <see cref="IStorageFile.Path"/> is used.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The creation time in UTC, or <c>null</c> if the file does not exist.</returns>
    public Task<DateTime?> GetCreatedUtc(IStorageFile file, CancellationToken cancellationToken)
    {
        return GetCreatedUtc(file.Path, cancellationToken);
    }

    /// <summary>
    /// Copies the content of the file at <paramref name="path"/> into <paramref name="stream"/>, starting at the stream's
    /// current position. If the file does not exist, nothing is written. The stream is neither rewound nor disposed.
    /// </summary>
    /// <param name="stream">The writable stream that receives the file content.</param>
    /// <param name="path">The path segments of the file to load.</param>
    public Task Load(Stream stream, params string[] path)
    {
        return Load(stream, path, CancellationToken.None);
    }

    /// <summary>
    /// Copies the content of the file at <paramref name="path"/> into <paramref name="stream"/>, starting at the stream's
    /// current position. If the file does not exist, nothing is written. The stream is neither rewound nor disposed.
    /// </summary>
    /// <param name="stream">The writable stream that receives the file content.</param>
    /// <param name="path">The path segments of the file to load.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    Task Load(Stream stream, string[] path, CancellationToken cancellationToken);

    /// <summary>
    /// Copies the content of <paramref name="file"/> into <paramref name="stream"/>. If the file does not exist, nothing is written.
    /// </summary>
    /// <param name="stream">The writable stream that receives the file content.</param>
    /// <param name="file">The file whose <see cref="IStorageFile.Path"/> is used.</param>
    public Task Load(Stream stream, IStorageFile file)
    {
        return Load(stream, file.Path, CancellationToken.None);
    }

    /// <summary>
    /// Copies the content of <paramref name="file"/> into <paramref name="stream"/>. If the file does not exist, nothing is written.
    /// </summary>
    /// <param name="stream">The writable stream that receives the file content.</param>
    /// <param name="file">The file whose <see cref="IStorageFile.Path"/> is used.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    public Task Load(Stream stream, IStorageFile file, CancellationToken cancellationToken)
    {
        return Load(stream, file.Path, cancellationToken);
    }

    /// <summary>
    /// Gets a URL that can be handed to a client to download the file directly.
    /// On Azure, this is a read-only SAS URL that makes browsers download the file as <paramref name="niceName"/>;
    /// locally, it is a <c>file://</c> URL and <paramref name="niceName"/> and <paramref name="expiresOn"/> are ignored.
    /// </summary>
    /// <param name="niceName">The file name presented to the user (Content-Disposition attachment filename). <c>"unknown"</c> if empty.</param>
    /// <param name="expiresOn">The time at which the SAS URL becomes invalid.</param>
    /// <param name="path">The path segments of the file.</param>
    /// <returns>The download URL, or <c>null</c> if the file does not exist.</returns>
    /// <exception cref="Exception">On Azure, thrown if no <see cref="IStorageConfiguration.AzureStorageConnectionString"/> is configured
    /// (Entra ID authentication alone cannot sign SAS URLs).</exception>
    public Task<Uri?> GetDownloadUrl(string niceName, DateTimeOffset expiresOn, params string[] path)
    {
        return GetDownloadUrl(niceName, expiresOn, path, CancellationToken.None);
    }

    /// <summary>
    /// Gets a URL that can be handed to a client to download the file directly.
    /// On Azure, this is a read-only SAS URL that makes browsers download the file as <paramref name="niceName"/>;
    /// locally, it is a <c>file://</c> URL and <paramref name="niceName"/> and <paramref name="expiresOn"/> are ignored.
    /// </summary>
    /// <param name="niceName">The file name presented to the user (Content-Disposition attachment filename). <c>"unknown"</c> if empty.</param>
    /// <param name="expiresOn">The time at which the SAS URL becomes invalid.</param>
    /// <param name="path">The path segments of the file.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The download URL, or <c>null</c> if the file does not exist.</returns>
    /// <exception cref="Exception">On Azure, thrown if no <see cref="IStorageConfiguration.AzureStorageConnectionString"/> is configured
    /// (Entra ID authentication alone cannot sign SAS URLs).</exception>
    Task<Uri?> GetDownloadUrl(string niceName, DateTimeOffset expiresOn, string[] path, CancellationToken cancellationToken);

    /// <summary>
    /// Gets a download URL for <paramref name="file"/>; see <see cref="GetDownloadUrl(string, DateTimeOffset, string[], CancellationToken)"/>.
    /// </summary>
    /// <param name="niceName">The file name presented to the user. <c>"unknown"</c> if empty.</param>
    /// <param name="expiresOn">The time at which the SAS URL becomes invalid.</param>
    /// <param name="file">The file whose <see cref="IStorageFile.Path"/> is used.</param>
    /// <returns>The download URL, or <c>null</c> if the file does not exist.</returns>
    public Task<Uri?> GetDownloadUrl(string niceName, DateTimeOffset expiresOn, IStorageFile file)
    {
        return GetDownloadUrl(niceName, expiresOn, file.Path, CancellationToken.None);
    }

    /// <summary>
    /// Gets a download URL for <paramref name="file"/>; see <see cref="GetDownloadUrl(string, DateTimeOffset, string[], CancellationToken)"/>.
    /// </summary>
    /// <param name="niceName">The file name presented to the user. <c>"unknown"</c> if empty.</param>
    /// <param name="expiresOn">The time at which the SAS URL becomes invalid.</param>
    /// <param name="file">The file whose <see cref="IStorageFile.Path"/> is used.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The download URL, or <c>null</c> if the file does not exist.</returns>
    public Task<Uri?> GetDownloadUrl(string niceName, DateTimeOffset expiresOn, IStorageFile file, CancellationToken cancellationToken)
    {
        return GetDownloadUrl(niceName, expiresOn, file.Path, cancellationToken);
    }

    /// <summary>
    /// Determines whether a file exists at <paramref name="path"/>.
    /// </summary>
    /// <param name="path">The path segments of the file.</param>
    /// <returns><c>true</c> if the file exists; <c>false</c> otherwise, including when <paramref name="path"/> denotes a directory.</returns>
    public Task<bool> Exists(params string[] path)
    {
        return Exists(path, CancellationToken.None);
    }

    /// <summary>
    /// Determines whether a file exists at <paramref name="path"/>.
    /// </summary>
    /// <param name="path">The path segments of the file.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns><c>true</c> if the file exists; <c>false</c> otherwise, including when <paramref name="path"/> denotes a directory.</returns>
    Task<bool> Exists(string[] path, CancellationToken cancellationToken);

    /// <summary>
    /// Determines whether <paramref name="file"/> exists.
    /// </summary>
    /// <param name="file">The file whose <see cref="IStorageFile.Path"/> is used.</param>
    /// <returns><c>true</c> if the file exists; otherwise <c>false</c>.</returns>
    public Task<bool> Exists(IStorageFile file)
    {
        return Exists(file.Path, CancellationToken.None);
    }

    /// <summary>
    /// Determines whether <paramref name="file"/> exists.
    /// </summary>
    /// <param name="file">The file whose <see cref="IStorageFile.Path"/> is used.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns><c>true</c> if the file exists; otherwise <c>false</c>.</returns>
    public Task<bool> Exists(IStorageFile file, CancellationToken cancellationToken)
    {
        return Exists(file.Path, cancellationToken);
    }

    /// <summary>
    /// Deletes the file at <paramref name="path"/>. Does nothing if the file does not exist.
    /// </summary>
    /// <param name="path">The path segments of the file.</param>
    public Task Delete(params string[] path)
    {
        return Delete(path, CancellationToken.None);
    }

    /// <summary>
    /// Deletes the file at <paramref name="path"/>. Does nothing if the file does not exist.
    /// </summary>
    /// <param name="path">The path segments of the file.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    Task Delete(string[] path, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes <paramref name="file"/>. Does nothing if the file does not exist.
    /// </summary>
    /// <param name="file">The file whose <see cref="IStorageFile.Path"/> is used.</param>
    public Task Delete(IStorageFile file)
    {
        return Delete(file.Path, CancellationToken.None);
    }

    /// <summary>
    /// Deletes <paramref name="file"/>. Does nothing if the file does not exist.
    /// </summary>
    /// <param name="file">The file whose <see cref="IStorageFile.Path"/> is used.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    public Task Delete(IStorageFile file, CancellationToken cancellationToken)
    {
        return Delete(file.Path, cancellationToken);
    }

    /// <summary>
    /// Lists all files in the specified container/top-level directory, including all files in nested "folders".
    /// </summary>
    /// <param name="path">The name of a container (Azure) or of a directory located directly inside the base directory (local).</param>
    /// <returns>All files in the container/directory. Each <see cref="IStorageFile.Path"/> starts with <paramref name="path"/>.</returns>
    public Task<IList<IStorageFile>> List(string path)
    {
        return List(path, CancellationToken.None);
    }

    /// <summary>
    /// Lists all files in the specified container/top-level directory, including all files in nested "folders".
    /// </summary>
    /// <param name="path">The name of a container (Azure) or of a directory located directly inside the base directory (local).</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>All files in the container/directory. Each <see cref="IStorageFile.Path"/> starts with <paramref name="path"/>.</returns>
    Task<IList<IStorageFile>> List(string path, CancellationToken cancellationToken);

    /// <summary>
    /// Lists all containers (Azure) or directories directly inside the base directory (local).
    /// </summary>
    /// <returns>The names of all containers/top-level directories.</returns>
    public Task<IList<string>> ListContainers()
    {
        return ListContainers(CancellationToken.None);
    }

    /// <summary>
    /// Lists all containers (Azure) or directories directly inside the base directory (local).
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The names of all containers/top-level directories.</returns>
    Task<IList<string>> ListContainers(CancellationToken cancellationToken);
}
