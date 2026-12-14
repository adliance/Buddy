using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace Adliance.AspNetCore.Buddy.Email.SendGrid;

/// <summary>
/// ASP.NET Core health check that verifies the SendGrid API key by sending a test message in SendGrid sandbox mode
/// (validated by SendGrid but never delivered). Register it with
/// <see cref="Extensions.HealthChecksBuilderExtensions.AddSendgridCheck"/>.
/// </summary>
/// <remarks>
/// The test message uses the fixed sender and recipient <c>name@server.com</c>, not the configured sender. Every check run makes one HTTP call
/// to the SendGrid API.
/// </remarks>
public class SendgridHealthCheck : IHealthCheck
{
    private readonly ISendgridConfiguration _sendGridConfiguration;
    private readonly ILogger<SendgridHealthCheck> _logger;

    /// <summary>
    /// Creates the health check.
    /// </summary>
    /// <param name="sendGridConfiguration">The SendGrid settings; only <see cref="ISendgridConfiguration.SendgridSecret"/> is used.</param>
    /// <param name="logger">Logger used to log the exception when the check fails.</param>
    public SendgridHealthCheck(ISendgridConfiguration sendGridConfiguration, ILogger<SendgridHealthCheck> logger)
    {
        _sendGridConfiguration = sendGridConfiguration;
        _logger = logger;
    }

    /// <summary>
    /// Sends the sandbox test message to SendGrid.
    /// </summary>
    /// <param name="context">The health check context (not used).</param>
    /// <param name="cancellationToken">Cancels the HTTP request to SendGrid.</param>
    /// <returns>
    /// A healthy result if SendGrid answered with HTTP 200 OK (the sandbox response); otherwise an unhealthy result.
    /// Exceptions are logged and reported as unhealthy, never thrown.
    /// </returns>
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default(CancellationToken))
    {
        var healthy = false;
        try
        {
            var sendgrid = new SendGridClient(_sendGridConfiguration.SendgridSecret);
            var message = new SendGridMessage
            {
                Subject = "Health Check",
                From = new EmailAddress("name@server.com"),
                PlainTextContent = "This is just a health check",
            };
            message.AddTo(new EmailAddress("name@server.com"));
            message.MailSettings = new MailSettings
            {
                SandboxMode = new SandboxMode
                {
                    Enable = true
                }
            };

            var result = await sendgrid.SendEmailAsync(message, cancellationToken);
            if (result.StatusCode == HttpStatusCode.OK)
            {
                healthy = true;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Sendgrid health check failed.");
        }

        if (healthy)
        {
            return await Task.FromResult(HealthCheckResult.Healthy("Sendgrid is healthy."));
        }

        return await Task.FromResult(HealthCheckResult.Unhealthy("Sendgrid is not healthy."));
    }
}
