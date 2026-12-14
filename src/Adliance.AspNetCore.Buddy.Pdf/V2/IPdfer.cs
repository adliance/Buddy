using System.Collections.Generic;
using System.Threading.Tasks;

namespace Adliance.AspNetCore.Buddy.Pdf.V2;

/// <summary>
/// Creates and modifies PDFs using the Adliance PDF service V2 (HTML rendered by a headless browser engine, PDF post-processing with pdf-lib):
/// HTML to PDF, Handlebars template to PDF, watermarking existing PDFs and reading PDF metadata.
/// The default implementation is <see cref="AdliancePdfer"/>, which calls the service over HTTP.
/// </summary>
/// <remarks>
/// This is the recommended version. <see cref="Adliance.AspNetCore.Buddy.Pdf.V1.IPdfer"/> (wkhtmltopdf) only supports
/// <c>HtmlToPdf</c> and uses different, millimetre based options.
/// </remarks>
/// <example>
/// <code>
/// IPdfer pdfer = new AdliancePdfer(new DefaultPdferConfiguration { ServerUrl = "https://pdf.example.com" });
/// byte[] pdf = await pdfer.HtmlToPdf("&lt;h1&gt;Hello&lt;/h1&gt;", new PdfOptions
/// {
///     FooterHtml = "&lt;span class='current-page'&gt;&lt;/span&gt; / &lt;span class='total-pages'&gt;&lt;/span&gt;",
///     FooterHeight = 40
/// });
/// byte[] fromTemplate = await pdfer.TemplateToPdf("&lt;h1&gt;Hello {{name}}&lt;/h1&gt;", new { name = "World" }, new TemplateOptions());
/// </code>
/// </example>
public interface IPdfer
{
    /// <summary>
    /// Converts the specified HTML into a PDF, optionally with header, footer and watermarks.
    /// </summary>
    /// <param name="html">The HTML to convert, usually a complete HTML document.</param>
    /// <param name="options">Paper size, header/footer, rendering options and watermarks. Plain <see cref="WatermarkOptions"/> only;
    /// <see cref="TemplateWatermarkOptions"/> are not allowed here.</param>
    /// <returns>The bytes of the generated PDF.</returns>
    Task<byte[]> HtmlToPdf(string html, PdfOptions options);

    /// <summary>
    /// Reads the page count and the outline (bookmarks) of an existing PDF.
    /// </summary>
    /// <param name="pdfBytes">The bytes of the PDF to analyze.</param>
    /// <returns>The metadata of the PDF; an empty <see cref="PdfMetadata"/> if the service returns an empty response.</returns>
    Task<PdfMetadata> GetPdfMetadata(byte[] pdfBytes);

    /// <summary>
    /// Renders a Handlebars template with the given model into HTML on the PDF service and converts it into a PDF.
    /// Header, footer and watermarks can be templates as well (see <see cref="TemplateOptions"/> and <see cref="TemplateWatermarkOptions"/>).
    /// </summary>
    /// <param name="template">The Handlebars template of the document body.</param>
    /// <param name="model">The model the template is rendered with; serialized to JSON with <see cref="System.Text.Json.JsonSerializer"/> defaults.</param>
    /// <param name="options">Template and PDF options.</param>
    /// <returns>The bytes of the generated PDF.</returns>
    Task<byte[]> TemplateToPdf(string template, object model, TemplateOptions options);

    /// <summary>
    /// Stamps one or more watermarks onto every page of an existing PDF. Each watermark's HTML is rendered once per page,
    /// so <c>current-page</c>/<c>total-pages</c> and page-conditional classes work like in header and footer.
    /// </summary>
    /// <param name="pdf">The bytes of the existing PDF. The input array is not modified.</param>
    /// <param name="watermarks">The watermarks, applied in enumeration order. Plain <see cref="WatermarkOptions"/> only;
    /// <see cref="TemplateWatermarkOptions"/> are not allowed here.</param>
    /// <param name="options">Optional rendering options for the watermarks; <c>null</c> uses the service defaults.</param>
    /// <returns>The bytes of the new, watermarked PDF.</returns>
    Task<byte[]> AddWatermark(byte[] pdf, IEnumerable<WatermarkOptions> watermarks, AddWatermarkOptions? options = null);
}
