using Newtonsoft.Json;

namespace Adliance.AspNetCore.Buddy.Highcharts;

/// <summary>
/// The credits label, by default "Highcharts.com" in the lower right corner, serialized as <c>credits</c>.
/// See <see href="https://api.highcharts.com/highcharts/credits"/>.
/// </summary>
public class Credits
{
    /// <summary>Whether to show the credits label (<c>credits.enabled</c>); Highcharts defaults to <c>true</c>. See <see href="https://api.highcharts.com/highcharts/credits.enabled"/>.</summary>
    [JsonProperty("enabled")] public bool? Enabled { get; set; }

    /// <summary>The text of the credits label (<c>credits.text</c>). See <see href="https://api.highcharts.com/highcharts/credits.text"/>.</summary>
    [JsonProperty("text")] public string? Text { get; set; }

    /// <summary>The URL the credits label links to (<c>credits.href</c>). See <see href="https://api.highcharts.com/highcharts/credits.href"/>.</summary>
    [JsonProperty("href")] public string? Href { get; set; }

    /// <summary>CSS styles for the credits label (<c>credits.style</c>). See <see href="https://api.highcharts.com/highcharts/credits.style"/>.</summary>
    [JsonProperty("style")] public Style? Style { get; set; }

    /// <summary>Position of the credits label (<c>credits.position</c>). See <see href="https://api.highcharts.com/highcharts/credits.position"/>.</summary>
    [JsonProperty("position")] public Position? Position { get; set; }
}
