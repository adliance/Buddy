using System.Collections.Generic;
using Newtonsoft.Json;

namespace Adliance.AspNetCore.Buddy.Highcharts;

/// <summary>
/// Options for an axis, used for both <c>xAxis</c> (<see cref="Chart.AxisX"/>) and <c>yAxis</c> (<see cref="Chart.AxisY"/>).
/// Property paths below are given for <c>xAxis</c>; the same option exists under <c>yAxis</c>.
/// See <see href="https://api.highcharts.com/highcharts/xAxis"/> and <see href="https://api.highcharts.com/highcharts/yAxis"/>.
/// </summary>
public class Axis
{
    /// <summary>The axis title (<c>xAxis.title</c>). See <see href="https://api.highcharts.com/highcharts/xAxis.title"/>.</summary>
    [JsonProperty("title")] public Title? Title { get; set; }

    /// <summary>
    /// Options for the tick labels (<c>xAxis.labels</c>), e.g. <see cref="Label.Style"/> and <see cref="Label.Align"/>.
    /// The annotation-specific members of <see cref="Label"/> (such as <see cref="Label.Point"/>) do not apply here.
    /// See <see href="https://api.highcharts.com/highcharts/xAxis.labels"/>.
    /// </summary>
    [JsonProperty("labels")] public Label? Labels { get; set; }

    /// <summary>Color of the grid lines, e.g. <c>"#e6e6e6"</c> (<c>xAxis.gridLineColor</c>). See <see href="https://api.highcharts.com/highcharts/xAxis.gridLineColor"/>.</summary>
    [JsonProperty("gridLineColor")] public string? GridLineColor { get; set; }

    /// <summary>
    /// Dash style of the grid lines, e.g. <c>"Solid"</c>, <c>"Dash"</c>, <c>"Dot"</c>, <c>"ShortDash"</c> (<c>xAxis.gridLineDashStyle</c>).
    /// See <see href="https://api.highcharts.com/highcharts/xAxis.gridLineDashStyle"/>.
    /// </summary>
    [JsonProperty("gridLineDashStyle")] public string? GridLineDashStyle { get; set; }

    /// <summary>
    /// Width of the grid lines in pixels (<c>xAxis.gridLineWidth</c>); Highcharts defaults to 0 for the X axis and 1 for the Y axis.
    /// See <see href="https://api.highcharts.com/highcharts/xAxis.gridLineWidth"/>.
    /// </summary>
    [JsonProperty("gridLineWidth")] public double? GridLineWidth { get; set; }

    /// <summary>Width of the tick marks in pixels (<c>xAxis.tickWidth</c>). See <see href="https://api.highcharts.com/highcharts/xAxis.tickWidth"/>.</summary>
    [JsonProperty("tickWidth")] public double? TickWidth { get; set; }

    /// <summary>Width of the axis line in pixels (<c>xAxis.lineWidth</c>). See <see href="https://api.highcharts.com/highcharts/xAxis.lineWidth"/>.</summary>
    [JsonProperty("lineWidth")] public double? LineWidth { get; set; }

    /// <summary>Whether to force the axis to end on a tick (<c>xAxis.endOnTick</c>). See <see href="https://api.highcharts.com/highcharts/xAxis.endOnTick"/>.</summary>
    [JsonProperty("endOnTick")] public bool? EndOnTick { get; set; }

    /// <summary>Whether to force the axis to start on a tick (<c>xAxis.startOnTick</c>). See <see href="https://api.highcharts.com/highcharts/xAxis.startOnTick"/>.</summary>
    [JsonProperty("startOnTick")] public bool? StartOnTick { get; set; }

    /// <summary>
    /// Interval between ticks in axis units (<c>xAxis.tickInterval</c>); for datetime axes this is milliseconds.
    /// When <c>null</c>, Highcharts computes it automatically. See <see href="https://api.highcharts.com/highcharts/xAxis.tickInterval"/>.
    /// </summary>
    [JsonProperty("tickInterval")] public double? TickInterval { get; set; }

    /// <summary>
    /// Maximum value of the axis in axis units (<c>xAxis.max</c>); when <c>null</c>, it is computed from the data.
    /// See <see href="https://api.highcharts.com/highcharts/xAxis.max"/>.
    /// </summary>
    [JsonProperty("max")] public double? Max { get; set; }

    /// <summary>Lines drawn across the plot area at fixed axis values (<c>xAxis.plotLines</c>). See <see href="https://api.highcharts.com/highcharts/xAxis.plotLines"/>.</summary>
    [JsonProperty("plotLines")] public IEnumerable<Plotline>? Plotlines { get; set; }

    /// <summary>Colored bands across the plot area between two axis values (<c>xAxis.plotBands</c>). See <see href="https://api.highcharts.com/highcharts/xAxis.plotBands"/>.</summary>
    [JsonProperty("plotBands")] public IEnumerable<Plotband>? Plotbands { get; set; }
}
