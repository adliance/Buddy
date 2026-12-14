using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Adliance.AspNetCore.Buddy.Abstractions;
using Microsoft.AspNetCore.StaticFiles;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace Adliance.AspNetCore.Buddy.Email.SendGrid;

/// <summary>
/// <see cref="IEmailer"/> implementation that sends emails through the SendGrid v3 Mail Send API, using the official <c>SendGrid</c> client.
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
/// SendGrid specifics: all recipients are put into a single personalization, so every recipient sees the same message. The sender name is
/// passed as is; recipient names are only passed if not empty. The Reply-To header is set to <see cref="IEmailSender.ReplyToEmailAddress"/>
/// without a display name (<see cref="IEmailSender.ReplyToName"/> is ignored). Every message gets <see cref="ISendgridConfiguration.SendgridLabel"/>
/// as category. Attachments are supported and sent base64-encoded; their MIME type is derived from the file extension
/// (fallback <c>application/octet-stream</c>). SendGrid rejects requests in which the same address appears more than once across
/// To/CC/BCC, which can happen when <see cref="IEmailConfiguration.RedirectAllEmailsTo"/> is set and more than one recipient is given.
/// </para>
/// <para>
/// A new <c>SendGridClient</c> is created for every email. The instance holds no mutable state and can be used concurrently.
/// </para>
/// </remarks>
/// <param name="sendgridConfig">The SendGrid API key and category.</param>
/// <param name="emailConfig">The common email settings (default sender, reply-to, redirect, disable, subject prefix/postfix).</param>
public class SendgridEmailer(ISendgridConfiguration sendgridConfig, IEmailConfiguration emailConfig) : EmailerBase(emailConfig)
{
    /// <summary>
    /// Builds a SendGrid message from the already prepared values and sends it via the SendGrid v3 Mail Send API.
    /// Called by <see cref="EmailerBase"/> after the configuration rules (disable, redirect, subject prefix/postfix) have been applied.
    /// </summary>
    /// <param name="sender">The sender (From). Its reply-to address is used without name.</param>
    /// <param name="to">The primary recipients (at least one; the first one is used to create the message).</param>
    /// <param name="cc">The CC recipients; may be empty.</param>
    /// <param name="bcc">The BCC recipients; may be empty.</param>
    /// <param name="subject">The final subject, including the configured prefix/postfix.</param>
    /// <param name="htmlBody">The HTML body.</param>
    /// <param name="textBody">The optional plain-text body.</param>
    /// <param name="attachments">The attachments; may be <see langword="null"/> or empty.</param>
    /// <returns>A task that completes when SendGrid has accepted the email.</returns>
    /// <exception cref="Exception">SendGrid did not answer with HTTP 202 Accepted; the message contains the status code and response body.
    /// Network errors of the SendGrid client are not wrapped.</exception>
    protected override async Task SendInternal(
        IEmailSender sender,
        IEmailRecipient[] to,
        IEmailRecipient[] cc,
        IEmailRecipient[] bcc,
        string subject,
        string htmlBody,
        string? textBody,
        params IEmailAttachment[]? attachments)
    {
        var client = new SendGridClient(sendgridConfig.SendgridSecret);

        var from = new EmailAddress(sender.EmailAddress, sender.Name);
        var recipient = GetRecipient(to.First().Name ?? to.First().EmailAddress, to.First().EmailAddress);
        var mail = MailHelper.CreateSingleEmail(from, recipient, subject, textBody, htmlBody);

        if (!string.IsNullOrWhiteSpace(sender.ReplyToEmailAddress))
        {
            mail.SetReplyTo(new EmailAddress(sender.ReplyToEmailAddress));
        }

        foreach (var x in to.Skip(1))
        {
            mail.AddTo(GetRecipient(x.Name, x.EmailAddress));
        }

        foreach (var x in cc)
        {
            mail.AddCc(GetRecipient(x.Name, x.EmailAddress));
        }

        foreach (var x in bcc)
        {
            mail.AddBcc(GetRecipient(x.Name, x.EmailAddress));
        }

        mail.Categories = [sendgridConfig.SendgridLabel];

        if (attachments != null && attachments.Length != 0)
        {
            var mailAttachments = new List<Attachment>();
            foreach (var attachment in attachments)
            {
                new FileExtensionContentTypeProvider().TryGetContentType(attachment.Filename, out var contentType);
                contentType ??= "application/octet-stream";

                mailAttachments.Add(new Attachment
                {
                    Filename = attachment.Filename,
                    Content = Convert.ToBase64String(attachment.Bytes),
                    Type = contentType
                });
            }

            mail.Attachments = mailAttachments;
        }

        var response = await client.SendEmailAsync(mail);
        if (response.StatusCode != HttpStatusCode.Accepted)
        {
            var responseBody = await response.Body.ReadAsStringAsync();
            throw new Exception($"Sending email via SendGrid failed.{Environment.NewLine}Status code: {response.StatusCode}{Environment.NewLine}Body: {responseBody}");
        }
    }

    private static EmailAddress GetRecipient(string? recipientName, string recipientAddress)
    {
        return string.IsNullOrWhiteSpace(recipientName)
            ? new EmailAddress(recipientAddress)
            : new EmailAddress(recipientAddress, recipientName);
    }
}
