using System.Collections.Generic;
using Newtonsoft.Json;

namespace Adliance.AspNetCore.Buddy.Highcharts;

/// <summary>
/// The tooltip shown when hovering a point, serialized as <c>tooltip</c>. See <see href="https://api.highcharts.com/highcharts/tooltip"/>.
/// </summary>
public class Tooltip
{
    /// <summary>Whether to show tooltips (<c>tooltip.enabled</c>); Highcharts defaults to <c>true</c>. See <see href="https://api.highcharts.com/highcharts/tooltip.enabled"/>.</summary>
    [JsonProperty("enabled")] public bool? Enabled { get; set; }

    /// <summary>
    /// Crosshairs for the X and Y axis as a two-element array, e.g. <c>[true, false]</c> (<c>tooltip.crosshairs</c>).
    /// This is a legacy Highcharts option; current Highcharts versions configure crosshairs on the axis (<c>xAxis.crosshair</c>).
    /// </summary>
    [JsonProperty("crosshairs")] public IEnumerable<bool>? Crosshairs { get; set; }

    /// <summary>
    /// Proximity in pixels within which the mouse snaps to a point (<c>tooltip.snap</c>).
    /// See <see href="https://api.highcharts.com/highcharts/tooltip.snap"/>.
    /// </summary>
    [JsonProperty("snap")] public int? Snap { get; set; }
}
