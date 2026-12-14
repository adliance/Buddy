using System;
using System.Threading.Tasks;
using Adliance.AspNetCore.Buddy.Abstractions;
using MailKit;
using MailKit.Net.Smtp;
using Microsoft.AspNetCore.StaticFiles;
using MimeKit;

namespace Adliance.AspNetCore.Buddy.Email.Smtp;

/// <summary>
/// <see cref="IEmailer"/> implementation that sends emails to an SMTP server, built on MailKit/MimeKit.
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
/// SMTP specifics: sender, reply-to and recipients without a name get their email address as display name. The message is a MIME message
/// with a text and/or HTML part (multipart/alternative) plus attachments; the attachment MIME type is derived from the file extension
/// (fallback <c>application/octet-stream</c>). Every email opens its own SMTP connection (connect, optional authentication, send,
/// disconnect); there is no connection pooling.
/// </para>
/// <para>
/// The instance holds no mutable state and can be used concurrently.
/// </para>
/// </remarks>
/// <param name="smtpConfig">The SMTP server connection settings.</param>
/// <param name="emailConfig">The common email settings (default sender, reply-to, redirect, disable, subject prefix/postfix).</param>
public class SmtpEmailer(ISmtpConfiguration smtpConfig, IEmailConfiguration emailConfig) : EmailerBase(emailConfig)
{
    /// <summary>
    /// Builds a MIME message from the already prepared values and delivers it to the configured SMTP server.
    /// Called by <see cref="EmailerBase"/> after the configuration rules (disable, redirect, subject prefix/postfix) have been applied.
    /// </summary>
    /// <param name="sender">The sender (From) and optional Reply-To.</param>
    /// <param name="to">The primary recipients (at least one).</param>
    /// <param name="cc">The CC recipients; may be empty.</param>
    /// <param name="bcc">The BCC recipients; may be empty.</param>
    /// <param name="subject">The final subject, including the configured prefix/postfix.</param>
    /// <param name="htmlBody">The HTML body.</param>
    /// <param name="textBody">The optional plain-text body.</param>
    /// <param name="attachments">The attachments; may be empty.</param>
    /// <returns>A task that completes when the SMTP server has accepted the message and the connection is closed.</returns>
    /// <exception cref="Exception">Connecting, authenticating or sending failed; the original MailKit exception is the inner exception.</exception>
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
        var message = new MimeMessage();

        foreach (var x in to)
        {
            message.To.Add(GetAddress(x.Name, x.EmailAddress));
        }

        foreach (var x in cc)
        {
            message.Cc.Add(GetAddress(x.Name, x.EmailAddress));
        }

        foreach (var x in bcc)
        {
            message.Bcc.Add(GetAddress(x.Name, x.EmailAddress));
        }

        message.From.Add(GetAddress(sender.Name, sender.EmailAddress));
        if (!string.IsNullOrWhiteSpace(sender.ReplyToEmailAddress))
        {
            message.ReplyTo.Add(GetAddress(sender.ReplyToName, sender.ReplyToEmailAddress));
        }

        message.Subject = subject;

        var builder = new BodyBuilder
        {
            TextBody = textBody,
            HtmlBody = htmlBody
        };

        if (attachments.Length != 0)
        {
            var fileExtensionContentTypeProvider = new FileExtensionContentTypeProvider();
            foreach (var attachment in attachments)
            {
                fileExtensionContentTypeProvider.TryGetContentType(attachment.Filename, out var strContentType);

                if (!ContentType.TryParse(strContentType ?? "application/octet-stream", out var contentType))
                {
                    contentType = new ContentType("application", "octet-stream");
                }

                builder.Attachments.Add(attachment.Filename, attachment.Bytes, contentType);
            }
        }

        message.Body = builder.ToMessageBody();

        // ReSharper disable once ConvertToUsingDeclaration
        using (var emailClient = new SmtpClient())
        {
            try
            {
                await emailClient.ConnectAsync(smtpConfig.Host, smtpConfig.Port);

                if (!string.IsNullOrWhiteSpace(smtpConfig.UserName) && !string.IsNullOrWhiteSpace(smtpConfig.Password))
                {
                    await emailClient.AuthenticateAsync(smtpConfig.UserName, smtpConfig.Password);
                }

                await emailClient.SendAsync(message);
                await emailClient.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                throw new Exception($"Sending email via SMTP failed.{Environment.NewLine}: {ex.Message}", ex);
            }
        }
    }

    private static MailboxAddress GetAddress(string? recipientName, string recipientAddress)
    {
        return new MailboxAddress(string.IsNullOrWhiteSpace(recipientName) ? recipientAddress : recipientName, recipientAddress);
    }
}
