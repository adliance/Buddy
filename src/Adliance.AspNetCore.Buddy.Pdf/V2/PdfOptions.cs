using System.Collections.Generic;

namespace Adliance.AspNetCore.Buddy.Pdf.V2;

/// <summary>
/// Options for <see cref="IPdfer.HtmlToPdf"/> (V2) and base class of <see cref="TemplateOptions"/>.
/// All sizes are in CSS pixels (96 px per inch). Properties left <c>null</c> are sent as <c>null</c>, so the PDF service default applies.
/// </summary>
/// <remarks>
/// Not interchangeable with <see cref="Adliance.AspNetCore.Buddy.Pdf.V1.PdfOptions"/>: V2 has no margins or DPI settings;
/// page layout is controlled via CSS in the HTML, and header/footer need an explicit height.
/// </remarks>
public class PdfOptions
{
    /// <summary>
    /// The HTML for the PDF header, repeated on every page (with <see cref="TemplateOptions"/>: a Handlebars template).
    /// <c>null</c> (default) means no header. If set, <see cref="HeaderHeight"/> must be set too.
    /// The CSS classes <c>current-page</c> and <c>total-pages</c> are replaced with the page numbers.
    /// </summary>
    public string? HeaderHtml { get; set; }

    /// <summary>
    /// The height of the header in pixel (px). If a HeaderHtml is provided, the height must be set.
    /// </summary>
    public int? HeaderHeight { get; set; }

    /// <summary>
    /// The HTML for the PDF footer, repeated on every page (with <see cref="TemplateOptions"/>: a Handlebars template).
    /// <c>null</c> (default) means no footer. If set, <see cref="FooterHeight"/> must be set too.
    /// The CSS classes <c>current-page</c> and <c>total-pages</c> are replaced with the page numbers.
    /// </summary>
    public string? FooterHtml { get; set; }

    /// <summary>
    /// The height of the footer in pixel (px). If a FooterHtml is provided, the height must be set.
    /// </summary>
    public int? FooterHeight { get; set; }

    /// <summary>
    /// Specifies the paper size: e.g. A4, Letter, etc. (default A4; <c>null</c> also falls back to A4).
    /// Ignored if both <see cref="PaperWidth"/> and <see cref="PaperHeight"/> are set.
    /// </summary>
    public PdfSize? Size { get; set; } = PdfSize.A4;

    /// <summary>
    /// Specifies the paper width (px). Overrules <see cref="Size"/> only if <see cref="PaperHeight"/> is set as well.
    /// </summary>
    public int? PaperWidth { get; set; }

    /// <summary>
    /// Specifies the paper height (px). Overrules <see cref="Size"/> only if <see cref="PaperWidth"/> is set as well.
    /// </summary>
    public int? PaperHeight { get; set; }

    /// <summary>
    /// Whether or not background colors and images should be printed. <c>null</c> (default) uses the service default.
    /// </summary>
    public bool? PrintBackground { get; set; }

    /// <summary>
    /// Whether or not the PDF should include the chapter outline (bookmarks, generated from the headings).
    /// <c>null</c> (default) uses the service default. Only supported by <see cref="IPdfer.HtmlToPdf"/>; ignored by <see cref="IPdfer.TemplateToPdf"/>.
    /// </summary>
    public bool? Outline { get; set; }

    /// <summary>
    /// The scaling (zoom) factor the browser engine should use, e.g. <c>0.8</c>. <c>null</c> (default) uses the service default.
    /// </summary>
    public double? Scale { get; set; }

    /// <summary>
    /// The watermarks to stamp onto the PDF, each once per page. Stamped in list order. Optional — omit or leave empty to skip watermarking.
    /// <see cref="TemplateWatermarkOptions"/> entries are only allowed when used as <see cref="TemplateOptions"/> with <see cref="IPdfer.TemplateToPdf"/>.
    /// </summary>
    public IList<WatermarkOptions>? Watermarks { get; set; }
}

/// <summary>
/// The predefined paper sizes of the PDF service V2. They are converted to pixel sizes at 96 DPI before being sent.
/// </summary>
public enum PdfSize
{
    /// <summary>ISO A4, 794 × 1122 px (210 × 297 mm). The default.</summary>
    A4,

    /// <summary>ISO A5, 559 × 794 px (148 × 210 mm).</summary>
    A5,

    /// <summary>ISO A3, 1122 × 1587 px (297 × 420 mm).</summary>
    A3,

    /// <summary>ISO A2, 1587 × 2245 px (420 × 594 mm).</summary>
    A2,

    /// <summary>ISO A6, 397 × 559 px (105 × 148 mm).</summary>
    A6,

    /// <summary>US Letter, 816 × 1056 px (8.5 × 11 in).</summary>
    Letter
}
