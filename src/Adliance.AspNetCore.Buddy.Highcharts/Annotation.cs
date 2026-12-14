using System.Collections.Generic;
using Newtonsoft.Json;

namespace Adliance.AspNetCore.Buddy.Highcharts;

/// <summary>
/// An annotation, serialized as an element of the top-level <c>annotations</c> array (see <see cref="Chart.Annotations"/>).
/// Requires the Highcharts <c>annotations</c> module. See <see href="https://api.highcharts.com/highcharts/annotations"/>.
/// </summary>
public class Annotation
{
    /// <summary>The labels of this annotation (<c>annotations.labels</c>). See <see href="https://api.highcharts.com/highcharts/annotations.labels"/>.</summary>
    [JsonProperty("labels")] public IEnumerable<Label>? Labels { get; set; }

    /// <summary>
    /// Whether and along which axes the annotation can be dragged: <c>"x"</c>, <c>"y"</c>, <c>"xy"</c>, or <c>""</c> to disable
    /// dragging (<c>annotations.draggable</c>). See <see href="https://api.highcharts.com/highcharts/annotations.draggable"/>.
    /// </summary>
    [JsonProperty("draggable")] public string? Draggable { get; set; }
}
