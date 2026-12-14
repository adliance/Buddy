using Newtonsoft.Json;

namespace Adliance.AspNetCore.Buddy.Highcharts;

/// <summary>
/// The series legend, serialized as <c>legend</c>. See <see href="https://api.highcharts.com/highcharts/legend"/>.
/// </summary>
public class Legend
{
    /// <summary>Whether to show the legend (<c>legend.enabled</c>); Highcharts defaults to <c>true</c>. See <see href="https://api.highcharts.com/highcharts/legend.enabled"/>.</summary>
    [JsonProperty("enabled")] public bool? Enabled { get; set; }
}
