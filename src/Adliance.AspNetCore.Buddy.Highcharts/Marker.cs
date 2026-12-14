using Newtonsoft.Json;

namespace Adliance.AspNetCore.Buddy.Highcharts;

/// <summary>
/// Point marker options, serialized as <c>marker</c> on a series (<see cref="Series.Marker"/>), a single data point
/// (<see cref="DataPoint.Marker"/>) or plot options (<see cref="PlotOptions.SplinePlotOptions.Marker"/>).
/// See <see href="https://api.highcharts.com/highcharts/plotOptions.series.marker"/>.
/// </summary>
public class Marker
{
    /// <summary>
    /// Whether to draw markers (<c>marker.enabled</c>). When <c>null</c>, Highcharts shows markers only if the points are not too dense
    /// (see <see cref="EnabledTreshold"/>). See <see href="https://api.highcharts.com/highcharts/plotOptions.series.marker.enabled"/>.
    /// </summary>
    [JsonProperty("enabled")] public bool? Enabled { get; set; }

    /// <summary>
    /// Marker shape: <c>"circle"</c>, <c>"square"</c>, <c>"diamond"</c>, <c>"triangle"</c>, <c>"triangle-down"</c>, or an image as <c>"url(...)"</c>
    /// (<c>marker.symbol</c>). See <see href="https://api.highcharts.com/highcharts/plotOptions.series.marker.symbol"/>.
    /// </summary>
    [JsonProperty("symbol")] public string? Symbol { get; set; }

    /// <summary>Radius of the marker in pixels (<c>marker.radius</c>). See <see href="https://api.highcharts.com/highcharts/plotOptions.series.marker.radius"/>.</summary>
    [JsonProperty("radius")] public double? Radius { get; set; }

    /// <summary>Width of the marker outline in pixels (<c>marker.lineWidth</c>). See <see href="https://api.highcharts.com/highcharts/plotOptions.series.marker.lineWidth"/>.</summary>
    [JsonProperty("lineWidth")] public double? LineWidth { get; set; }

    /// <summary>Color of the marker outline (<c>marker.lineColor</c>). See <see href="https://api.highcharts.com/highcharts/plotOptions.series.marker.lineColor"/>.</summary>
    [JsonProperty("lineColor")] public string? LineColor { get; set; }

    /// <summary>
    /// Serialized as <c>marker.color</c>. Note that Highcharts documents the marker fill as <c>marker.fillColor</c>, which this class
    /// does not expose; to color a marker, set <see cref="Series.Color"/> or <see cref="LineColor"/>.
    /// </summary>
    [JsonProperty("color")] public string? Color { get; set; }

    /// <summary>
    /// Minimum average distance in pixels between points for markers to be shown automatically when <see cref="Enabled"/> is not set
    /// (<c>marker.enabledThreshold</c>; the C# name is misspelled). See <see href="https://api.highcharts.com/highcharts/plotOptions.series.marker.enabledThreshold"/>.
    /// </summary>
    [JsonProperty("enabledThreshold")] public double? EnabledTreshold { get; set; }
}
