using System;

namespace Adliance.AspNetCore.Buddy.Storage.Azure;

/// <summary>
/// A blob in Azure Blob Storage, as returned by <see cref="AzureStorage.List(string)"/>.
/// </summary>
public class AzureStorageFile : IStorageFile
{
    /// <inheritdoc />
    public required string[] Path { get; set; }

    /// <inheritdoc />
    public required DateTime UpdatedUtc { get; set; }

    /// <inheritdoc />
    public required DateTime CreatedUtc { get; set; }

    /// <inheritdoc />
    public required long SizeBytes { get; set; }

    /// <summary>
    /// Returns the path segments joined with <c>/</c>, e.g. <c>container/folder/file.txt</c>.
    /// </summary>
    public override string ToString() => string.Join("/", Path);
}
