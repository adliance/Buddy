using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Adliance.AspNetCore.Buddy.Pdf.V2;

/// <summary>
/// <see cref="IPdfer"/> implementation (V2) that calls the Adliance PDF service V2 over HTTP.
/// Requests are sent as <c>POST</c> to <c>{ServerUrl}/</c> (<see cref="HtmlToPdf"/>), <c>{ServerUrl}/template</c>
/// (<see cref="TemplateToPdf"/>), <c>{ServerUrl}/add-watermark</c> (<see cref="AddWatermark"/>) and
/// <c>{ServerUrl}/pdf-metadata</c> (<see cref="GetPdfMetadata"/>).
/// </summary>
/// <remarks>
/// <para>
/// <see cref="IPdferConfiguration.ApiKeyPdf"/> is sent as <c>x-api-key</c> header for all endpoints except <c>/template</c>,
/// which uses <see cref="IPdferConfiguration.ApiKeyTemplate"/>. <see cref="IPdferConfiguration.UserAgent"/> is sent as
/// <c>User-Agent</c> header. A new <see cref="HttpClient"/> with <see cref="IPdferConfiguration.TimeoutSeconds"/> as timeout
/// is created per call.
/// </para>
/// <para>
/// Failed requests (non-success status code, network error or timeout) are retried up to three times with a non-blocking
/// back-off of 2, 4 and 8 seconds before the last exception is rethrown. Registered as transient by
/// <see cref="Extensions.BuddyServiceCollectionExtensions.AddPdf(Adliance.AspNetCore.Buddy.Abstractions.IBuddyServiceCollection)"/>.
/// </para>
/// </remarks>
/// <param name="configuration">The connection settings for the PDF service.</param>
public class AdliancePdfer(IPdferConfiguration configuration) : IPdfer
{
    /// <inheritdoc />
    /// <exception cref="InvalidOperationException"><see cref="PdfOptions.Watermarks"/> contains a <see cref="TemplateWatermarkOptions"/>.</exception>
    /// <exception cref="Exception"><see cref="IPdferConfiguration.ServerUrl"/> is empty, or the PDF service still returned a non-success status code after all retries (the message contains status code and response body).</exception>
    /// <exception cref="TaskCanceledException">The last attempt exceeded <see cref="IPdferConfiguration.TimeoutSeconds"/>.</exception>
    public async Task<byte[]> HtmlToPdf(string html, PdfOptions options)
    {
        var paperSize = CalculatePaperSize(options.Size, options.PaperWidth, options.PaperHeight);

        var parameters = new
        {
            // ReSharper disable RedundantAnonymousTypePropertyName
            html = html,
            // ReSharper restore RedundantAnonymousTypePropertyName
            footer = options.FooterHtml,
            header = options.HeaderHtml,

            header_height = options.HeaderHeight,
            footer_height = options.FooterHeight,
            paper_width = paperSize[0],
            paper_height = paperSize[1],
            print_background = options.PrintBackground,
            outline = options.Outline,
            scale = options.Scale,
            watermarks = ToWatermarksParameters(options.Watermarks, supportsTemplating: false)
        };

        return await Send("/", configuration.ApiKeyPdf, parameters);
    }

    /// <inheritdoc />
    /// <exception cref="Exception"><see cref="IPdferConfiguration.ServerUrl"/> is empty, the response is not valid metadata JSON, or the PDF service still returned a non-success status code after all retries (the message contains status code and response body).</exception>
    /// <exception cref="TaskCanceledException">The last attempt exceeded <see cref="IPdferConfiguration.TimeoutSeconds"/>.</exception>
    public async Task<PdfMetadata> GetPdfMetadata(byte[] pdfBytes)
    {
        var requestContent = new ByteArrayContent(pdfBytes);
        var requestUrl = $"{configuration.ServerUrl.TrimEnd('/')}/pdf-metadata";
        var response = await PostAndBackoff(configuration.ApiKeyPdf, configuration.UserAgent, requestUrl, requestContent);
        var responseString = await response.Content.ReadAsStringAsync();
        if (string.IsNullOrWhiteSpace(responseString))
        {
            return new PdfMetadata();
        }

        try
        {
            return JsonSerializer.Deserialize<PdfMetadata>(responseString) ?? throw new Exception("Unable to deserialize.");
        }
        catch (Exception ex)
        {
            throw new Exception($"Could not deserialize JSON: {responseString}", ex);
        }
    }

    /// <inheritdoc />
    /// <remarks><see cref="PdfOptions.Outline"/> is not sent to the <c>/template</c> endpoint and therefore has no effect here.</remarks>
    /// <exception cref="Exception"><see cref="IPdferConfiguration.ServerUrl"/> is empty, or the PDF service still returned a non-success status code after all retries (the message contains status code and response body).</exception>
    /// <exception cref="TaskCanceledException">The last attempt exceeded <see cref="IPdferConfiguration.TimeoutSeconds"/>.</exception>
    public async Task<byte[]> TemplateToPdf(string template, object model, TemplateOptions options)
    {
        var paperSize = CalculatePaperSize(options.Size, options.PaperWidth, options.PaperHeight);

        var parameters = new
        {
            // ReSharper disable RedundantAnonymousTypePropertyName
            template = template,
            model = model,
            // ReSharper restore RedundantAnonymousTypePropertyName
            js = options.JavaScript,
            header_template = options.HeaderHtml,
            header_model = options.HeaderModel,
            header_js = options.HeaderJavaScript,
            footer_template = options.FooterHtml,
            footer_model = options.FooterModel,
            footer_js = options.FooterJavaScript,

            header_height = options.HeaderHeight,
            footer_height = options.FooterHeight,
            paper_width = paperSize[0],
            paper_height = paperSize[1],
            print_background = options.PrintBackground,
            scale = options.Scale,
            watermarks = ToWatermarksParameters(options.Watermarks, supportsTemplating: true)
        };

        return await Send("/template", configuration.ApiKeyTemplate, parameters);
    }

    /// <inheritdoc />
    /// <remarks>The PDF is sent base64 encoded inside a JSON body.</remarks>
    /// <exception cref="InvalidOperationException"><paramref name="watermarks"/> contains a <see cref="TemplateWatermarkOptions"/>.</exception>
    /// <exception cref="Exception"><see cref="IPdferConfiguration.ServerUrl"/> is empty, or the PDF service still returned a non-success status code after all retries (the message contains status code and response body).</exception>
    /// <exception cref="TaskCanceledException">The last attempt exceeded <see cref="IPdferConfiguration.TimeoutSeconds"/>.</exception>
    public async Task<byte[]> AddWatermark(byte[] pdf, IEnumerable<WatermarkOptions> watermarks, AddWatermarkOptions? options = null)
    {
        var parameters = new
        {
            pdf = pdf,
            watermarks = ToWatermarksParameters(watermarks, supportsTemplating: false),
            scale = options?.Scale,
            print_background = options?.PrintBackground,
            outline = options?.Outline
        };

        return await Send("/add-watermark", configuration.ApiKeyPdf, parameters);
    }

    private static object? ToWatermarksParameters(IEnumerable<WatermarkOptions>? watermarks, bool supportsTemplating)
    {
        if (watermarks == null)
        {
            return null;
        }

        return watermarks.Select(watermark =>
        {
            if (watermark is TemplateWatermarkOptions templated)
            {
                if (!supportsTemplating)
                {
                    throw new InvalidOperationException(
                        $"{nameof(TemplateWatermarkOptions)} can only be used with {nameof(TemplateToPdf)}, via {nameof(TemplateOptions)}.{nameof(TemplateOptions.Watermarks)}.");
                }

                return (object)new
                {
                    template = templated.Html,
                    model = templated.Model,
                    js = templated.JavaScript,
                    x = templated.X,
                    y = templated.Y,
                    width = templated.Width,
                    height = templated.Height
                };
            }

            return new
            {
                html = watermark.Html,
                x = watermark.X,
                y = watermark.Y,
                width = watermark.Width,
                height = watermark.Height
            };
        }).ToArray();
    }

    private async Task<byte[]> Send(string endpoint, string? apiKey, object parameters)
    {
        var content = new StringContent(JsonSerializer.Serialize(parameters), Encoding.UTF8, "application/json");
        endpoint = $"{configuration.ServerUrl.TrimEnd('/')}/{endpoint.TrimStart('/')}";

        var response = await PostAndBackoff(apiKey, configuration.UserAgent, endpoint, content);
        return await response.Content.ReadAsByteArrayAsync();
    }

    private async Task<HttpResponseMessage> PostAndBackoff(string? apiKey, string? userAgent, string url, HttpContent content)
    {
        using var client = GetClient(apiKey, userAgent);

        var backoffMs = 2000;
        while (true)
        {
            try
            {
                var response = await client.PostAsync(url, content);
                if (!response.IsSuccessStatusCode)
                {
                    var responseString = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Request to PDF Service failed ({(int)response.StatusCode} {response.StatusCode}): {responseString}");
                }

                response.EnsureSuccessStatusCode();
                return response;
            }
            catch
            {
                if (backoffMs < 10000)
                {
                    await Task.Delay(backoffMs);
                    backoffMs *= 2;
                }
                else
                {
                    throw;
                }
            }
        }
    }

    private HttpClient GetClient(string? apiKey, string? userAgent)
    {
        if (string.IsNullOrWhiteSpace(configuration.ServerUrl))
        {
            throw new Exception("No Server URL configured.");
        }

        var client = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(configuration.TimeoutSeconds)
        };
        if (!string.IsNullOrWhiteSpace(apiKey))
        {
            client.DefaultRequestHeaders.Add("x-api-key", apiKey);
        }

        if (!string.IsNullOrWhiteSpace(userAgent))
        {
            client.DefaultRequestHeaders.Add("User-Agent", userAgent);
        }

        return client;
    }

    /// <summary>
    /// Paper size can be either set via enum size" or directly via width and height properties.
    /// If paperWidth and paperHeight are set, those values are used. Otherwise the size parameter is used.
    /// As fallback always "A4" is used.
    /// </summary>
    /// <param name="size">The paper size as PdfSize.</param>
    /// <param name="paperWidth">The width in pixels.</param>
    /// <param name="paperHeight">The height in pixels.</param>
    /// <returns></returns>
    private static int[] CalculatePaperSize(PdfSize? size, int? paperWidth, int? paperHeight)
    {
        if (paperWidth.HasValue && paperHeight.HasValue)
        {
            // we already have width and height in pixels, return them
            return [(int)paperWidth, (int)paperHeight];
        }

        return size switch
        {
            PdfSize.A2 => [1587, 2245],
            PdfSize.A3 => [1122, 1587],
            PdfSize.A4 => [794, 1122],
            PdfSize.A5 => [559, 794],
            PdfSize.A6 => [397, 559],
            PdfSize.Letter => [816, 1056],
            _ => [794, 1122]
        };
    }
}
