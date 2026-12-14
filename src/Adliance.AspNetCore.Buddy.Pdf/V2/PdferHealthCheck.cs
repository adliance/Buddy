using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;

namespace Adliance.AspNetCore.Buddy.Pdf.V2;

/// <summary>
/// Health check (V2) that sends a <c>GET</c> request to <c>{ServerUrl}/health</c> of the PDF service and reports
/// <see cref="HealthStatus.Healthy"/> for a success status code, otherwise <see cref="HealthStatus.Unhealthy"/>.
/// Register it with <see cref="Extensions.HealthChecksBuilderExtensions.AddPdfCheck"/>.
/// </summary>
/// <remarks>
/// Unlike the V1 check, no PDF is rendered, no API key or user agent is sent and no retries are made; the default
/// <see cref="HttpClient"/> timeout (100 seconds) applies instead of <see cref="IPdferConfiguration.TimeoutSeconds"/>.
/// </remarks>
/// <param name="configuration">The PDF service settings (only <see cref="IPdferConfiguration.ServerUrl"/> is used).</param>
/// <param name="logger">Logger used to log the exception (as error) when the check fails.</param>
public class PdferHealthCheck(IPdferConfiguration configuration, ILogger<PdferHealthCheck> logger) : IHealthCheck
{
    /// <inheritdoc />
    /// <remarks>Never throws; failures (including an empty <see cref="IPdferConfiguration.ServerUrl"/>) are logged and reported as <see cref="HealthStatus.Unhealthy"/>.</remarks>
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(configuration.ServerUrl))
            {
                throw new Exception("No Server URL configured.");
            }

            var endpoint = $"{configuration.ServerUrl.Trim('/')}/health";
            var response = await new HttpClient().GetAsync(endpoint, cancellationToken);
            if (response.IsSuccessStatusCode)
            {
                return await Task.FromResult(HealthCheckResult.Healthy("PDFer is healthy."));
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "PDFer health check failed.");
        }

        return await Task.FromResult(HealthCheckResult.Unhealthy("PDFer is not healthy."));
    }
}
