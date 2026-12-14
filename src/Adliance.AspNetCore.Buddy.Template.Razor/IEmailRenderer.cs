using System;
using System.Threading.Tasks;
using Adliance.AspNetCore.Buddy.Abstractions;

namespace Adliance.AspNetCore.Buddy.Template.Razor;

/// <summary>
/// Renders emails from Razor templates (subject, HTML body and optional text body) and sends them via the registered
/// <see cref="IEmailer"/>. Register with <see cref="Extensions.BuddyServiceCollectionExtensions.AddRazorEmailRenderer"/>.
/// </summary>
/// <remarks>
/// Overloads taking a <c>templateBaseName</c> use the templates <c>Views/EmailTemplates/{templateBaseName}.Subject.cshtml</c>,
/// <c>.Html.cshtml</c> and <c>.Text.cshtml</c>. Subject, HTML and text are trimmed. The text template is optional; if it is missing
/// or fails to render, the text body is empty. A missing subject or HTML template throws.
/// </remarks>
/// <example>
/// <code>
/// await emailRenderer.RenderAndSend("jane@example.com", "Welcome", new WelcomeViewModel { Name = "Jane" });
/// </code>
/// </example>
public interface IEmailRenderer
{
    /// <summary>
    /// Renders the subject, HTML and text templates of <paramref name="email"/> without sending anything.
    /// </summary>
    /// <param name="email">The email to be rendered.</param>
    /// <returns>A rendered email which can be sent using <see cref="IEmailer.Send(SendableEmail)"/>.</returns>
    /// <exception cref="Exception">The subject or HTML template does not exist or fails to render.</exception>
    Task<SendableEmail> Render(RenderableEmail email);

    /// <summary>
    /// Renders <paramref name="email"/> and sends it fire-and-forget via <see cref="IEmailer.Send(Action{Exception}, SendableEmail)"/>.
    /// The returned task completes after rendering; sending continues in the background.
    /// </summary>
    /// <param name="onCompleted">Callback that fires when e-mail sending has been completed. A null exception indicates success.</param>
    /// <param name="email">The email to be rendered and sent.</param>
    /// <exception cref="Exception">The subject or HTML template does not exist or fails to render (thrown to the caller, not passed to <paramref name="onCompleted"/>).</exception>
    Task RenderAndSend(Action<Exception?> onCompleted, RenderableEmail email);

    /// <summary>
    /// Renders <paramref name="email"/> and sends it via <see cref="IEmailer.Send(SendableEmail)"/>.
    /// </summary>
    /// <param name="email">The email to be rendered and sent.</param>
    /// <exception cref="Exception">A template fails to render or the email provider fails.</exception>
    Task RenderAndSend(RenderableEmail email);

    /// <summary>
    /// Renders the templates <c>EmailTemplates/{templateBaseName}.Subject|Html|Text</c> and sends the result to a single recipient.
    /// The sender is taken from the email configuration.
    /// </summary>
    /// <param name="recipientAddress">The email address of the recipient; also used as display name.</param>
    /// <param name="templateBaseName">The base name of the templates in <c>Views/EmailTemplates</c>.</param>
    /// <param name="viewModel">The view model passed to all templates.</param>
    /// <param name="attachments">Optional attachments, e.g. a <c>PdfRendererResult</c>.</param>
    Task RenderAndSend(string recipientAddress, string templateBaseName, object viewModel, params IEmailAttachment[] attachments);

    /// <summary>
    /// Renders the templates <c>EmailTemplates/{templateBaseName}.Subject|Html|Text</c> and sends the result to To, CC and BCC recipients.
    /// </summary>
    /// <param name="to">The primary recipients; must contain at least one entry.</param>
    /// <param name="cc">The carbon-copy recipients; may be empty.</param>
    /// <param name="bcc">The blind-carbon-copy recipients; may be empty.</param>
    /// <param name="templateBaseName">The base name of the templates in <c>Views/EmailTemplates</c>.</param>
    /// <param name="viewModel">The view model passed to all templates.</param>
    /// <param name="attachments">Optional attachments.</param>
    Task RenderAndSend(IEmailRecipient[] to, IEmailRecipient[] cc, IEmailRecipient[] bcc, string templateBaseName, object viewModel, params IEmailAttachment[] attachments);

    /// <summary>
    /// Renders the templates <c>EmailTemplates/{templateBaseName}.Subject|Html|Text</c> and sends the result to multiple recipients.
    /// </summary>
    /// <param name="to">The primary recipients; must contain at least one entry.</param>
    /// <param name="templateBaseName">The base name of the templates in <c>Views/EmailTemplates</c>.</param>
    /// <param name="viewModel">The view model passed to all templates.</param>
    /// <param name="attachments">Optional attachments.</param>
    Task RenderAndSend(IEmailRecipient[] to, string templateBaseName, object viewModel, params IEmailAttachment[] attachments);

    /// <summary>
    /// Renders explicitly named templates from a custom directory and sends the result to a single recipient.
    /// </summary>
    /// <param name="recipientAddress">The email address of the recipient; also used as display name.</param>
    /// <param name="templateDirectoryName">The directory below <c>Views</c> that contains the templates.</param>
    /// <param name="subjectTemplateName">The name of the subject template (without <c>.cshtml</c>).</param>
    /// <param name="htmlTemplateName">The name of the HTML body template.</param>
    /// <param name="textTemplateName">The name of the optional text body template.</param>
    /// <param name="viewModel">The view model passed to all templates.</param>
    /// <param name="attachments">Optional attachments.</param>
    Task RenderAndSend(string recipientAddress, string templateDirectoryName, string subjectTemplateName, string htmlTemplateName, string textTemplateName, object viewModel, params IEmailAttachment[] attachments);

    /// <summary>
    /// Renders explicitly named templates from a custom directory and sends the result to To, CC and BCC recipients.
    /// </summary>
    /// <param name="to">The primary recipients; must contain at least one entry.</param>
    /// <param name="cc">The carbon-copy recipients; may be empty.</param>
    /// <param name="bcc">The blind-carbon-copy recipients; may be empty.</param>
    /// <param name="templateDirectoryName">The directory below <c>Views</c> that contains the templates.</param>
    /// <param name="subjectTemplateName">The name of the subject template (without <c>.cshtml</c>).</param>
    /// <param name="htmlTemplateName">The name of the HTML body template.</param>
    /// <param name="textTemplateName">The name of the optional text body template.</param>
    /// <param name="viewModel">The view model passed to all templates.</param>
    /// <param name="attachments">Optional attachments.</param>
    Task RenderAndSend(IEmailRecipient[] to, IEmailRecipient[] cc, IEmailRecipient[] bcc, string templateDirectoryName, string subjectTemplateName, string htmlTemplateName, string textTemplateName, object viewModel, params IEmailAttachment[] attachments);

    /// <summary>
    /// Renders explicitly named templates from a custom directory and sends the result to multiple recipients.
    /// </summary>
    /// <param name="to">The primary recipients; must contain at least one entry.</param>
    /// <param name="templateDirectoryName">The directory below <c>Views</c> that contains the templates.</param>
    /// <param name="subjectTemplateName">The name of the subject template (without <c>.cshtml</c>).</param>
    /// <param name="htmlTemplateName">The name of the HTML body template.</param>
    /// <param name="textTemplateName">The name of the optional text body template.</param>
    /// <param name="viewModel">The view model passed to all templates.</param>
    /// <param name="attachments">Optional attachments.</param>
    Task RenderAndSend(IEmailRecipient[] to, string templateDirectoryName, string subjectTemplateName, string htmlTemplateName, string textTemplateName, object viewModel, params IEmailAttachment[] attachments);

}
