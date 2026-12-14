using Adliance.AspNetCore.Buddy.Abstractions;

namespace Adliance.AspNetCore.Buddy.Pdf;

/// <summary>
/// The result of rendering a PDF from an HTML source (used by the PDF renderers of
/// <c>Adliance.AspNetCore.Buddy.Template.Razor</c>): the generated PDF bytes plus the HTML they were created from.
/// Implements <see cref="IEmailAttachment"/>, so it can be attached to an email directly.
/// </summary>
public class PdfRendererResult : IEmailAttachment
{
    /// <summary>
    /// The HTML that was converted into the PDF. Defaults to an empty string.
    /// </summary>
    public string Html { get; set; } = string.Empty;

    /// <summary>
    /// The file name of the PDF, e.g. when used as an email attachment. Defaults to an empty string.
    /// </summary>
    public string Filename { get; set; } = string.Empty;

    /// <summary>
    /// The binary content of the generated PDF. Defaults to an empty array.
    /// </summary>
    public byte[] Bytes { get; set; } = [];
}
