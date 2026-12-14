using Adliance.AspNetCore.Buddy.Abstractions;
using Azure;
using Azure.Communication.Email;
using Microsoft.AspNetCore.StaticFiles;

namespace Adliance.AspNetCore.Buddy.Email.AzureCommunicationServices;

/// <summary>
/// <see cref="IEmailer"/> implementation that sends emails through the Azure Communication Services (ACS) Email REST API,
/// using the <c>Azure.Communication.Email</c> SDK.
/// </summary>
/// <remarks>
/// <para>
/// All public <c>Send</c> overloads are inherited from <see cref="EmailerBase"/>, which applies the common
/// <see cref="IEmailConfiguration"/> rules before anything is sent: <see cref="IEmailConfiguration.Disable"/> discards the email
/// silently, <see cref="IEmailConfiguration.RedirectAllEmailsTo"/> replaces the address of every To/CC/BCC recipient (mutating the
/// passed-in recipient objects), and <see cref="IEmailConfiguration.SubjectPrefix"/>/<see cref="IEmailConfiguration.SubjectPostfix"/>
/// are added to the subject.
/// </para>
/// <para>
/// ACS specifics: the sender display name (<see cref="IEmailSender.Name"/> / <see cref="IEmailConfiguration.SenderName"/>) is ignored,
/// because ACS always uses the display name configured for the sender address in Azure; only the sender address is used, and it must be a
/// verified sender of the connected email domain. Recipients and the reply-to address without a name get their email address as display name.
/// Attachments are supported; their MIME type is derived from the file extension (fallback <c>application/octet-stream</c>).
/// </para>
/// <para>
/// A new <c>EmailClient</c> is created for every email. The instance holds no mutable state and can be used concurrently.
/// </para>
/// </remarks>
/// <param name="azureCommunicationConfig">The ACS endpoint, access key and tracking setting.</param>
/// <param name="emailConfig">The common email settings (default sender, reply-to, redirect, disable, subject prefix/postfix).</param>
public class AzureCommunicationEmailer(IAzureCommunicationConfiguration azureCommunicationConfig, IEmailConfiguration emailConfig) : EmailerBase(emailConfig)
{
    /// <summary>
    /// Builds an ACS <c>EmailMessage</c> from the already prepared values and sends it, waiting until ACS reports the send operation as
    /// completed (<c>WaitUntil.Completed</c>, which polls the service and can take a few seconds).
    /// Called by <see cref="EmailerBase"/> after the configuration rules (disable, redirect, subject prefix/postfix) have been applied.
    /// </summary>
    /// <param name="sender">The sender. Only <see cref="IEmailSender.EmailAddress"/> and the reply-to values are used.</param>
    /// <param name="to">The primary recipients (at least one).</param>
    /// <param name="cc">The CC recipients; may be empty.</param>
    /// <param name="bcc">The BCC recipients; may be empty.</param>
    /// <param name="subject">The final subject, including the configured prefix/postfix.</param>
    /// <param name="htmlBody">The HTML body.</param>
    /// <param name="textBody">The optional plain-text body.</param>
    /// <param name="attachments">The attachments; may be empty.</param>
    /// <returns>A task that completes when ACS has finished processing the email.</returns>
    /// <exception cref="Exception">Sending failed; the original exception (e.g. <c>Azure.RequestFailedException</c>) is the inner exception.</exception>
    /// <exception cref="UriFormatException"><see cref="IAzureCommunicationConfiguration.Endpoint"/> is not a valid absolute URI.</exception>
    protected override async Task SendInternal(
        IEmailSender sender,
        IEmailRecipient[] to,
        IEmailRecipient[] cc,
        IEmailRecipient[] bcc,
        string subject,
        string htmlBody,
        string? textBody,
        params IEmailAttachment[] attachments)
    {
        var endpoint = azureCommunicationConfig.Endpoint;
        var credential = new AzureKeyCredential(azureCommunicationConfig.AccessKey);
        var client = new EmailClient(new Uri(endpoint), credential);

        var recipients = new EmailRecipients();
        foreach (var x in to)
        {
            recipients.To.Add(new EmailAddress(x.EmailAddress, string.IsNullOrWhiteSpace(x.Name) ? x.EmailAddress : x.Name));
        }

        foreach (var x in cc)
        {
            recipients.CC.Add(new EmailAddress(x.EmailAddress, string.IsNullOrWhiteSpace(x.Name) ? x.EmailAddress : x.Name));
        }

        foreach (var x in bcc)
        {
            recipients.BCC.Add(new EmailAddress(x.EmailAddress, string.IsNullOrWhiteSpace(x.Name) ? x.EmailAddress : x.Name));
        }

        var content = new EmailContent(subject)
        {
            PlainText = textBody,
            Html = htmlBody
        };

        var email = new EmailMessage(sender.EmailAddress, recipients, content)
        {
            UserEngagementTrackingDisabled = azureCommunicationConfig.UserEngagementTrackingDisabled
        };

        if (!string.IsNullOrWhiteSpace(sender.ReplyToEmailAddress))
        {
            email.ReplyTo.Add(new EmailAddress(sender.ReplyToEmailAddress, string.IsNullOrWhiteSpace(sender.ReplyToName) ? sender.ReplyToEmailAddress : sender.ReplyToName));
        }

        foreach (var attachment in attachments)
        {
            new FileExtensionContentTypeProvider().TryGetContentType(attachment.Filename, out var contentType);
            email.Attachments.Add(new EmailAttachment(attachment.Filename, contentType ?? "application/octet-stream", new BinaryData(attachment.Bytes)));
        }

        try
        {
            await client.SendAsync(WaitUntil.Completed, email);
        }
        catch (Exception ex)
        {
            throw new Exception($"Sending email via Azure Communication Services failed: {ex.Message}", ex);
        }
    }
}
