namespace Adliance.AspNetCore.Buddy.Pdf.V1;

/// <summary>
/// Options for <see cref="IPdfer.HtmlToPdf"/> (V1, wkhtmltopdf). Every property is sent to the PDF service and maps to
/// the wkhtmltopdf option of the same name; numeric margins and spacings are interpreted by wkhtmltopdf in millimetres.
/// </summary>
/// <remarks>
/// Not interchangeable with <see cref="Adliance.AspNetCore.Buddy.Pdf.V2.PdfOptions"/>: V1 uses margins and
/// spacings, while V2 uses pixel based header/footer heights and paper sizes.
/// </remarks>
public class PdfOptions
{
    /// <summary>
    /// HTML repeated as header on every page. <c>null</c> (default) means no header.
    /// The CSS classes <c>current-page</c> and <c>total-pages</c> can be used for page numbers.
    /// </summary>
    public string? HeaderHtml { get; set; }

    /// <summary>
    /// HTML repeated as footer on every page. <c>null</c> (default) means no footer.
    /// The CSS classes <c>current-page</c> and <c>total-pages</c> can be used for page numbers.
    /// </summary>
    public string? FooterHtml { get; set; }

    /// <summary>
    /// Spacing between the header and the content, in millimetres. Defaults to <c>0</c>.
    /// </summary>
    public int HeaderSpacing { get; set; }

    /// <summary>
    /// Spacing between the footer and the content, in millimetres. Defaults to <c>0</c>.
    /// </summary>
    public int FooterSpacing { get; set; }

    /// <summary>
    /// Top page margin, in millimetres. Defaults to <c>15</c>. The header is rendered inside this margin.
    /// </summary>
    public int MarginTop { get; set; } = 15;

    /// <summary>
    /// Bottom page margin, in millimetres. Defaults to <c>15</c>. The footer is rendered inside this margin.
    /// </summary>
    public int MarginBottom { get; set; } = 15;

    /// <summary>
    /// Left page margin, in millimetres. Defaults to <c>10</c>.
    /// </summary>
    public int MarginLeft { get; set; } = 10;

    /// <summary>
    /// Right page margin, in millimetres. Defaults to <c>10</c>.
    /// </summary>
    public int MarginRight { get; set; } = 10;

    /// <summary>
    /// Specifies the paper size: e.g. A4, Letter, etc. (default A4).
    /// </summary>
    public PdfSize Size { get; set; } = PdfSize.A4;

    /// <summary>
    /// Specifies the paper orientation to Landscape or Portrait (default Portrait).
    /// </summary>
    public PdfOrientation Orientation { get; set; } = PdfOrientation.Portrait;

    /// <summary>
    /// Whether the PDF content should be compressed (lossless). Defaults to <c>true</c>.
    /// </summary>
    public bool UseCompression { get; set; } = true;

    /// <summary>
    /// The DPI used to render the document. Defaults to <c>600</c>.
    /// </summary>
    public int Dpi { get; set; } = 600;

    /// <summary>
    /// The maximum DPI of embedded images; images with a higher resolution are downsampled. Defaults to <c>600</c>.
    /// </summary>
    public int ImageDpi { get; set; } = 600;

    /// <summary>
    /// The JPEG quality (0–100) used when images are re-compressed. Defaults to <c>100</c>.
    /// </summary>
    public int ImageQuality { get; set; } = 100;

    /// <summary>
    /// Whether wkhtmltopdf's smart shrinking (fitting the content width to the page) is enabled. Defaults to <c>true</c>.
    /// </summary>
    public bool UseSmartShrinking { get; set; } = true;

    /// <summary>
    /// Whether JavaScript in the HTML is executed before rendering. Defaults to <c>true</c>.
    /// </summary>
    public bool EnableJavaScript { get; set; } = true;

    /// <summary>
    /// Whether images referenced by the HTML are loaded. Defaults to <c>true</c>.
    /// </summary>
    public bool LoadImages { get; set; } = true;

    /// <summary>
    /// Whether background colors and images are printed. Defaults to <c>true</c>.
    /// </summary>
    public bool PrintBackground { get; set; } = true;

    /// <summary>
    /// Whether the CSS <c>print</c> media type is used instead of <c>screen</c>. Defaults to <c>false</c>.
    /// </summary>
    public bool PrintMediaType { get; set; }

    /// <summary>
    /// Whether browser plugins (e.g. Flash) are enabled while rendering. Defaults to <c>false</c>.
    /// </summary>
    public bool EnablePlugins { get; set; }
}

/// <summary>
/// The paper sizes supported by the PDF service V1. Sent to the service as the enum member name.
/// </summary>
public enum PdfSize
{
    /// <summary>ISO A4 (210 × 297 mm). The default.</summary>
    A4,

    /// <summary>ISO A5 (148 × 210 mm).</summary>
    A5,

    /// <summary>ISO A3 (297 × 420 mm).</summary>
    A3,

    /// <summary>ISO A2 (420 × 594 mm).</summary>
    A2,

    /// <summary>ISO A6 (105 × 148 mm).</summary>
    A6,

    /// <summary>US Letter (8.5 × 11 in).</summary>
    Letter
}

/// <summary>
/// The paper orientation for the PDF service V1. Sent to the service as the enum member name.
/// </summary>
public enum PdfOrientation
{
    /// <summary>Portrait (upright) orientation. The default.</summary>
    Portrait,

    /// <summary>Landscape (rotated by 90°) orientation.</summary>
    Landscape
}
