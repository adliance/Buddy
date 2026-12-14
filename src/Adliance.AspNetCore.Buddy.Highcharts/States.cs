using Newtonsoft.Json;

namespace Adliance.AspNetCore.Buddy.Highcharts;

/// <summary>
/// Interaction-state options, serialized as <c>states</c>. Used for series states (<c>plotOptions.series.states</c>, see
/// <see cref="PlotOptions.SeriesPlotOptions.States"/>) and button states (<c>chart.resetZoomButton.theme.states</c>, see <see cref="Theme.States"/>).
/// See <see href="https://api.highcharts.com/highcharts/plotOptions.series.states"/>.
/// </summary>
public class States
{
    /// <summary>
    /// Options applied while the element is hovered (<c>states.hover</c>).
    /// See <see href="https://api.highcharts.com/highcharts/plotOptions.series.states.hover"/>.
    /// </summary>
    [JsonProperty("hover")] public State? Hover { get; set; }

    /// <summary>
    /// Options applied to the other series while one series is hovered (<c>states.inactive</c>); only meaningful for series,
    /// typically used with <see cref="State.Opacity"/>. See <see href="https://api.highcharts.com/highcharts/plotOptions.series.states.inactive"/>.
    /// </summary>
    [JsonProperty("inactive")] public State? Inactive { get; set; }

    /// <summary>
    /// Options for a single interaction state. <see cref="Fill"/>, <see cref="Stroke"/> and <see cref="Style"/> apply to buttons
    /// (<c>chart.resetZoomButton.theme.states.hover</c>); <see cref="Opacity"/> applies to series (<c>plotOptions.series.states.inactive.opacity</c>).
    /// </summary>
    public class State
    {
        /// <summary>Background fill color of a button in this state (<c>fill</c>).</summary>
        [JsonProperty("fill")] public string? Fill { get; set; }

        /// <summary>CSS styles of a button's text in this state (<c>style</c>).</summary>
        [JsonProperty("style")] public Style? Style { get; set; }

        /// <summary>Border (stroke) color of a button in this state (<c>stroke</c>).</summary>
        [JsonProperty("stroke")] public string? Stroke { get; set; }

        /// <summary>
        /// Opacity from 0 to 1 (<c>opacity</c>), e.g. <c>plotOptions.series.states.inactive.opacity</c>; set it to 1 to stop
        /// Highcharts from dimming the other series on hover. See <see href="https://api.highcharts.com/highcharts/plotOptions.series.states.inactive.opacity"/>.
        /// </summary>
        [JsonProperty("opacity")] public double? Opacity { get; set; }
    }
}
