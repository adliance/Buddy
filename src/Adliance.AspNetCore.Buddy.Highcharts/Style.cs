using Newtonsoft.Json;

namespace Adliance.AspNetCore.Buddy.Highcharts;

/// <summary>
/// A CSS style object, serialized as the <c>style</c> option of various elements (e.g. <c>chart.style</c>, <c>title.style</c>,
/// <c>credits.style</c>, <c>xAxis.labels.style</c>). Property names map to the camel-cased CSS properties Highcharts accepts.
/// See <see href="https://api.highcharts.com/class-reference/Highcharts.CSSObject"/>.
/// </summary>
public class Style
{
    /// <summary>CSS font size including the unit, e.g. <c>"12px"</c> or <c>"0.8em"</c> (<c>fontSize</c>).</summary>
    [JsonProperty("fontSize")] public string? FontSize { get; set; }

    /// <summary>CSS font family, e.g. <c>"Arial, sans-serif"</c> (<c>fontFamily</c>).</summary>
    [JsonProperty("fontFamily")] public string? FontFamily { get; set; }

    /// <summary>CSS text color, e.g. <c>"#333333"</c> (<c>color</c>).</summary>
    [JsonProperty("color")] public string? Color { get; set; }

    /// <summary>CSS cursor shown when hovering the element, e.g. <c>"pointer"</c> (<c>cursor</c>).</summary>
    [JsonProperty("cursor")] public string? Cursor { get; set; }
}
