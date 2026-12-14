using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;

namespace Adliance.AspNetCore.Buddy.Pdf.V1;

/// <summary>
/// Health check (V1) that converts a small HTML snippet to PDF via <see cref="IPdfer.HtmlToPdf"/> and reports
/// <see cref="HealthStatus.Healthy"/> if the result is larger than 100 bytes, otherwise <see cref="HealthStatus.Unhealthy"/>.
/// Register it with <see cref="Extensions.HealthChecksBuilderExtensions.AddPdfCheck"/>.
/// </summary>
/// <remarks>
/// Every check performs a real conversion. Because <see cref="AdliancePdfer"/> retries with back-off, an unreachable
/// service makes a single check take roughly 14 seconds plus timeouts before it reports unhealthy.
/// </remarks>
/// <param name="pdfer">The PDF converter to test.</param>
/// <param name="logger">Logger used to log the exception (as error) when the check fails.</param>
public class PdferHealthCheck(IPdfer pdfer, ILogger<PdferHealthCheck> logger) : IHealthCheck
{
    /// <inheritdoc />
    /// <remarks>Never throws; failures are logged and reported as <see cref="HealthStatus.Unhealthy"/>. The <paramref name="cancellationToken"/> is not observed.</remarks>
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default(CancellationToken))
    {
        var healthy = false;
        try
        {
            var bytes = await pdfer.HtmlToPdf("This is a <b>Health</b> check", new PdfOptions());
            if (bytes.Length > 100)
            {
                healthy = true;
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "PDFer health check failed.");
        }

        if (healthy)
        {
            return await Task.FromResult(HealthCheckResult.Healthy("PDFer is healthy."));
        }

        return await Task.FromResult(HealthCheckResult.Unhealthy("PDFer is not healthy."));
    }
}
