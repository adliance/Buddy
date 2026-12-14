using Newtonsoft.Json;

namespace Adliance.AspNetCore.Buddy.Highcharts;

/// <summary>
/// A line drawn across the plot area at a fixed axis value, serialized as an element of <c>xAxis.plotLines</c> / <c>yAxis.plotLines</c>.
/// See <see href="https://api.highcharts.com/highcharts/xAxis.plotLines"/>.
/// </summary>
public class Plotline
{
    /// <summary>Color of the line, e.g. <c>"#ff0000"</c> (<c>xAxis.plotLines.color</c>). See <see href="https://api.highcharts.com/highcharts/xAxis.plotLines.color"/>.</summary>
    [JsonProperty("color")] public string? Color { get; set; }

    /// <summary>Width of the line in pixels (<c>xAxis.plotLines.width</c>). See <see href="https://api.highcharts.com/highcharts/xAxis.plotLines.width"/>.</summary>
    [JsonProperty("width")] public double? Width { get; set; }

    /// <summary>Position of the line in axis units (<c>xAxis.plotLines.value</c>). See <see href="https://api.highcharts.com/highcharts/xAxis.plotLines.value"/>.</summary>
    [JsonProperty("value")] public double? Value { get; set; }
}
