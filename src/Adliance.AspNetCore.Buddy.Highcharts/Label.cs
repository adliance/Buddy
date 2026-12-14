using Newtonsoft.Json;

namespace Adliance.AspNetCore.Buddy.Highcharts;

/// <summary>
/// A text label. Used for annotation labels (<c>annotations.labels</c>, see <see cref="Annotation.Labels"/>), axis tick labels
/// (<c>xAxis.labels</c>, see <see cref="Axis.Labels"/>) and plot band labels (<c>xAxis.plotBands.label</c>, see <see cref="Plotband.Label"/>).
/// Not every property is supported by Highcharts in every context; the property docs name the annotation option path.
/// See <see href="https://api.highcharts.com/highcharts/annotations.labels"/>.
/// </summary>
public class Label
{
    /// <summary>
    /// The point the annotation label is attached to (<c>annotations.labels.point</c>). Only meaningful for annotation labels.
    /// See <see href="https://api.highcharts.com/highcharts/annotations.labels.point"/>.
    /// </summary>
    [JsonProperty("point")] public LabelPoint? Point { get; set; }

    /// <summary>CSS styles for the label text (<c>annotations.labels.style</c>, <c>xAxis.labels.style</c>, <c>xAxis.plotBands.label.style</c>).</summary>
    [JsonProperty("style")] public Style? Style { get; set; }

    /// <summary>The label text; may contain basic HTML (<c>annotations.labels.text</c>, <c>xAxis.plotBands.label.text</c>).</summary>
    [JsonProperty("text")] public string? Text { get; set; }

    /// <summary>Border width of the annotation label in pixels (<c>annotations.labels.borderWidth</c>). See <see href="https://api.highcharts.com/highcharts/annotations.labels.borderWidth"/>.</summary>
    [JsonProperty("borderWidth")] public double? BorderWidth { get; set; }

    /// <summary>Border color of the annotation label (<c>annotations.labels.borderColor</c>). See <see href="https://api.highcharts.com/highcharts/annotations.labels.borderColor"/>.</summary>
    [JsonProperty("borderColor")] public string? BorderColor { get; set; }

    /// <summary>Background color of the annotation label (<c>annotations.labels.backgroundColor</c>). See <see href="https://api.highcharts.com/highcharts/annotations.labels.backgroundColor"/>.</summary>
    [JsonProperty("backgroundColor")] public string? BackgroundColor { get; set; }

    /// <summary>
    /// Whether the annotation label may overlap other labels (<c>annotations.labels.allowOverlap</c>); Highcharts defaults to <c>false</c>.
    /// See <see href="https://api.highcharts.com/highcharts/annotations.labels.allowOverlap"/>.
    /// </summary>
    [JsonProperty("allowOverlap")] public bool? AllowOverlap { get; set; }

    /// <summary>
    /// The alignment of the annotation's label. If right, the right side of the label should be touching the point.
    /// Allowed values: center | left | right.
    /// Defaults to center.
    /// Serialized as <c>align</c> (<c>annotations.labels.align</c>; also used for <c>xAxis.labels.align</c> and <c>xAxis.plotBands.label.align</c>).
    /// </summary>
    [JsonProperty("align")] public string? Align { get; set; }

    /// <summary>
    /// The point an annotation label is attached to, serialized as <c>annotations.labels.point</c>.
    /// Because no <c>xAxis</c>/<c>yAxis</c> index is serialized, Highcharts interprets <see cref="X"/> and <see cref="Y"/>
    /// as chart pixel coordinates, not axis values. See <see href="https://api.highcharts.com/highcharts/annotations.labels.point"/>.
    /// </summary>
    public class LabelPoint
    {
        /// <summary>Creates an empty point; set <see cref="X"/> and <see cref="Y"/> afterwards.</summary>
        public LabelPoint() { }

        /// <summary>Creates a point at the given position.</summary>
        /// <param name="x">Horizontal position, see <see cref="X"/>.</param>
        /// <param name="y">Vertical position, see <see cref="Y"/>.</param>
        public LabelPoint(double? x, double? y)
        {
            X = x;
            Y = y;
        }

        /// <summary>Horizontal position of the point (<c>annotations.labels.point.x</c>). See <see href="https://api.highcharts.com/highcharts/annotations.labels.point.x"/>.</summary>
        [JsonProperty("x")] public double? X { get; set; }

        /// <summary>Vertical position of the point (<c>annotations.labels.point.y</c>). See <see href="https://api.highcharts.com/highcharts/annotations.labels.point.y"/>.</summary>
        [JsonProperty("y")] public double? Y { get; set; }
    }
}
