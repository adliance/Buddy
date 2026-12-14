using System;

namespace Adliance.AspNetCore.Buddy.Storage;

/// <summary>
/// Metadata of a stored file, as returned by <see cref="IStorage.List(string)"/>.
/// Can be passed to the <see cref="IStorage"/> overloads that take an <see cref="IStorageFile"/> instead of a path.
/// </summary>
public interface IStorageFile
{
    /// <summary>
    /// The path segments of the file, starting with the container (Azure) or top-level directory (local), e.g.
    /// <c>["invoices", "2026", "invoice.pdf"]</c>. This is the same format the <c>path</c> parameters of <see cref="IStorage"/> expect.
    /// </summary>
    public string[] Path { get; set; }

    /// <summary>
    /// The time of the last modification, in UTC. <see cref="DateTime.MinValue"/> if unknown.
    /// </summary>
    public DateTime UpdatedUtc { get; set; }

    /// <summary>
    /// The creation time, in UTC. <see cref="DateTime.MinValue"/> if unknown.
    /// </summary>
    public DateTime CreatedUtc { get; set; }

    /// <summary>
    /// The file size in bytes.
    /// </summary>
    public long SizeBytes { get; set; }
}
