using System.Collections.Generic;
using Newtonsoft.Json;

namespace Adliance.AspNetCore.Buddy.Highcharts;

/// <summary>
/// A data series, serialized as an element of the top-level <c>series</c> array (see <see cref="Chart.Series"/>).
/// See <see href="https://api.highcharts.com/highcharts/series"/>.
/// </summary>
public class Series
{
    /// <summary>Name of the series as shown in the legend and tooltip (<c>series.name</c>). See <see href="https://api.highcharts.com/highcharts/series.line.name"/>.</summary>
    [JsonProperty("name")] public string? Name { get; set; }

    /// <summary>Main color of the series, e.g. <c>"#2f7ed8"</c> (<c>series.color</c>). See <see href="https://api.highcharts.com/highcharts/plotOptions.series.color"/>.</summary>
    [JsonProperty("color")] public string? Color { get; set; }

    /// <summary>
    /// Series type, e.g. <c>"line"</c>, <c>"spline"</c>, <c>"column"</c>, <c>"area"</c> (<c>series.type</c>). When <c>null</c>, <see cref="Options.Type"/> is used.
    /// See <see href="https://api.highcharts.com/highcharts/series.line.type"/>.
    /// </summary>
    [JsonProperty("type")] public string? Type { get; set; }

    /// <summary>
    /// Dash style of the series line, e.g. <c>"Solid"</c>, <c>"Dash"</c>, <c>"Dot"</c>, <c>"ShortDash"</c> (<c>series.dashStyle</c>).
    /// See <see href="https://api.highcharts.com/highcharts/plotOptions.series.dashStyle"/>.
    /// </summary>
    [JsonProperty("dashStyle")] public string? DashStyle { get; set; }

    /// <summary>Width of the series line in pixels (<c>series.lineWidth</c>). See <see href="https://api.highcharts.com/highcharts/plotOptions.series.lineWidth"/>.</summary>
    [JsonProperty("lineWidth")] public double? LineWidth { get; set; }

    /// <summary>Point markers for this series (<c>series.marker</c>). See <see href="https://api.highcharts.com/highcharts/plotOptions.series.marker"/>.</summary>
    [JsonProperty("marker")] public Marker? Marker { get; set; }

    /// <summary>
    /// Maximum number of points before Highcharts switches to a faster mode that only accepts numeric/array points (<c>series.turboThreshold</c>,
    /// Highcharts default 1000). Since <see cref="Data"/> always serializes points as objects, raise this (or set 0 to disable) for larger series.
    /// See <see href="https://api.highcharts.com/highcharts/plotOptions.series.turboThreshold"/>.
    /// </summary>
    [JsonProperty("turboThreshold")] public int? TurboThreshold { get; set; }

    /// <summary>The data points of the series, each serialized as an object (<c>series.data</c>). See <see href="https://api.highcharts.com/highcharts/series.line.data"/>.</summary>
    [JsonProperty("data")] public IEnumerable<DataPoint>? Data { get; set; }
}

/// <summary>
/// A single data point, serialized as an object element of <c>series.data</c> (see <see cref="Series.Data"/>).
/// See <see href="https://api.highcharts.com/highcharts/series.line.data"/>.
/// </summary>
public class DataPoint
{
    /// <summary>Creates an empty data point; set <see cref="X"/>, <see cref="Y"/> etc. afterwards.</summary>
    public DataPoint() { }

    /// <summary>Creates a data point at the given position.</summary>
    /// <param name="x">X value in axis units, see <see cref="X"/>.</param>
    /// <param name="y">Y value in axis units, see <see cref="Y"/>.</param>
    /// <param name="name">Optional point name, see <see cref="Name"/>.</param>
    /// <param name="marker">Optional per-point marker, see <see cref="Marker"/>.</param>
    public DataPoint(double x, double y, string? name = null, Marker? marker = null)
    {
        X = x;
        Y = y;
        Name = name;
        Marker = marker;
    }

    /// <summary>Name of the point, shown in the tooltip and used for category/pie labels (<c>series.data.name</c>). See <see href="https://api.highcharts.com/highcharts/series.line.data.name"/>.</summary>
    [JsonProperty("name")] public string? Name { get; set; }

    /// <summary>
    /// X value of the point in axis units (<c>series.data.x</c>); for datetime axes, milliseconds since the Unix epoch (UTC).
    /// See <see href="https://api.highcharts.com/highcharts/series.line.data.x"/>.
    /// </summary>
    [JsonProperty("x")] public double? X { get; set; }

    /// <summary>Y value of the point in axis units (<c>series.data.y</c>). See <see href="https://api.highcharts.com/highcharts/series.line.data.y"/>.</summary>
    [JsonProperty("y")] public double? Y { get; set; }

    /// <summary>Marker options for this point only, overriding <see cref="Series.Marker"/> (<c>series.data.marker</c>). See <see href="https://api.highcharts.com/highcharts/series.line.data.marker"/>.</summary>
    [JsonProperty("marker")] public Marker? Marker { get; set; }
}
