using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Adliance.AspNetCore.Buddy.Abstractions;
using Mailjet.Client;
using Mailjet.Client.TransactionalEmails;
using Microsoft.AspNetCore.StaticFiles;

namespace Adliance.AspNetCore.Buddy.Email.Mailjet;

/// <summary>
/// <see cref="IEmailer"/> implementation that sends emails through the Mailjet Send API v3.1 (transactional emails),
/// using the official <c>Mailjet.Api</c> client.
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
/// Mailjet specifics: the sender name and recipient names are passed to Mailjet only if they are not empty. Every email is tagged with
/// <see cref="IMailjetConfiguration.Campaign"/>. Attachments are supported and sent base64-encoded; their MIME type is derived from the file
/// extension (fallback <c>application/octet-stream</c>). The Reply-To header is only set if the sender has a
/// <see cref="IEmailSender.ReplyToEmailAddress"/>; note that it then uses <see cref="IEmailSender.ReplyToName"/> together with the
/// <em>sender</em> address (<see cref="IEmailSender.EmailAddress"/>), not the reply-to address.
/// </para>
/// <para>
/// A new <c>MailjetClient</c> is created for every email. The instance holds no mutable state and can be used concurrently.
/// </para>
/// </remarks>
/// <param name="mailjetConfig">The Mailjet API credentials and campaign.</param>
/// <param name="emailConfig">The common email settings (default sender, reply-to, redirect, disable, subject prefix/postfix).</param>
public class MailjetEmailer(IMailjetConfiguration mailjetConfig, IEmailConfiguration emailConfig) : EmailerBase(emailConfig)
{
    /// <summary>
    /// Builds a Mailjet transactional email from the already prepared values and sends it via the Mailjet Send API v3.1.
    /// Called by <see cref="EmailerBase"/> after the configuration rules (disable, redirect, subject prefix/postfix) have been applied.
    /// </summary>
    /// <param name="sender">The sender (From); its name is omitted if empty. See the class remarks for the Reply-To behavior.</param>
    /// <param name="to">The primary recipients (at least one).</param>
    /// <param name="cc">The CC recipients; may be empty.</param>
    /// <param name="bcc">The BCC recipients; may be empty.</param>
    /// <param name="subject">The final subject, including the configured prefix/postfix.</param>
    /// <param name="htmlBody">The HTML body (<c>HTMLPart</c>).</param>
    /// <param name="textBody">The optional plain-text body (<c>TextPart</c>).</param>
    /// <param name="attachments">The attachments; may be empty.</param>
    /// <returns>A task that completes when Mailjet has accepted the email.</returns>
    /// <exception cref="Exception">The Mailjet client reported an error; the original exception is the inner exception.</exception>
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
        var client = new MailjetClient(mailjetConfig.PublicApiKey, mailjetConfig.PrivateApiKey);
        var email = new TransactionalEmail
        {
            From = GetRecipient(sender.Name, sender.EmailAddress),
            Subject = subject,
            CustomCampaign = mailjetConfig.Campaign,
            To = to.Select(x => GetRecipient(x.Name, x.EmailAddress)).ToList(),
            Cc = cc.Select(x => GetRecipient(x.Name, x.EmailAddress)).ToList(),
            Bcc = bcc.Select(x => GetRecipient(x.Name, x.EmailAddress)).ToList(),
            TextPart = textBody,
            HTMLPart = htmlBody,
            Attachments = new List<Attachment>()
        };

        if (!string.IsNullOrWhiteSpace(sender.ReplyToEmailAddress))
        {
            email.ReplyTo = GetRecipient(sender.ReplyToName, sender.EmailAddress);
        }

        foreach (var attachment in attachments)
        {
            new FileExtensionContentTypeProvider().TryGetContentType(attachment.Filename, out var contentType);
            email.Attachments.Add(new Attachment(attachment.Filename, contentType ?? "application/octet-stream", Convert.ToBase64String(attachment.Bytes)));
        }

        try
        {
            await client.SendTransactionalEmailAsync(email);
        }
        catch (Exception ex)
        {
            throw new Exception($"Sending email via MailJet failed: {ex.Message}", ex);
        }
    }

    private static SendContact GetRecipient(string? recipientName, string recipientAddress)
    {
        return string.IsNullOrWhiteSpace(recipientName)
            ? new SendContact(recipientAddress)
            : new SendContact(recipientAddress, recipientName);
    }
}
