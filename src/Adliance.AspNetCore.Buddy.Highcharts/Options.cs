using Newtonsoft.Json;

namespace Adliance.AspNetCore.Buddy.Highcharts;

/// <summary>
/// General chart options, serialized as the top-level <c>chart</c> object (see <see cref="Chart.Options"/>).
/// See <see href="https://api.highcharts.com/highcharts/chart"/>.
/// </summary>
public class Options
{
    /// <summary>
    /// Default series type for all series, e.g. <c>"line"</c>, <c>"spline"</c>, <c>"column"</c>, <c>"bar"</c>, <c>"area"</c>, <c>"pie"</c> (<c>chart.type</c>).
    /// Highcharts defaults to <c>"line"</c>. See <see href="https://api.highcharts.com/highcharts/chart.type"/>.
    /// </summary>
    [JsonProperty("type")] public string? Type { get; set; }

    /// <summary>
    /// Whether to animate redraws (<c>chart.animation</c>). Set to <c>false</c> for static/exported charts.
    /// See <see href="https://api.highcharts.com/highcharts/chart.animation"/>.
    /// </summary>
    [JsonProperty("animation")] public bool? Animation { get; set; }

    /// <summary>
    /// Enables mouse zooming along an axis: <c>"x"</c>, <c>"y"</c> or <c>"xy"</c> (<c>chart.zoomType</c>; deprecated in newer
    /// Highcharts versions in favor of <c>chart.zooming.type</c>). See <see href="https://api.highcharts.com/highcharts/chart.zoomType"/>.
    /// </summary>
    [JsonProperty("zoomType")] public string? ZoomType { get; set; }

    /// <summary>
    /// Explicit chart width in pixels (<c>chart.width</c>). When <c>null</c>, Highcharts uses the container width.
    /// See <see href="https://api.highcharts.com/highcharts/chart.width"/>.
    /// </summary>
    [JsonProperty("width")] public int? Width { get; set; }

    /// <summary>
    /// Explicit chart height in pixels (<c>chart.height</c>). When <c>null</c>, Highcharts uses the container height (or 400 px).
    /// See <see href="https://api.highcharts.com/highcharts/chart.height"/>.
    /// </summary>
    [JsonProperty("height")] public int? Height { get; set; }

    /// <summary>Space in pixels between the right edge of the chart and its content (<c>chart.spacingRight</c>). See <see href="https://api.highcharts.com/highcharts/chart.spacingRight"/>.</summary>
    [JsonProperty("spacingRight")] public int? SpacingRight { get; set; }

    /// <summary>Space in pixels between the top edge of the chart and its content (<c>chart.spacingTop</c>). See <see href="https://api.highcharts.com/highcharts/chart.spacingTop"/>.</summary>
    [JsonProperty("spacingTop")] public int? SpacingTop { get; set; }

    /// <summary>Space in pixels between the left edge of the chart and its content (<c>chart.spacingLeft</c>). See <see href="https://api.highcharts.com/highcharts/chart.spacingLeft"/>.</summary>
    [JsonProperty("spacingLeft")] public int? SpacingLeft { get; set; }

    /// <summary>Space in pixels between the bottom edge of the chart and its content (<c>chart.spacingBottom</c>). See <see href="https://api.highcharts.com/highcharts/chart.spacingBottom"/>.</summary>
    [JsonProperty("spacingBottom")] public int? SpacingBottom { get; set; }

    /// <summary>CSS styles for the whole chart, e.g. the font family (<c>chart.style</c>). See <see href="https://api.highcharts.com/highcharts/chart.style"/>.</summary>
    [JsonProperty("style")] public Style? Style { get; set; }

    /// <summary>Options for the "Reset zoom" button shown after zooming (<c>chart.resetZoomButton</c>). See <see href="https://api.highcharts.com/highcharts/chart.resetZoomButton"/>.</summary>
    [JsonProperty("resetZoomButton")] public ResetZoomButtonSettings? ResetZoomButton { get; set; }

    /// <summary>
    /// Options for the "Reset zoom" button, serialized as <c>chart.resetZoomButton</c>.
    /// See <see href="https://api.highcharts.com/highcharts/chart.resetZoomButton"/>.
    /// </summary>
    public class ResetZoomButtonSettings
    {
        /// <summary>
        /// SVG attributes and styles of the button, including hover state (<c>chart.resetZoomButton.theme</c>).
        /// See <see href="https://api.highcharts.com/highcharts/chart.resetZoomButton.theme"/>.
        /// </summary>
        [JsonProperty("theme")] public Theme? Theme { get; set; }
    }
}
