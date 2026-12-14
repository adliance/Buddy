using System;
using System.Threading.Tasks;

namespace Adliance.AspNetCore.Buddy.Abstractions;

/// <summary>
/// Specifies the contract for an email provider. Implementations (SMTP, SendGrid, Mailjet, Azure Communication Services, ...)
/// live in the separate <c>Adliance.AspNetCore.Buddy.Email.*</c> packages and are registered via their
/// <c>AddXyz()</c> extension on <see cref="IBuddyServiceCollection"/>; inject <see cref="IEmailer"/> to send mail.
/// </summary>
/// <remarks>
/// <para>
/// All overloads are convenience wrappers that build a <see cref="SendableEmail"/> and end up in <see cref="Send(SendableEmail)"/>.
/// Implementations derived from <see cref="EmailerBase"/> apply the <see cref="IEmailConfiguration"/> as follows before sending:
/// </para>
/// <list type="bullet">
/// <item><description>If <see cref="IEmailConfiguration.Disable"/> is <see langword="true"/>, nothing is sent and the call completes successfully.</description></item>
/// <item><description>If no sender is given, <see cref="IEmailConfiguration.SenderName"/>, <see cref="IEmailConfiguration.SenderAddress"/> and
/// <see cref="IEmailConfiguration.ReplyToAddress"/> are used.</description></item>
/// <item><description>If there is no "To" recipient, an <see cref="Exception"/> is thrown.</description></item>
/// <item><description>If <see cref="IEmailConfiguration.RedirectAllEmailsTo"/> is set, the <see cref="IEmailRecipient.EmailAddress"/> of every
/// To/CC/BCC recipient is overwritten with that address. This mutates the recipient objects you passed in.</description></item>
/// <item><description><see cref="IEmailConfiguration.SubjectPrefix"/> and <see cref="IEmailConfiguration.SubjectPostfix"/> are added to the subject.</description></item>
/// </list>
/// <para>
/// The <c>Send(Action&lt;Exception?&gt; onCompleted, ...)</c> overloads are fire-and-forget: they return immediately, send on a thread-pool thread
/// and report the outcome via the callback instead of throwing.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// public class MyService(IEmailer emailer)
/// {
///     public async Task Notify()
///     {
///         // sender is taken from IEmailConfiguration
///         await emailer.Send(
///             [new EmailRecipient { Name = "Jane Doe", EmailAddress = "jane@example.com" }],
///             "Hello",
///             "&lt;p&gt;Hello Jane&lt;/p&gt;",
///             "Hello Jane");
///     }
/// }
/// </code>
/// </example>
public interface IEmailer
{
    /// <summary>
    /// Asynchronously sends the specified <paramref name="email"/>. All other overloads delegate to this method.
    /// </summary>
    /// <param name="email">The email to send. If <see cref="SendableEmail.Sender"/> is <see langword="null"/>, the sender from <see cref="IEmailConfiguration"/> is used.</param>
    /// <returns>A task that completes when the provider has accepted the message (or immediately if sending is disabled).</returns>
    /// <exception cref="Exception">Thrown when <see cref="SendableEmail.To"/> is empty, or when the underlying provider fails.</exception>
    Task Send(SendableEmail email);

    /// <summary>
    /// Asynchronously sends an email to a single recipient, using the sender from <see cref="IEmailConfiguration"/>.
    /// </summary>
    /// <param name="recipientAddress">The email address of the recipient (no display name is set).</param>
    /// <param name="subject">The subject of the email.</param>
    /// <param name="htmlBody">The HTML body of the email.</param>
    /// <param name="textBody">The plain-text body of the email.</param>
    /// <param name="attachments">Optional file attachments.</param>
    /// <returns>A task that completes when the email was handed to the provider.</returns>
    Task Send(string recipientAddress, string subject, string htmlBody, string textBody, params IEmailAttachment[] attachments);

    /// <summary>
    /// Asynchronously sends an email to a single recipient with an explicit sender.
    /// </summary>
    /// <param name="senderName">The display name of the sender; also used as the reply-to display name.</param>
    /// <param name="senderAddress">The email address of the sender.</param>
    /// <param name="replyTo">The reply-to email address.</param>
    /// <param name="recipientName">The display name of the recipient.</param>
    /// <param name="recipientAddress">The email address of the recipient.</param>
    /// <param name="subject">The subject of the email.</param>
    /// <param name="htmlBody">The HTML body of the email.</param>
    /// <param name="textBody">The plain-text body of the email.</param>
    /// <param name="attachments">Optional file attachments.</param>
    /// <returns>A task that completes when the email was handed to the provider.</returns>
    Task Send(string senderName, string senderAddress, string replyTo, string recipientName, string recipientAddress, string subject, string htmlBody, string textBody, params IEmailAttachment[] attachments);

    /// <summary>
    /// Asynchronously sends an email with an explicit sender to multiple To, CC and BCC recipients.
    /// </summary>
    /// <param name="sender">The sender (name, address and optional reply-to).</param>
    /// <param name="to">The primary recipients; must contain at least one entry.</param>
    /// <param name="cc">The carbon-copy recipients; may be empty.</param>
    /// <param name="bcc">The blind-carbon-copy recipients; may be empty.</param>
    /// <param name="subject">The subject of the email.</param>
    /// <param name="htmlBody">The HTML body of the email.</param>
    /// <param name="textBody">The optional plain-text body of the email.</param>
    /// <param name="attachments">Optional file attachments.</param>
    /// <returns>A task that completes when the email was handed to the provider.</returns>
    Task Send(IEmailSender sender, IEmailRecipient[] to, IEmailRecipient[] cc, IEmailRecipient[] bcc, string subject, string htmlBody, string? textBody, params IEmailAttachment[] attachments);

    /// <summary>
    /// Asynchronously sends an email to multiple To, CC and BCC recipients, using the sender from <see cref="IEmailConfiguration"/>.
    /// </summary>
    /// <param name="to">The primary recipients; must contain at least one entry.</param>
    /// <param name="cc">The carbon-copy recipients; may be empty.</param>
    /// <param name="bcc">The blind-carbon-copy recipients; may be empty.</param>
    /// <param name="subject">The subject of the email.</param>
    /// <param name="htmlBody">The HTML body of the email.</param>
    /// <param name="textBody">The optional plain-text body of the email.</param>
    /// <param name="attachments">Optional file attachments.</param>
    /// <returns>A task that completes when the email was handed to the provider.</returns>
    Task Send(IEmailRecipient[] to, IEmailRecipient[] cc, IEmailRecipient[] bcc, string subject, string htmlBody, string? textBody, params IEmailAttachment[] attachments);

    /// <summary>
    /// Asynchronously sends an email with an explicit sender to multiple recipients.
    /// </summary>
    /// <param name="sender">The sender (name, address and optional reply-to).</param>
    /// <param name="to">The primary recipients; must contain at least one entry.</param>
    /// <param name="subject">The subject of the email.</param>
    /// <param name="htmlBody">The HTML body of the email.</param>
    /// <param name="textBody">The optional plain-text body of the email.</param>
    /// <param name="attachments">Optional file attachments.</param>
    /// <returns>A task that completes when the email was handed to the provider.</returns>
    Task Send(IEmailSender sender, IEmailRecipient[] to, string subject, string htmlBody, string? textBody, params IEmailAttachment[] attachments);

    /// <summary>
    /// Asynchronously sends an email to multiple recipients, using the sender from <see cref="IEmailConfiguration"/>.
    /// </summary>
    /// <param name="to">The primary recipients; must contain at least one entry.</param>
    /// <param name="subject">The subject of the email.</param>
    /// <param name="htmlBody">The HTML body of the email.</param>
    /// <param name="textBody">The optional plain-text body of the email.</param>
    /// <param name="attachments">Optional file attachments.</param>
    /// <returns>A task that completes when the email was handed to the provider.</returns>
    Task Send(IEmailRecipient[] to, string subject, string htmlBody, string? textBody, params IEmailAttachment[] attachments);

    /// <summary>
    /// Fire-and-forget variant of <see cref="Send(string, string, string, string, IEmailAttachment[])"/>. Returns immediately;
    /// <paramref name="onCompleted"/> is invoked on a thread-pool thread with <see langword="null"/> on success or the exception on failure.
    /// </summary>
    /// <param name="onCompleted">Callback invoked once sending has finished. Should not throw.</param>
    /// <param name="recipientAddress">The email address of the recipient (no display name is set).</param>
    /// <param name="subject">The subject of the email.</param>
    /// <param name="htmlBody">The HTML body of the email.</param>
    /// <param name="textBody">The plain-text body of the email.</param>
    /// <param name="attachments">Optional file attachments.</param>
    void Send(Action<Exception?> onCompleted, string recipientAddress, string subject, string htmlBody, string textBody, params IEmailAttachment[] attachments);

    /// <summary>
    /// Fire-and-forget variant of <see cref="Send(string, string, string, string, string, string, string, string, IEmailAttachment[])"/>. Returns immediately;
    /// <paramref name="onCompleted"/> is invoked on a thread-pool thread with <see langword="null"/> on success or the exception on failure.
    /// </summary>
    /// <param name="onCompleted">Callback invoked once sending has finished. Should not throw.</param>
    /// <param name="senderName">The display name of the sender; also used as the reply-to display name.</param>
    /// <param name="senderAddress">The email address of the sender.</param>
    /// <param name="replyTo">The reply-to email address.</param>
    /// <param name="recipientName">The display name of the recipient.</param>
    /// <param name="recipientAddress">The email address of the recipient.</param>
    /// <param name="subject">The subject of the email.</param>
    /// <param name="htmlBody">The HTML body of the email.</param>
    /// <param name="textBody">The plain-text body of the email.</param>
    /// <param name="attachments">Optional file attachments.</param>
    void Send(Action<Exception?> onCompleted, string senderName, string senderAddress, string replyTo, string recipientName, string recipientAddress, string subject, string htmlBody, string textBody, params IEmailAttachment[] attachments);

    /// <summary>
    /// Fire-and-forget variant of <see cref="Send(IEmailSender, IEmailRecipient[], IEmailRecipient[], IEmailRecipient[], string, string, string?, IEmailAttachment[])"/>.
    /// Returns immediately; <paramref name="onCompleted"/> is invoked on a thread-pool thread with <see langword="null"/> on success or the exception on failure.
    /// </summary>
    /// <param name="onCompleted">Callback invoked once sending has finished. Should not throw.</param>
    /// <param name="sender">The sender (name, address and optional reply-to).</param>
    /// <param name="to">The primary recipients; must contain at least one entry.</param>
    /// <param name="cc">The carbon-copy recipients; may be empty.</param>
    /// <param name="bcc">The blind-carbon-copy recipients; may be empty.</param>
    /// <param name="subject">The subject of the email.</param>
    /// <param name="htmlBody">The HTML body of the email.</param>
    /// <param name="textBody">The optional plain-text body of the email.</param>
    /// <param name="attachments">Optional file attachments.</param>
    void Send(Action<Exception?> onCompleted, IEmailSender sender, IEmailRecipient[] to, IEmailRecipient[] cc, IEmailRecipient[] bcc, string subject, string htmlBody, string? textBody, params IEmailAttachment[] attachments);

    /// <summary>
    /// Fire-and-forget variant of <see cref="Send(IEmailRecipient[], IEmailRecipient[], IEmailRecipient[], string, string, string?, IEmailAttachment[])"/>.
    /// Returns immediately; <paramref name="onCompleted"/> is invoked on a thread-pool thread with <see langword="null"/> on success or the exception on failure.
    /// </summary>
    /// <param name="onCompleted">Callback invoked once sending has finished. Should not throw.</param>
    /// <param name="to">The primary recipients; must contain at least one entry.</param>
    /// <param name="cc">The carbon-copy recipients; may be empty.</param>
    /// <param name="bcc">The blind-carbon-copy recipients; may be empty.</param>
    /// <param name="subject">The subject of the email.</param>
    /// <param name="htmlBody">The HTML body of the email.</param>
    /// <param name="textBody">The optional plain-text body of the email.</param>
    /// <param name="attachments">Optional file attachments.</param>
    void Send(Action<Exception?> onCompleted, IEmailRecipient[] to, IEmailRecipient[] cc, IEmailRecipient[] bcc, string subject, string htmlBody, string? textBody, params IEmailAttachment[] attachments);

    /// <summary>
    /// Fire-and-forget variant of <see cref="Send(IEmailSender, IEmailRecipient[], string, string, string?, IEmailAttachment[])"/>.
    /// Returns immediately; <paramref name="onCompleted"/> is invoked on a thread-pool thread with <see langword="null"/> on success or the exception on failure.
    /// </summary>
    /// <param name="onCompleted">Callback invoked once sending has finished. Should not throw.</param>
    /// <param name="sender">The sender (name, address and optional reply-to).</param>
    /// <param name="to">The primary recipients; must contain at least one entry.</param>
    /// <param name="subject">The subject of the email.</param>
    /// <param name="htmlBody">The HTML body of the email.</param>
    /// <param name="textBody">The optional plain-text body of the email.</param>
    /// <param name="attachments">Optional file attachments.</param>
    void Send(Action<Exception?> onCompleted, IEmailSender sender, IEmailRecipient[] to, string subject, string htmlBody, string? textBody, params IEmailAttachment[] attachments);

    /// <summary>
    /// Fire-and-forget variant of <see cref="Send(IEmailRecipient[], string, string, string?, IEmailAttachment[])"/>.
    /// Returns immediately; <paramref name="onCompleted"/> is invoked on a thread-pool thread with <see langword="null"/> on success or the exception on failure.
    /// </summary>
    /// <param name="onCompleted">Callback invoked once sending has finished. Should not throw.</param>
    /// <param name="to">The primary recipients; must contain at least one entry.</param>
    /// <param name="subject">The subject of the email.</param>
    /// <param name="htmlBody">The HTML body of the email.</param>
    /// <param name="textBody">The optional plain-text body of the email.</param>
    /// <param name="attachments">Optional file attachments.</param>
    void Send(Action<Exception?> onCompleted, IEmailRecipient[] to, string subject, string htmlBody, string? textBody, params IEmailAttachment[] attachments);

    /// <summary>
    /// Fire-and-forget variant of <see cref="Send(SendableEmail)"/>. Returns immediately; <paramref name="onCompleted"/> is invoked on a
    /// thread-pool thread with <see langword="null"/> on success (also when sending is disabled) or with the exception on failure.
    /// Exceptions are never thrown to the caller.
    /// </summary>
    /// <param name="onCompleted">Callback invoked once sending has finished. Should not throw.</param>
    /// <param name="email">The email to send.</param>
    void Send(Action<Exception?> onCompleted, SendableEmail email);
}
