namespace Adliance.AspNetCore.Buddy.Abstractions;

/// <summary>
/// Specifies the contract for a file attached to an email sent via <see cref="IEmailer"/>.
/// The package does not ship an implementation; implement it yourself (e.g. as a record) or use one from a provider package.
/// </summary>
public interface IEmailAttachment
{
    /// <summary>
    /// The file name of the attachment as shown to the recipient, including the extension (e.g. <c>invoice.pdf</c>).
    /// Providers typically derive the MIME type from the extension.
    /// </summary>
    string Filename { get; }

    /// <summary>
    /// The binary content of the attachment.
    /// </summary>
    byte[] Bytes { get; }
}
