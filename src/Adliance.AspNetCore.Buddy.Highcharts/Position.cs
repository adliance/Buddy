using Newtonsoft.Json;

namespace Adliance.AspNetCore.Buddy.Highcharts;

/// <summary>
/// Position of an element relative to the chart, used for <c>credits.position</c> (see <see cref="Credits.Position"/>).
/// See <see href="https://api.highcharts.com/highcharts/credits.position"/>.
/// </summary>
public class Position
{
    /// <summary>Horizontal alignment: <c>"left"</c>, <c>"center"</c> or <c>"right"</c> (<c>credits.position.align</c>). See <see href="https://api.highcharts.com/highcharts/credits.position.align"/>.</summary>
    [JsonProperty("align")] public string? Align { get; set; }

    /// <summary>Vertical alignment: <c>"top"</c>, <c>"middle"</c> or <c>"bottom"</c> (<c>credits.position.verticalAlign</c>). See <see href="https://api.highcharts.com/highcharts/credits.position.verticalAlign"/>.</summary>
    [JsonProperty("verticalAlign")] public string? VerticalAlign { get; set; }

    /// <summary>Horizontal offset in pixels from the aligned position (<c>credits.position.x</c>). See <see href="https://api.highcharts.com/highcharts/credits.position.x"/>.</summary>
    [JsonProperty("x")] public int? X { get; set; }

    /// <summary>Vertical offset in pixels from the aligned position (<c>credits.position.y</c>). See <see href="https://api.highcharts.com/highcharts/credits.position.y"/>.</summary>
    [JsonProperty("y")] public int? Y { get; set; }
}
