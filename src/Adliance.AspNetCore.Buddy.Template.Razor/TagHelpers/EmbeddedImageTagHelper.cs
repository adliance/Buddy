using System;
using System.IO;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Mvc.Razor.TagHelpers;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Adliance.AspNetCore.Buddy.Template.Razor.TagHelpers;

/// <summary>
/// <see cref="ITagHelper"/> implementation targeting <c>&lt;eimg src="~/..."&gt;</c> elements: renders an <c>&lt;img&gt;</c> tag whose
/// image is embedded as base64 data URI, so it shows up in emails and PDFs without loading external resources.
/// Enable it with <c>@addTagHelper *, Adliance.AspNetCore.Buddy.Template.Razor</c>.
/// </summary>
/// <remarks>
/// Only application-relative URLs (starting with <c>~/</c>) are embedded; the file is read from <c>wwwroot{url}</c> relative to the
/// current working directory. The MIME type is <c>image/svg+xml</c> for <c>.svg</c> files and <c>image/gif</c> for everything else.
/// Any error (e.g. file not found) is swallowed and the <c>src</c> attribute is left unchanged.
/// </remarks>
/// <example>
/// <code>
/// &lt;eimg src="~/images/logo.png" alt="Logo" /&gt;
/// </code>
/// </example>
[HtmlTargetElement("eimg", Attributes = SrcAttributeName)]
public class EmbeddedImageTagHelper : UrlResolutionTagHelper
{
    private const string SrcAttributeName = "src";

    // ReSharper disable once UnusedAutoPropertyAccessor.Global
    /// <summary>
    /// Source of the image.
    /// </summary>
    /// <remarks>
    /// Replaced by a <c>data:</c> URI if the image could be embedded, otherwise passed through unchanged.
    /// </remarks>
    [HtmlAttributeName(SrcAttributeName)]
    public string? Source { get; set; }

    /// <summary>
    /// Creates a new <see cref="EmbeddedImageTagHelper"/>.
    /// </summary>
    /// <param name="htmlEncoder">The <see cref="HtmlEncoder"/> to use.</param>
    /// <param name="urlHelperFactory">The <see cref="IUrlHelperFactory"/>.</param>
    public EmbeddedImageTagHelper(
        HtmlEncoder htmlEncoder,
        IUrlHelperFactory urlHelperFactory)
        : base(urlHelperFactory, htmlEncoder)
    {
    }

    /// <inheritdoc />
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        ArgumentNullException.ThrowIfNull(context);

        ArgumentNullException.ThrowIfNull(output);

        try
        {
            if (Source != null)
            {
                if (TryResolveUrl(Source, out string? resolvedUrl))
                {
                    if (resolvedUrl != null)
                    {
                        var base64 = GetBase64StringForImage(BuildImagePath(resolvedUrl));
                        output.Attributes.SetAttribute(SrcAttributeName,
                            $"data:{GetDataPartForImage(resolvedUrl)};base64,{base64}");
                    }
                }
            }
        }
        catch
        {
            // ignored
        }

        output.TagName = "img";
        output.TagMode = TagMode.SelfClosing;
    }

    /// <summary>
    /// Maps an application-relative URL (e.g. <c>/images/logo.png</c>) to the file path <c>wwwroot/images/logo.png</c>,
    /// relative to the current working directory.
    /// </summary>
    /// <param name="url">The resolved URL, starting with <c>/</c>.</param>
    /// <returns>The relative file path.</returns>
    public static string BuildImagePath(string url) => $"wwwroot{url}";

    /// <summary>
    /// Reads the file at <paramref name="imgPath"/> and returns its content base64 encoded.
    /// </summary>
    /// <param name="imgPath">The path of the image file.</param>
    /// <returns>The base64 encoded file content.</returns>
    /// <exception cref="IOException">The file cannot be read (e.g. <see cref="FileNotFoundException"/>).</exception>
    public static string GetBase64StringForImage(string imgPath)
    {
        var imageBytes = File.ReadAllBytes(imgPath);
        return Convert.ToBase64String(imageBytes);
    }

    /// <summary>
    /// Returns the MIME type used in the data URI: <c>image/svg+xml</c> for <c>.svg</c> files (case-insensitive), otherwise <c>image/gif</c>
    /// (also for PNG and JPEG files; browsers usually still display them).
    /// </summary>
    /// <param name="imgPath">The path or URL of the image; only its extension is used.</param>
    /// <returns>The MIME type.</returns>
    public static string GetDataPartForImage(string imgPath)
    {
        return Path.GetExtension(imgPath).Equals(".svg", StringComparison.InvariantCultureIgnoreCase)
            ? "image/svg+xml"
            : "image/gif";
    }
}
