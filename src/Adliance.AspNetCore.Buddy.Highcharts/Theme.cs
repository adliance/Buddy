using Newtonsoft.Json;

namespace Adliance.AspNetCore.Buddy.Highcharts;

/// <summary>
/// SVG attributes and styles of a button, used for <c>chart.resetZoomButton.theme</c> (see <see cref="Options.ResetZoomButtonSettings.Theme"/>).
/// See <see href="https://api.highcharts.com/highcharts/chart.resetZoomButton.theme"/>.
/// </summary>
public class Theme
{
    /// <summary>Background fill color of the button (<c>fill</c>).</summary>
    [JsonProperty("fill")] public string? Fill { get; set; }

    /// <summary>CSS styles for the button text (<c>style</c>).</summary>
    [JsonProperty("style")] public Style? Style { get; set; }

    /// <summary>Border (stroke) color of the button (<c>stroke</c>).</summary>
    [JsonProperty("stroke")] public string? Stroke { get; set; }

    /// <summary>Corner radius of the button in pixels (<c>r</c>).</summary>
    [JsonProperty("r")] public int? R { get; set; }

    /// <summary>Attributes for interaction states of the button, e.g. <see cref="States.Hover"/> (<c>states</c>).</summary>
    [JsonProperty("states")] public States? States { get; set; }
}
