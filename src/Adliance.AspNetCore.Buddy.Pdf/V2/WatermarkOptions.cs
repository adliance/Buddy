namespace Adliance.AspNetCore.Buddy.Pdf.V2;

/// <summary>
/// A watermark stamped onto every page of a PDF, see <see cref="PdfOptions.Watermarks"/> and <see cref="IPdfer.AddWatermark"/>.
/// The HTML is rendered once per page into a box at <see cref="X"/>/<see cref="Y"/>; like header and footer it supports the
/// <c>current-page</c>/<c>total-pages</c> classes and the page-conditional classes <c>only-on-first-page</c>/<c>not-on-first-page</c>.
/// </summary>
/// <remarks>
/// The watermark becomes part of the page content (not a toggleable annotation), but it is no tamper protection.
/// </remarks>
public class WatermarkOptions
{
    /// <summary>
    /// The HTML for the watermark as string. Transparency is not a separate option — control it
    /// directly in this HTML/CSS (e.g. <c>opacity: 0.3</c> on the root element, or <c>rgba()</c>/
    /// <c>hsla()</c> colors), exactly like header/footer/body HTML already work.
    /// </summary>
    public required string Html { get; set; }

    /// <summary>
    /// The horizontal position (px) of the watermark, measured from the page's top-left corner. Defaults to 0.
    /// </summary>
    public int? X { get; set; }

    /// <summary>
    /// The vertical position (px) of the watermark, measured from the page's top-left corner. Defaults to 0.
    /// </summary>
    public int? Y { get; set; }

    /// <summary>
    /// The width (px) of the box the watermark HTML is rendered into. Defaults to the full page width.
    /// </summary>
    public int? Width { get; set; }

    /// <summary>
    /// The height (px) of the box the watermark HTML is rendered into. Defaults to the full page height.
    /// </summary>
    public int? Height { get; set; }
}
