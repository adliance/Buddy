using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Adliance.AspNetCore.Buddy.Highcharts.Extensions;
using Newtonsoft.Json;

namespace Adliance.AspNetCore.Buddy.Highcharts;

/// <summary>
/// Client for a Highcharts Export Server that renders a <see cref="Chart"/> to PNG, JPEG, PDF or SVG on the server side.
/// Registered as transient by <see cref="BuddyServiceCollectionExtensions.AddHighchartsServer(Microsoft.Extensions.DependencyInjection.IServiceCollection)"/>.
/// </summary>
/// <example>
/// <code>
/// var bytes = await highchartsServer.Render(new HighchartsServerParameter
/// {
///     Format = "png",
///     Width = 800,
///     Chart = new Chart { Series = [new Series { Name = "Sales", Data = [new DataPoint(1, 10), new DataPoint(2, 15)] }] }
/// });
/// </code>
/// </example>
public class HighchartsServer
{
    private readonly IHighchartsServerSettings _settings;

    /// <summary>Creates a client for the export server at <see cref="IHighchartsServerSettings.HighchartsServerUrl"/>.</summary>
    /// <param name="settings">Settings providing the export server URL.</param>
    public HighchartsServer(IHighchartsServerSettings settings)
    {
        _settings = settings;
    }

    /// <summary>
    /// Renders a chart on the export server: serializes <paramref name="parameter"/> to indented JSON (omitting <c>null</c> values) and
    /// POSTs it as <c>application/json</c> to <see cref="IHighchartsServerSettings.HighchartsServerUrl"/>.
    /// A new <see cref="HttpClient"/> with default settings (100 s timeout) is created for every call.
    /// </summary>
    /// <param name="parameter">The chart and export options.</param>
    /// <returns>The raw bytes of the rendered file in the format requested by <see cref="HighchartsServerParameter.Format"/>.</returns>
    /// <exception cref="Exception">The server returned a non-success status code; the message contains the status code and the response body.</exception>
    /// <exception cref="HttpRequestException">The server could not be reached.</exception>
    /// <exception cref="TaskCanceledException">The request timed out.</exception>
    public async Task<byte[]> Render(HighchartsServerParameter parameter)
    {
        using (var client = new HttpClient())
        {
            var inputJson = parameter.ToJson(Formatting.Indented);
            var response = await client.PostAsync(_settings.HighchartsServerUrl, new StringContent(inputJson, Encoding.UTF8, "application/json"));

            if (response.IsSuccessStatusCode)
            {
                var responseBytes = await response.Content.ReadAsByteArrayAsync();
                return responseBytes;
            }

            var responseString = await response.Content.ReadAsStringAsync();
            throw new Exception($"Unable to render chart on server (Status code: {(int)response.StatusCode}): {responseString}");
        }
    }
}
