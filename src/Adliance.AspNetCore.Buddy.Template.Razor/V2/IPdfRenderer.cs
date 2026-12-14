using System.Threading.Tasks;
using Adliance.AspNetCore.Buddy.Pdf;
using Adliance.AspNetCore.Buddy.Pdf.V2;

namespace Adliance.AspNetCore.Buddy.Template.Razor.V2;

/// <summary>
/// Renders Razor templates to HTML and converts them to PDF using the V2 <see cref="IPdfer"/> of
/// <c>Adliance.AspNetCore.Buddy.Pdf</c> (PDF service V2, recommended).
/// The overloads taking a <c>templateBaseName</c> use the directory <c>Views/PdfTemplates</c> and the templates
/// <c>{templateBaseName}.cshtml</c> (content), <c>{templateBaseName}.Filename.cshtml</c> (file name),
/// <c>{templateBaseName}.Header.cshtml</c> and <c>{templateBaseName}.Footer.cshtml</c> (both optional).
/// </summary>
/// <example>
/// <code>
/// PdfRendererResult result = await pdfRenderer.Render("Invoice", viewModel);
/// return File(result.Bytes, "application/pdf", result.Filename);
/// </code>
/// </example>
public interface IPdfRenderer
{
    /// <summary>
    /// Renders a razor template provided in the "PdfTemplates" directory and converts it to a PDF.
    /// </summary>
    /// <param name="templateBaseName">The template's base name.</param>
    /// <param name="viewModel">The view model data for the razor template.</param>
    /// <returns>The rendered PDF as a <see cref="PdfRendererResult"/> object.</returns>
    Task<PdfRendererResult> Render(string templateBaseName, object viewModel);

    /// <summary>
    /// Renders a razor template provided in the "PdfTemplates" directory and converts it to a PDF.
    /// </summary>
    /// <param name="templateBaseName">The template's base name.</param>
    /// <param name="options">The PDF rendering options; <c>null</c> uses the defaults. <c>HeaderHtml</c>/<c>FooterHtml</c> that are already set
    /// take precedence over the header/footer templates. The instance is mutated (header/footer HTML are filled in).</param>
    /// <param name="viewModel">The view model data for the razor template.</param>
    /// <returns>The rendered PDF as a <see cref="PdfRendererResult"/> object.</returns>
    Task<PdfRendererResult> Render(string templateBaseName, PdfOptions options, object viewModel);

    /// <summary>
    /// Renders explicitly named Razor templates from <paramref name="templateDirectoryName"/> and converts the content to a PDF.
    /// Pass an empty header/footer template name to skip it.
    /// </summary>
    /// <param name="templateDirectoryName">The directory below <c>Views</c> the templates are located in.</param>
    /// <param name="pdfTemplateName">The template's name of the PDF content.</param>
    /// <param name="filenameTemplateName">The template's name for the filename of the PDF.</param>
    /// <param name="headerTemplateName">The template's name for the PDF header.</param>
    /// <param name="footerTemplateName">The template's name for the PDF footer.</param>
    /// <param name="viewModel">The view model data for the razor template.</param>
    /// <param name="options">The PDF rendering options; <c>null</c> uses the defaults. The instance is mutated (header/footer HTML are filled in).</param>
    /// <returns>The rendered PDF as a <see cref="PdfRendererResult"/> object.</returns>
    Task<PdfRendererResult> Render(string templateDirectoryName, string pdfTemplateName,
        string filenameTemplateName, string headerTemplateName, string footerTemplateName, PdfOptions options,
        object viewModel);
}
