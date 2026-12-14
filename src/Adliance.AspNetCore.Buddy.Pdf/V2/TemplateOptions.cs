using System.Text.Json.Serialization;

namespace Adliance.AspNetCore.Buddy.Pdf.V2;

/// <summary>
/// Options for <see cref="IPdfer.TemplateToPdf"/>. Extends <see cref="PdfOptions"/>; there,
/// <see cref="PdfOptions.HeaderHtml"/> and <see cref="PdfOptions.FooterHtml"/> are Handlebars templates rendered with
/// <see cref="HeaderModel"/> and <see cref="FooterModel"/>, and <see cref="PdfOptions.Watermarks"/> may contain
/// <see cref="TemplateWatermarkOptions"/>.
/// </summary>
public class TemplateOptions : PdfOptions
{
    /// <summary>
    /// Optional JavaScript executed on the PDF service to transform the body model before the template is rendered.
    /// <c>null</c> (default) uses the model as-is.
    /// </summary>
    [JsonPropertyName("js")] public string? JavaScript { get; set; }

    /// <summary>
    /// Optional JavaScript to transform <see cref="HeaderModel"/> before the header template is rendered.
    /// </summary>
    [JsonPropertyName("header_js")] public string? HeaderJavaScript { get; set; }

    /// <summary>
    /// Optional JavaScript to transform <see cref="FooterModel"/> before the footer template is rendered.
    /// </summary>
    [JsonPropertyName("footer_js")] public string? FooterJavaScript { get; set; }

    /// <summary>
    /// The model for the header template in <see cref="PdfOptions.HeaderHtml"/>. Serialized to JSON.
    /// </summary>
    [JsonPropertyName("header_model")] public object? HeaderModel { get; set; }

    /// <summary>
    /// The model for the footer template in <see cref="PdfOptions.FooterHtml"/>. Serialized to JSON.
    /// </summary>
    [JsonPropertyName("footer_model")] public object? FooterModel { get; set; }
}
