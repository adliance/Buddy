using Newtonsoft.Json;

namespace Adliance.AspNetCore.Buddy.Highcharts;

/// <summary>
/// A colored band across the plot area between two axis values, serialized as an element of <c>xAxis.plotBands</c> / <c>yAxis.plotBands</c>.
/// See <see href="https://api.highcharts.com/highcharts/xAxis.plotBands"/>.
/// </summary>
public class Plotband
{
    /// <summary>Fill color of the band, e.g. <c>"rgba(68, 170, 213, 0.2)"</c> (<c>xAxis.plotBands.color</c>). See <see href="https://api.highcharts.com/highcharts/xAxis.plotBands.color"/>.</summary>
    [JsonProperty("color")] public string? Color { get; set; }

    /// <summary>Start of the band in axis units (<c>xAxis.plotBands.from</c>). See <see href="https://api.highcharts.com/highcharts/xAxis.plotBands.from"/>.</summary>
    [JsonProperty("from")] public double? From { get; set; }

    /// <summary>End of the band in axis units (<c>xAxis.plotBands.to</c>). See <see href="https://api.highcharts.com/highcharts/xAxis.plotBands.to"/>.</summary>
    [JsonProperty("to")] public double? To { get; set; }

    /// <summary>
    /// Text label for the band (<c>xAxis.plotBands.label</c>), typically using <see cref="Label.Text"/>, <see cref="Label.Style"/> and <see cref="Label.Align"/>.
    /// See <see href="https://api.highcharts.com/highcharts/xAxis.plotBands.label"/>.
    /// </summary>
    [JsonProperty("label")] public Label? Label { get; set; }
}
