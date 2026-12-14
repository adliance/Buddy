using System;

namespace Adliance.AspNetCore.Buddy.Storage.Local;

/// <summary>
/// A file on the local file system, as returned by <see cref="LocalStorage.List(string)"/>.
/// </summary>
public class LocalStorageFile : IStorageFile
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
    /// Returns the path segments joined with <see cref="System.IO.Path.PathSeparator"/> (<c>:</c> on Unix, <c>;</c> on Windows),
    /// not with a directory separator.
    /// </summary>
    public override string ToString() => string.Join(System.IO.Path.PathSeparator, Path);
}
