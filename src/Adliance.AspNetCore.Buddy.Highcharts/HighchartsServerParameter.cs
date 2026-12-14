using Newtonsoft.Json;

namespace Adliance.AspNetCore.Buddy.Highcharts;

/// <summary>
/// Request body for the Highcharts Export Server, sent by <see cref="HighchartsServer.Render"/>.
/// Serialized with <see cref="Extensions.ChartExtensions.ToJson(HighchartsServerParameter, Formatting)"/>; <c>null</c> properties are omitted.
/// See <see href="https://github.com/highcharts/node-export-server"/>.
/// </summary>
public class HighchartsServerParameter
{
    /// <summary>The chart configuration to render, serialized as <c>infile</c>. Defaults to an empty <see cref="Highcharts.Chart"/>.</summary>
    [JsonProperty("infile")] public Chart? Chart { get; set; } = new Chart();

    /// <summary>
    /// Output format, serialized as <c>type</c>: <c>"png"</c>, <c>"jpeg"</c>, <c>"pdf"</c> or <c>"svg"</c>. Defaults to <c>"png"</c>.
    /// </summary>
    [JsonProperty("type")] public string? Format { get; set; } = "png";

    /// <summary>Width of the exported chart in pixels, serialized as <c>width</c>. When <c>null</c>, the server uses the chart's own width.</summary>
    [JsonProperty("width")] public int? Width { get; set; }

    /// <summary>
    /// Scale factor applied to the output, serialized as <c>scale</c>; e.g. 2 doubles the pixel resolution of raster output
    /// without changing font sizes or line widths. When <c>null</c>, the server default is used.
    /// </summary>
    [JsonProperty("scale")] public double? Scale { get; set; }

    /// <summary>
    /// JavaScript function source executed by the export server once the chart is created, e.g. <c>"function (chart) { ... }"</c>,
    /// serialized as <c>callback</c>. Sent verbatim; it is not wrapped or validated.
    /// </summary>
    [JsonProperty("callback")] public string? Callback { get; set; }

    /// <summary>
    /// Additional scripts/styles the export server loads before rendering, serialized as <c>resources</c>.
    /// Never <c>null</c> by default, so an empty <c>"resources": {}</c> object is always sent.
    /// </summary>
    [JsonProperty("resources")] public ResourcesParameter Resources { get; set; } = new ResourcesParameter();

    /// <summary>
    /// Additional resources for the export server, serialized as <c>resources</c>. Use it to load Highcharts modules that the
    /// chart needs, e.g. the <c>annotations</c> module for <see cref="Highcharts.Chart.Annotations"/>.
    /// </summary>
    public class ResourcesParameter
    {
        /// <summary>
        /// File(s) to load, e.g. <c>"https://cdnjs.cloudflare.com/ajax/libs/highcharts/8.1.0/modules/annotations.js"</c>,
        /// serialized as <c>resources.files</c>. Passed through as-is.
        /// </summary>
        [JsonProperty("files")] public string? Files { get; set; }

        /// <summary>Inline CSS to inject into the rendering page, serialized as <c>resources.css</c>.</summary>
        [JsonProperty("css")] public string? Css { get; set; }

        /// <summary>
        /// Inline JavaScript to inject into the rendering page. Serialized as <c>resources.Js</c> (capital <c>J</c>), whereas the
        /// export server documents the key as <c>js</c>, so the server may ignore it.
        /// </summary>
        [JsonProperty("Js")] public string? JavaScript { get; set; }
    }
}
