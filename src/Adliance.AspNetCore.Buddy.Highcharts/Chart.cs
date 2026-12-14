using System.Collections.Generic;
using Newtonsoft.Json;

namespace Adliance.AspNetCore.Buddy.Highcharts;

/// <summary>
/// Root Highcharts configuration object (the object passed to <c>Highcharts.chart(container, options)</c>).
/// Serialize it with <see cref="Extensions.ChartExtensions.ToJson(Chart, Formatting)"/> or send it to the export server
/// via <see cref="HighchartsServerParameter.Chart"/>. All properties are optional; <c>null</c> properties are omitted from
/// the JSON, so Highcharts' own defaults apply. See <see href="https://api.highcharts.com/highcharts/"/>.
/// </summary>
public class Chart
{
    /// <summary>
    /// General chart options such as chart type, size and spacing. Serialized as <c>chart</c> (note the different C# name).
    /// See <see href="https://api.highcharts.com/highcharts/chart"/>.
    /// </summary>
    [JsonProperty("chart")] public Options? Options { get; set; }

    /// <summary>The main chart title (<c>title</c>). See <see href="https://api.highcharts.com/highcharts/title"/>.</summary>
    [JsonProperty("title")] public Title? Title { get; set; }

    /// <summary>
    /// The credits label in the lower right corner, by default "Highcharts.com" (<c>credits</c>).
    /// See <see href="https://api.highcharts.com/highcharts/credits"/>.
    /// </summary>
    [JsonProperty("credits")] public Credits? Credits { get; set; }

    /// <summary>The client-side exporting module options (<c>exporting</c>). See <see href="https://api.highcharts.com/highcharts/exporting"/>.</summary>
    [JsonProperty("exporting")] public Exporting? Exporting { get; set; }

    /// <summary>The series legend (<c>legend</c>). See <see href="https://api.highcharts.com/highcharts/legend"/>.</summary>
    [JsonProperty("legend")] public Legend? Legend { get; set; }

    /// <summary>The tooltip shown when hovering points (<c>tooltip</c>). See <see href="https://api.highcharts.com/highcharts/tooltip"/>.</summary>
    [JsonProperty("tooltip")] public Tooltip? Tooltip { get; set; }

    /// <summary>
    /// The X axis (<c>xAxis</c>). Only a single X axis is supported; it is serialized as an object, not an array.
    /// See <see href="https://api.highcharts.com/highcharts/xAxis"/>.
    /// </summary>
    [JsonProperty("xAxis")] public Axis? AxisX { get; set; }

    /// <summary>
    /// The Y axis (<c>yAxis</c>). Only a single Y axis is supported; it is serialized as an object, not an array.
    /// See <see href="https://api.highcharts.com/highcharts/yAxis"/>.
    /// </summary>
    [JsonProperty("yAxis")] public Axis? AxisY { get; set; }

    /// <summary>
    /// Default options applied to all series or to all series of a given type (<c>plotOptions</c>).
    /// See <see href="https://api.highcharts.com/highcharts/plotOptions"/>.
    /// </summary>
    [JsonProperty("plotOptions")] public PlotOptions? PlotOptions { get; set; }

    /// <summary>The data series to plot (<c>series</c>). See <see href="https://api.highcharts.com/highcharts/series"/>.</summary>
    [JsonProperty("series")] public IEnumerable<Series>? Series { get; set; }

    /// <summary>
    /// Annotations drawn on top of the chart (<c>annotations</c>). Requires the Highcharts <c>annotations</c> module to be loaded,
    /// e.g. via <see cref="HighchartsServerParameter.ResourcesParameter.Files"/> when rendering on the export server.
    /// See <see href="https://api.highcharts.com/highcharts/annotations"/>.
    /// </summary>
    [JsonProperty("annotations")] public IEnumerable<Annotation>? Annotations { get; set; }
}
