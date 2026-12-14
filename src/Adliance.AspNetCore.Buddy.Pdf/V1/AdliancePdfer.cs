using System;
using System.Globalization;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Adliance.AspNetCore.Buddy.Pdf.V1;

/// <summary>
/// <see cref="IPdfer"/> implementation (V1) that converts HTML to PDF by calling the Adliance PDF service V1,
/// which is based on wkhtmltopdf. Each call sends an HTTP <c>POST</c> with a JSON body to
/// <c>{ServerUrl}/html-to-pdf</c> (the path is appended unless <see cref="IPdferConfiguration.ServerUrl"/> already ends with it).
/// </summary>
/// <remarks>
/// A new <see cref="HttpClient"/> is created per call, using <see cref="IPdferConfiguration.TimeoutSeconds"/> as timeout and
/// <see cref="IPdferConfiguration.UserAgent"/> as <c>User-Agent</c> header (if not empty).
/// Failed requests are retried up to three times with a blocking back-off of 2, 4 and 8 seconds (<see cref="Thread.Sleep(int)"/>,
/// so the calling thread is blocked during back-off) before the last exception is rethrown.
/// Registered as transient by <see cref="Extensions.BuddyServiceCollectionExtensions.AddPdf(Adliance.AspNetCore.Buddy.Abstractions.IBuddyServiceCollection)"/>.
/// </remarks>
/// <param name="configuration">The connection settings for the PDF service.</param>
public class AdliancePdfer(IPdferConfiguration configuration) : IPdfer
{
    /// <inheritdoc />
    /// <exception cref="Exception"><see cref="IPdferConfiguration.ServerUrl"/> is empty.</exception>
    /// <exception cref="HttpRequestException">The PDF service still returned a non-success status code after all retries.</exception>
    /// <exception cref="TaskCanceledException">The last attempt exceeded <see cref="IPdferConfiguration.TimeoutSeconds"/>.</exception>
    public async Task<byte[]> HtmlToPdf(string html, PdfOptions options)
    {
        if (string.IsNullOrWhiteSpace(configuration.ServerUrl))
        {
            throw new Exception("No Server URL configured.");
        }

        var client = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(configuration.TimeoutSeconds)
        };
        if (!string.IsNullOrWhiteSpace(configuration.UserAgent))
        {
            client.DefaultRequestHeaders.Add("User-Agent", configuration.UserAgent);
        }

        var parameters = new
        {
            html,
            marginLeft = options.MarginLeft.ToString(CultureInfo.InvariantCulture),
            marginRight = options.MarginRight.ToString(CultureInfo.InvariantCulture),
            marginTop = options.MarginTop.ToString(CultureInfo.InvariantCulture),
            marginBottom = options.MarginBottom.ToString(CultureInfo.InvariantCulture),
            headerHtml = options.HeaderHtml ?? "",
            footerHtml = options.FooterHtml ?? "",
            headerSpacing = options.HeaderSpacing.ToString(CultureInfo.InvariantCulture),
            footerSpacing = options.FooterSpacing.ToString(CultureInfo.InvariantCulture),

            size = options.Size.ToString(),
            orientation = options.Orientation.ToString(),

            useCompression = options.UseCompression,
            dpi = options.Dpi,
            imageDpi = options.ImageDpi,
            imageQuality = options.ImageQuality,

            useSmartShrinking = options.UseSmartShrinking,
            enableJavaScript = options.EnableJavaScript,
            loadImages = options.LoadImages,
            printBackground = options.PrintBackground,
            printMediaType = options.PrintMediaType,
            enablePlugins = options.EnablePlugins
        };
        var content = new StringContent(JsonSerializer.Serialize(parameters), Encoding.UTF8, "application/json");

        var endpoint = configuration.ServerUrl.Trim('/');
        if (!endpoint.EndsWith("/html-to-pdf"))
        {
            endpoint += "/html-to-pdf";
        }

        var backoffMs = 2000;
        while (true)
        {
            try
            {
                var response = await client.PostAsync(endpoint, content);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsByteArrayAsync();
            }
            catch
            {
                if (backoffMs < 10000)
                {
                    Thread.Sleep(backoffMs);
                    backoffMs *= 2;
                }
                else
                {
                    throw;
                }
            }
        }
    }
}
