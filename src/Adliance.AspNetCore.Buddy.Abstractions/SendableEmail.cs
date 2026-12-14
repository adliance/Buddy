namespace Adliance.AspNetCore.Buddy.Abstractions;

/// <summary>
/// An immutable description of an email (sender, recipients, subject, bodies, attachments) that can be passed to
/// <see cref="IEmailer.Send(SendableEmail)"/>. The arrays are not copied, so the recipient objects stay shared with the caller.
/// </summary>
/// <param name="sender">The sender, or <see langword="null"/> to use the sender from <see cref="IEmailConfiguration"/>.</param>
/// <param name="to">The primary recipients; must contain at least one entry when sent.</param>
/// <param name="cc">The carbon-copy recipients; may be empty.</param>
/// <param name="bcc">The blind-carbon-copy recipients; may be empty.</param>
/// <param name="subject">The subject of the email (the configured prefix/postfix is added when sending).</param>
/// <param name="htmlBody">The HTML body of the email.</param>
/// <param name="textBody">The optional plain-text body of the email.</param>
/// <param name="attachments">The attachments; may be empty.</param>
public sealed class SendableEmail(
    IEmailSender? sender,
    IEmailRecipient[] to,
    IEmailRecipient[] cc,
    IEmailRecipient[] bcc,
    string subject,
    string htmlBody,
    string? textBody,
    IEmailAttachment[] attachments)
{
    /// <summary>
    /// Name and email address to show as the message origin.
    /// </summary>
    /// <remarks>
    /// If <see langword="null"/>, <see cref="EmailerBase"/> uses <see cref="IEmailConfiguration.SenderName"/>,
    /// <see cref="IEmailConfiguration.SenderAddress"/> and <see cref="IEmailConfiguration.ReplyToAddress"/>.
    /// </remarks>
    public IEmailSender? Sender { get; } = sender;

    /// <summary>
    /// The addresses in the To header are the primary recipients of the message.
    /// </summary>
    public IEmailRecipient[] To { get; } = to;

    /// <summary>
    /// The addresses in the CC header are the secondary recipients of the message, which should receive a copy.
    /// </summary>
    public IEmailRecipient[] Cc { get; } = cc;

    /// <summary>
    /// The addresses in the BCC header are secondary recipients of the message, which should receive a copy without information about other recipients.
    /// </summary>
    public IEmailRecipient[] Bcc { get; } = bcc;

    /// <summary>
    /// The subject of the message, without the configured <see cref="IEmailConfiguration.SubjectPrefix"/>/<see cref="IEmailConfiguration.SubjectPostfix"/>.
    /// </summary>
    public string Subject { get; } = subject;

    /// <summary>
    /// Represents the html formatted version of the message body.
    /// </summary>
    public string HtmlBody { get; } = htmlBody;

    /// <summary>
    /// Represents the plain-text formatted version of the message body; <see langword="null"/> if only an HTML body is sent.
    /// </summary>
    public string? TextBody { get; } = textBody;

    /// <summary>
    /// Represents a collection of file attachments that will be included in the message.
    /// </summary>
    public IEmailAttachment[] Attachments { get; } = attachments;

    /// <summary>
    /// Creates an email to a single recipient, using the sender from <see cref="IEmailConfiguration"/>.
    /// </summary>
    /// <param name="recipientName">The display name of the recipient.</param>
    /// <param name="recipientAddress">The email address of the recipient.</param>
    /// <param name="subject">The subject of the email.</param>
    /// <param name="htmlBody">The HTML body of the email.</param>
    /// <param name="textBody">The plain-text body of the email.</param>
    /// <param name="attachments">Optional file attachments.</param>
    public SendableEmail(string recipientName, string recipientAddress, string subject, string htmlBody, string textBody, params IEmailAttachment[] attachments) :
        this(sender: null,
            [
                new EmailRecipient
                {
                    Name = recipientName,
                    EmailAddress = recipientAddress
                }
            ],
            subject, htmlBody, textBody, attachments)
    {
    }

    /// <summary>
    /// Creates an email to a single recipient with an explicit sender. <paramref name="senderName"/> is also used as reply-to display name.
    /// </summary>
    /// <param name="senderName">The display name of the sender.</param>
    /// <param name="senderAddress">The email address of the sender.</param>
    /// <param name="replyTo">The reply-to email address.</param>
    /// <param name="recipientName">The display name of the recipient.</param>
    /// <param name="recipientAddress">The email address of the recipient.</param>
    /// <param name="subject">The subject of the email.</param>
    /// <param name="htmlBody">The HTML body of the email.</param>
    /// <param name="textBody">The plain-text body of the email.</param>
    /// <param name="attachments">Optional file attachments.</param>
    public SendableEmail(
        string senderName,
        string senderAddress,
        string replyTo,
        string recipientName,
        string recipientAddress,
        string subject,
        string htmlBody,
        string textBody,
        params IEmailAttachment[] attachments) : this(
        new EmailSender
        {
            Name = senderName,
            EmailAddress = senderAddress,
            ReplyToEmailAddress = replyTo,
            ReplyToName = senderName
        },
        [
            new EmailRecipient
            {
                Name = recipientName,
                EmailAddress = recipientAddress
            }
        ],
        subject, htmlBody, textBody, attachments
    )
    {
    }

    /// <summary>
    /// Creates an email to multiple recipients without CC/BCC.
    /// </summary>
    /// <param name="sender">The sender, or <see langword="null"/> to use the sender from <see cref="IEmailConfiguration"/>.</param>
    /// <param name="to">The primary recipients.</param>
    /// <param name="subject">The subject of the email.</param>
    /// <param name="htmlBody">The HTML body of the email.</param>
    /// <param name="textBody">The optional plain-text body of the email.</param>
    /// <param name="attachments">Optional file attachments.</param>
    public SendableEmail(IEmailSender? sender, IEmailRecipient[] to, string subject, string htmlBody, string? textBody, params IEmailAttachment[] attachments)
        : this(sender, to, [], [], subject, htmlBody, textBody, attachments)
    {
    }

    /// <summary>
    /// Creates an email to a single recipient (without display name), using the sender from <see cref="IEmailConfiguration"/>.
    /// </summary>
    /// <param name="recipientAddress">The email address of the recipient.</param>
    /// <param name="subject">The subject of the email.</param>
    /// <param name="htmlBody">The HTML body of the email.</param>
    /// <param name="textBody">The plain-text body of the email.</param>
    /// <param name="attachments">Optional file attachments.</param>
    public SendableEmail(string recipientAddress, string subject, string htmlBody, string textBody, params IEmailAttachment[] attachments)
        : this("", recipientAddress, subject, htmlBody, textBody, attachments)
    {
    }

    /// <summary>
    /// Creates an email to multiple recipients without CC/BCC, using the sender from <see cref="IEmailConfiguration"/>.
    /// </summary>
    /// <param name="to">The primary recipients.</param>
    /// <param name="subject">The subject of the email.</param>
    /// <param name="htmlBody">The HTML body of the email.</param>
    /// <param name="textBody">The optional plain-text body of the email.</param>
    /// <param name="attachments">Optional file attachments.</param>
    public SendableEmail(IEmailRecipient[] to, string subject, string htmlBody, string? textBody, params IEmailAttachment[] attachments)
        : this(to, [], [], subject, htmlBody, textBody, attachments)
    {
    }

    /// <summary>
    /// Creates an email to To, CC and BCC recipients, using the sender from <see cref="IEmailConfiguration"/>.
    /// </summary>
    /// <param name="to">The primary recipients.</param>
    /// <param name="cc">The carbon-copy recipients; may be empty.</param>
    /// <param name="bcc">The blind-carbon-copy recipients; may be empty.</param>
    /// <param name="subject">The subject of the email.</param>
    /// <param name="htmlBody">The HTML body of the email.</param>
    /// <param name="textBody">The optional plain-text body of the email.</param>
    /// <param name="attachments">Optional file attachments.</param>
    public SendableEmail(IEmailRecipient[] to, IEmailRecipient[] cc, IEmailRecipient[] bcc, string subject, string htmlBody, string? textBody, params IEmailAttachment[] attachments)
        : this(null, to, cc, bcc, subject, htmlBody, textBody, attachments)
    {
    }
}
