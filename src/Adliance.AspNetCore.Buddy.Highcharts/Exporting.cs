using Newtonsoft.Json;

namespace Adliance.AspNetCore.Buddy.Highcharts;

/// <summary>
/// Options for the client-side Highcharts exporting module (the context menu button), serialized as <c>exporting</c>.
/// This is unrelated to <see cref="HighchartsServer"/>. See <see href="https://api.highcharts.com/highcharts/exporting"/>.
/// </summary>
public class Exporting
{
    /// <summary>
    /// Whether to show the export context menu button (<c>exporting.enabled</c>); Highcharts defaults to <c>true</c> when the
    /// exporting module is loaded. See <see href="https://api.highcharts.com/highcharts/exporting.enabled"/>.
    /// </summary>
    [JsonProperty("enabled")] public bool? Enabled { get; set; }
}
