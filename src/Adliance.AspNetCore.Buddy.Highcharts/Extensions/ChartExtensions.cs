using Newtonsoft.Json;

namespace Adliance.AspNetCore.Buddy.Highcharts.Extensions;

/// <summary>Serialization helpers for <see cref="Chart"/> and <see cref="HighchartsServerParameter"/> (Newtonsoft.Json).</summary>
public static class ChartExtensions
{
    /// <summary>
    /// Serializes a chart to Highcharts options JSON using Newtonsoft.Json, omitting all <c>null</c> properties so Highcharts defaults apply.
    /// The result can be passed to <c>Highcharts.chart(container, options)</c> in the browser.
    /// </summary>
    /// <param name="chart">The chart to serialize.</param>
    /// <param name="formatting">JSON formatting; defaults to <see cref="Formatting.None"/> (compact).</param>
    /// <returns>The chart options as a JSON string.</returns>
    /// <example>
    /// <code>
    /// var json = new Chart { Title = new Title { Text = "Sales" } }.ToJson();
    /// // {"title":{"text":"Sales"}}
    /// </code>
    /// </example>
    public static string ToJson(this Chart chart, Formatting formatting = Formatting.None)
    {
        return ToJsonInternal(chart, formatting);
    }

    /// <summary>
    /// Serializes an export server request to JSON using Newtonsoft.Json, omitting all <c>null</c> properties.
    /// This is the body <see cref="HighchartsServer.Render"/> sends; <see cref="HighchartsServerParameter.Callback"/> is sent unchanged.
    /// </summary>
    /// <param name="parameter">The export server request to serialize.</param>
    /// <param name="formatting">JSON formatting; defaults to <see cref="Formatting.None"/> (compact).</param>
    /// <returns>The request body as a JSON string.</returns>
    public static string ToJson(this HighchartsServerParameter parameter, Formatting formatting = Formatting.None)
    {
        /*if (!string.IsNullOrWhiteSpace(parameter.Callback))
        {
            parameter.Callback = parameter.Callback.Replace("\r", "").Replace("\n", "");
            parameter.Callback = parameter.Callback.Trim();

            if (!parameter.Callback.StartsWith("function"))
            {
                parameter.Callback = $"function (chart) {{ {parameter.Callback} }}";
            }
        }*/

        return ToJsonInternal(parameter, formatting);
    }

    internal static string ToJsonInternal(object o, Formatting formatting = Formatting.None)
    {
        var json = JsonConvert.SerializeObject(o, formatting, new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore
        });

        return json;
    }
}
