using Newtonsoft.Json;

namespace Adliance.AspNetCore.Buddy.Highcharts;

/// <summary>
/// A title, used both for the chart title (<c>title</c>, see <see cref="Chart.Title"/>) and for axis titles
/// (<c>xAxis.title</c> / <c>yAxis.title</c>, see <see cref="Axis.Title"/>).
/// See <see href="https://api.highcharts.com/highcharts/title"/> and <see href="https://api.highcharts.com/highcharts/xAxis.title"/>.
/// </summary>
public class Title
{
    /// <summary>
    /// The title text (<c>title.text</c>); may contain basic HTML such as <c>&lt;b&gt;</c>. For the chart title, an empty string
    /// hides the title (when <c>null</c>, Highcharts shows its default "Chart title").
    /// </summary>
    [JsonProperty("text")] public string? Text { get; set; }

    /// <summary>CSS styles for the title text (<c>title.style</c>).</summary>
    [JsonProperty("style")] public Style? Style { get; set; }

    /// <summary>
    /// Vertical offset of the title in pixels (<c>title.y</c>). See <see href="https://api.highcharts.com/highcharts/title.y"/>.
    /// </summary>
    [JsonProperty("y")] public int? Y { get; set; }
}
