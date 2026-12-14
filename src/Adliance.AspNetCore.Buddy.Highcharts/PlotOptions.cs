using Newtonsoft.Json;

namespace Adliance.AspNetCore.Buddy.Highcharts;

/// <summary>
/// Default options for series, serialized as <c>plotOptions</c> (see <see cref="Chart.PlotOptions"/>).
/// See <see href="https://api.highcharts.com/highcharts/plotOptions"/>.
/// </summary>
public class PlotOptions
{
    /// <summary>Options applied to all series regardless of type (<c>plotOptions.series</c>). See <see href="https://api.highcharts.com/highcharts/plotOptions.series"/>.</summary>
    [JsonProperty("series")] public SeriesPlotOptions? Series { get; set; }

    /// <summary>Options applied to all series of type <c>spline</c> (<c>plotOptions.spline</c>). See <see href="https://api.highcharts.com/highcharts/plotOptions.spline"/>.</summary>
    [JsonProperty("spline")] public SplinePlotOptions? Spline { get; set; }

    /// <summary>
    /// Options for all series, serialized as <c>plotOptions.series</c>. See <see href="https://api.highcharts.com/highcharts/plotOptions.series"/>.
    /// </summary>
    public class SeriesPlotOptions
    {
        /// <summary>
        /// Whether to animate the initial series rendering (<c>plotOptions.series.animation</c>). Set to <c>false</c> for static/exported charts.
        /// See <see href="https://api.highcharts.com/highcharts/plotOptions.series.animation"/>.
        /// </summary>
        [JsonProperty("animation")] public bool? Animation { get; set; }

        /// <summary>
        /// Whether the hover state and tooltip stick to a series until the mouse hovers another one (<c>plotOptions.series.stickyTracking</c>).
        /// See <see href="https://api.highcharts.com/highcharts/plotOptions.series.stickyTracking"/>.
        /// </summary>
        [JsonProperty("stickyTracking")] public bool? StickyTracking { get; set; }

        /// <summary>Hover and inactive state options (<c>plotOptions.series.states</c>). See <see href="https://api.highcharts.com/highcharts/plotOptions.series.states"/>.</summary>
        [JsonProperty("states")] public States? States { get; set; }
    }

    /// <summary>
    /// Options for spline series, serialized as <c>plotOptions.spline</c>. See <see href="https://api.highcharts.com/highcharts/plotOptions.spline"/>.
    /// </summary>
    public class SplinePlotOptions
    {
        /// <summary>
        /// Whether mouse events (hover, tooltip) are tracked for spline series (<c>plotOptions.spline.enableMouseTracking</c>).
        /// See <see href="https://api.highcharts.com/highcharts/plotOptions.spline.enableMouseTracking"/>.
        /// </summary>
        [JsonProperty("enableMouseTracking")] public bool? EnableMouseTracking { get; set; }

        /// <summary>Point markers for spline series (<c>plotOptions.spline.marker</c>). See <see href="https://api.highcharts.com/highcharts/plotOptions.spline.marker"/>.</summary>
        [JsonProperty("marker")] public Marker? Marker { get; set; }
    }
}
