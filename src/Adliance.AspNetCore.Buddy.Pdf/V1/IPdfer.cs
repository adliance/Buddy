using System.Threading.Tasks;

namespace Adliance.AspNetCore.Buddy.Pdf.V1;

/// <summary>
/// Converts HTML to PDF using the older Adliance PDF service V1, which is based on wkhtmltopdf.
/// For new code prefer <see cref="Adliance.AspNetCore.Buddy.Pdf.V2.IPdfer"/>, which renders with a browser engine
/// and additionally supports Handlebars templates, watermarks and PDF metadata.
/// </summary>
/// <example>
/// <code>
/// IPdfer pdfer = new AdliancePdfer(new DefaultPdferConfiguration { ServerUrl = "https://pdf.example.com" });
/// byte[] pdf = await pdfer.HtmlToPdf("&lt;h1&gt;Hello&lt;/h1&gt;", new PdfOptions { Size = PdfSize.A4, MarginTop = 20 });
/// </code>
/// </example>
public interface IPdfer
{
    /// <summary>
    /// Converts the specified HTML document into a PDF by calling the PDF service.
    /// </summary>
    /// <param name="html">The HTML to convert, usually a complete HTML document.</param>
    /// <param name="options">Paper size, margins, header/footer and rendering options.</param>
    /// <returns>The bytes of the generated PDF.</returns>
    Task<byte[]> HtmlToPdf(string html, PdfOptions options);
}
