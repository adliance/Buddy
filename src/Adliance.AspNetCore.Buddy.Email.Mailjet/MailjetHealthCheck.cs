using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Adliance.AspNetCore.Buddy.Abstractions;
using Mailjet.Client;
using Mailjet.Client.TransactionalEmails;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;

namespace Adliance.AspNetCore.Buddy.Email.Mailjet;

/// <summary>
/// ASP.NET Core health check that verifies the Mailjet credentials by sending a test email in Mailjet sandbox mode
/// (validated by Mailjet but never delivered). Register it with
/// <see cref="Extensions.HealthChecksBuilderExtensions.AddMailjetCheck"/>.
/// </summary>
/// <remarks>
/// The test email uses <see cref="IEmailConfiguration.SenderAddress"/>, <see cref="IEmailConfiguration.SenderName"/>,
/// <see cref="IEmailConfiguration.ReplyToAddress"/> and <see cref="IMailjetConfiguration.Campaign"/>, so it also detects an unverified sender.
/// <see cref="IEmailConfiguration.Disable"/> and <see cref="IEmailConfiguration.RedirectAllEmailsTo"/> are not applied. Every check run
/// makes one HTTP call to the Mailjet API.
/// </remarks>
/// <param name="mailjetConfiguration">The Mailjet API credentials and campaign.</param>
/// <param name="emailConfiguration">The common email settings, used for the sender of the test email.</param>
/// <param name="logger">Logger used to log the exception when the check fails.</param>
public class MailjetHealthCheck(IMailjetConfiguration mailjetConfiguration, IEmailConfiguration emailConfiguration, ILogger<MailjetHealthCheck> logger)
    : IHealthCheck
{
    /// <summary>
    /// Sends the sandbox test email to Mailjet.
    /// </summary>
    /// <param name="context">The health check context (not used).</param>
    /// <param name="cancellationToken">Not used; the Mailjet call cannot be cancelled.</param>
    /// <returns>
    /// <see cref="HealthCheckResult.Healthy(string?, IReadOnlyDictionary{string, object}?)"/> if Mailjet accepted the request; otherwise
    /// <see cref="HealthCheckResult.Unhealthy(string?, Exception?, IReadOnlyDictionary{string, object}?)"/> (the exception is logged, never thrown).
    /// </returns>
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            var client = new MailjetClient(mailjetConfiguration.PublicApiKey, mailjetConfiguration.PrivateApiKey);

            var email = new TransactionalEmail
            {
                From = new SendContact(emailConfiguration.SenderAddress, emailConfiguration.SenderName),
                Subject = "Health Check",
                ReplyTo = new SendContact(emailConfiguration.ReplyToAddress, emailConfiguration.SenderName),
                CustomCampaign = mailjetConfiguration.Campaign,
                To = new List<SendContact>
                {
                    new("hannes@sachsenhofer.com")
                },
                TextPart = "This e-mail is sent from a health check and should never reach anybody."
            };

            await client.SendTransactionalEmailAsync(email, true);
            return await Task.FromResult(HealthCheckResult.Healthy("Mailjet is healthy."));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, $"Mailjet Healthcheck failed: {ex.Message}");
            return await Task.FromResult(HealthCheckResult.Unhealthy("Mailjet is not healthy."));
        }
    }
}
