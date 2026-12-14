using System;
using System.Linq;
using System.Threading.Tasks;

namespace Adliance.AspNetCore.Buddy.Abstractions;

/// <summary>
/// Base class for <see cref="IEmailer"/> implementations. It implements all <c>Send</c> overloads, applies the
/// <see cref="IEmailConfiguration"/> (disable switch, default sender, recipient redirect, subject prefix/postfix) and then calls
/// <see cref="SendInternal"/>, which is the only member a provider has to implement.
/// </summary>
/// <param name="emailConfig">The email configuration that is applied to every email sent through this instance.</param>
public abstract class EmailerBase(IEmailConfiguration emailConfig) : IEmailer
{
    /// <inheritdoc />
    /// <remarks>
    /// Processing order: returns immediately if <see cref="IEmailConfiguration.Disable"/> is set; falls back to the configured sender
    /// if <see cref="SendableEmail.Sender"/> is <see langword="null"/>; throws if there are no To recipients; overwrites every recipient's
    /// address with <see cref="IEmailConfiguration.RedirectAllEmailsTo"/> if set (mutating the passed recipient objects);
    /// adds <see cref="IEmailConfiguration.SubjectPrefix"/>/<see cref="IEmailConfiguration.SubjectPostfix"/>; finally calls <see cref="SendInternal"/>.
    /// </remarks>
    public async Task Send(SendableEmail email)
    {
        if (emailConfig.Disable)
        {
            return;
        }

        var sender = email.Sender ?? new EmailSender
        {
            Name = emailConfig.SenderName,
            EmailAddress = emailConfig.SenderAddress,
            ReplyToEmailAddress = emailConfig.ReplyToAddress,
            ReplyToName = emailConfig.SenderName
        };
        var to = email.To.ToArray();
        var cc = email.Cc.ToArray();
        var bcc = email.Bcc.ToArray();
        var subject = email.Subject;
        var htmlBody = email.HtmlBody;
        var textBody = email.TextBody;
        var attachments = email.Attachments.ToArray();

        if (to.Length == 0)
        {
            throw new Exception("Not a single recipient specified.");
        }

        if (!string.IsNullOrEmpty(emailConfig.RedirectAllEmailsTo))
        {
            foreach (var x in to)
            {
                x.EmailAddress = emailConfig.RedirectAllEmailsTo;
            }

            foreach (var x in cc)
            {
                x.EmailAddress = emailConfig.RedirectAllEmailsTo;
            }

            foreach (var x in bcc)
            {
                x.EmailAddress = emailConfig.RedirectAllEmailsTo;
            }
        }

        if (!string.IsNullOrEmpty(emailConfig.SubjectPrefix))
        {
            subject = emailConfig.SubjectPrefix + subject;
        }

        if (!string.IsNullOrEmpty(emailConfig.SubjectPostfix))
        {
            subject += emailConfig.SubjectPostfix;
        }

        await SendInternal(sender, to, cc, bcc, subject, htmlBody, textBody, attachments);
    }

    /// <inheritdoc />
    public void Send(Action<Exception?> onCompleted, SendableEmail email)
    {
        _ = RunInternal(() => Send(email), onCompleted);
    }

    private static async Task RunInternal(Func<Task> send, Action<Exception?> onCompleted)
    {
        try
        {
            await Task.Run(send).ConfigureAwait(false);
            onCompleted(null);
        }
        catch (Exception ex)
        {
            onCompleted(ex);
        }
    }

    /// <summary>
    /// Sends the email through the concrete provider. Called by <see cref="Send(SendableEmail)"/> after the
    /// <see cref="IEmailConfiguration"/> has been applied, so implementations must not apply it again.
    /// </summary>
    /// <param name="sender">The resolved sender; never <see langword="null"/>.</param>
    /// <param name="to">The primary recipients; contains at least one entry.</param>
    /// <param name="cc">The carbon-copy recipients; may be empty.</param>
    /// <param name="bcc">The blind-carbon-copy recipients; may be empty.</param>
    /// <param name="subject">The subject, including the configured prefix/postfix.</param>
    /// <param name="htmlBody">The HTML body.</param>
    /// <param name="textBody">The optional plain-text body.</param>
    /// <param name="attachments">The attachments; may be empty.</param>
    /// <returns>A task that completes when the provider has accepted the email.</returns>
    protected abstract Task SendInternal(
        IEmailSender sender,
        IEmailRecipient[] to,
        IEmailRecipient[] cc,
        IEmailRecipient[] bcc,
        string subject,
        string htmlBody,
        string? textBody,
        params IEmailAttachment[] attachments);

    /// <inheritdoc />
    public async Task Send(string recipientAddress, string subject, string htmlBody, string textBody, params IEmailAttachment[] attachments)
        => await Send(new SendableEmail("", recipientAddress, subject, htmlBody, textBody, attachments));

    /// <inheritdoc />
    public async Task Send(string senderName, string senderAddress, string replyTo, string recipientName, string recipientAddress, string subject, string htmlBody, string textBody,
        params IEmailAttachment[] attachments)
        => await Send(new SendableEmail(senderName, senderAddress, replyTo, recipientName, recipientAddress, subject, htmlBody, textBody, attachments));

    /// <inheritdoc />
    public async Task Send(IEmailSender sender, IEmailRecipient[] to, string subject, string htmlBody, string? textBody, params IEmailAttachment[] attachments)
        => await Send(new SendableEmail(sender, to, [], [], subject, htmlBody, textBody, attachments));

    /// <inheritdoc />
    public async Task Send(IEmailRecipient[] to, string subject, string htmlBody, string? textBody, params IEmailAttachment[] attachments)
        => await Send(new SendableEmail(to, [], [], subject, htmlBody, textBody, attachments));

    /// <inheritdoc />
    public async Task Send(IEmailRecipient[] to, IEmailRecipient[] cc, IEmailRecipient[] bcc, string subject, string htmlBody, string? textBody, params IEmailAttachment[] attachments)
        => await Send(new SendableEmail(to, cc, bcc, subject, htmlBody, textBody, attachments));

    /// <inheritdoc />
    public async Task Send(IEmailSender sender, IEmailRecipient[] to, IEmailRecipient[] cc, IEmailRecipient[] bcc, string subject, string htmlBody, string? textBody,
        params IEmailAttachment[] attachments)
        => await Send(new SendableEmail(sender, to, cc, bcc, subject, htmlBody, textBody, attachments));

    /// <inheritdoc />
    public void Send(Action<Exception?> onCompleted, string recipientAddress, string subject, string htmlBody, string textBody, params IEmailAttachment[] attachments)
        => Send(onCompleted, new SendableEmail(recipientAddress, subject, htmlBody, textBody, attachments));

    /// <inheritdoc />
    public void Send(Action<Exception?> onCompleted, string senderName, string senderAddress, string replyTo, string recipientName, string recipientAddress, string subject, string htmlBody,
        string textBody, params IEmailAttachment[] attachments)
        => Send(onCompleted, new SendableEmail(senderName, senderAddress, replyTo, recipientName, recipientAddress, subject, htmlBody, textBody, attachments));

    /// <inheritdoc />
    public void Send(Action<Exception?> onCompleted, IEmailSender sender, IEmailRecipient[] to, string subject, string htmlBody, string? textBody, params IEmailAttachment[] attachments)
        => Send(onCompleted, new SendableEmail(sender, to, subject, htmlBody, textBody, attachments));

    /// <inheritdoc />
    public void Send(Action<Exception?> onCompleted, IEmailRecipient[] to, string subject, string htmlBody, string? textBody, params IEmailAttachment[] attachments)
        => Send(onCompleted, new SendableEmail(to, subject, htmlBody, textBody, attachments));

    /// <inheritdoc />
    public void Send(Action<Exception?> onCompleted, IEmailSender sender, IEmailRecipient[] to, IEmailRecipient[] cc, IEmailRecipient[] bcc, string subject, string htmlBody,
        string? textBody, params IEmailAttachment[] attachments)
        => Send(onCompleted, new SendableEmail(sender, to, cc, bcc, subject, htmlBody, textBody, attachments));

    /// <inheritdoc />
    public void Send(Action<Exception?> onCompleted, IEmailRecipient[] to, IEmailRecipient[] cc, IEmailRecipient[] bcc, string subject, string htmlBody, string? textBody,
        params IEmailAttachment[] attachments)
        => Send(onCompleted, new SendableEmail(to, cc, bcc, subject, htmlBody, textBody, attachments));
}
