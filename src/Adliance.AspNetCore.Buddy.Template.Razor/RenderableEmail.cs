using Adliance.AspNetCore.Buddy.Abstractions;

namespace Adliance.AspNetCore.Buddy.Template.Razor;

/// <summary>
/// Describes an email to be rendered by <see cref="IEmailRenderer"/>: recipients, optional sender, attachments, the Razor
/// templates for subject, HTML and text body, and the view model. Constructors taking a <c>templateBaseName</c> use the
/// directory <c>EmailTemplates</c> and the template names <c>{templateBaseName}.Subject</c>, <c>{templateBaseName}.Html</c> and
/// <c>{templateBaseName}.Text</c>.
/// </summary>
/// <param name="to">The primary recipients.</param>
/// <param name="cc">The carbon-copy recipients; may be empty.</param>
/// <param name="bcc">The blind-carbon-copy recipients; may be empty.</param>
/// <param name="templateDirectoryName">The directory below <c>Views</c> that contains the templates.</param>
/// <param name="subjectTemplateName">The name of the subject template (without <c>.cshtml</c>).</param>
/// <param name="htmlTemplateName">The name of the HTML body template.</param>
/// <param name="textTemplateName">The name of the optional text body template.</param>
/// <param name="viewModel">The view model passed to all templates.</param>
/// <param name="attachments">Optional attachments.</param>
public sealed class RenderableEmail(
    IEmailRecipient[] to,
    IEmailRecipient[] cc,
    IEmailRecipient[] bcc,
    string templateDirectoryName,
    string subjectTemplateName,
    string htmlTemplateName,
    string textTemplateName,
    object viewModel,
    params IEmailAttachment[] attachments)
{
    /// <summary>
    /// Name and e-mail address to show as the message origin. <c>null</c> (default) uses the sender from the email configuration.
    /// </summary>
    public IEmailSender? Sender { get; init; }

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
    /// Represents a collection of file attachments that will be included in the message.
    /// </summary>
    public IEmailAttachment[] Attachments { get; } = attachments;

    /// <summary>
    /// The directory the templates are located in.
    /// </summary>
    public string TemplateDirectoryName { get; } = templateDirectoryName;

    /// <summary>
    /// The template's name for the subject of the message.
    /// </summary>
    public string SubjectTemplateName { get; } = subjectTemplateName;

    /// <summary>
    /// The template's name for the html formatted version of the message body.
    /// </summary>
    public string HtmlTemplateName { get; } = htmlTemplateName;

    /// <summary>
    /// The template's name for the plain-text formatted version of the message body.
    /// </summary>
    public string TextTemplateName { get; } = textTemplateName;

    /// <summary>
    /// The view model data for the razor template.
    /// </summary>
    public object ViewModel { get; } = viewModel;

    /// <summary>
    /// Creates an email with explicitly named templates for multiple To recipients (no CC/BCC).
    /// </summary>
    /// <param name="to">The primary recipients.</param>
    /// <param name="templateDirectoryName">The directory below <c>Views</c> that contains the templates.</param>
    /// <param name="subjectTemplateName">The name of the subject template (without <c>.cshtml</c>).</param>
    /// <param name="htmlTemplateName">The name of the HTML body template.</param>
    /// <param name="textTemplateName">The name of the optional text body template.</param>
    /// <param name="viewModel">The view model passed to all templates.</param>
    /// <param name="attachments">Optional attachments.</param>
    public RenderableEmail(IEmailRecipient[] to, string templateDirectoryName, string subjectTemplateName, string htmlTemplateName, string textTemplateName, object viewModel,
        params IEmailAttachment[] attachments) : this(
        to,
        [],
        [],
        templateDirectoryName,
        subjectTemplateName,
        htmlTemplateName,
        textTemplateName,
        viewModel,
        attachments)
    {
    }

    /// <summary>
    /// Creates an email for a single recipient using the templates <c>EmailTemplates/{templateBaseName}.Subject|Html|Text</c>.
    /// </summary>
    /// <param name="recipientAddress">The email address of the recipient; also used as display name.</param>
    /// <param name="templateBaseName">The base name of the templates in <c>Views/EmailTemplates</c>.</param>
    /// <param name="viewModel">The view model passed to all templates.</param>
    /// <param name="attachments">Optional attachments.</param>
    public RenderableEmail(string recipientAddress, string templateBaseName, object viewModel, params IEmailAttachment[] attachments) : this(
        recipientAddress,
        DefaultTemplateDirectoryName,
        ToSubjectTemplateName(templateBaseName),
        ToHtmlTemplateName(templateBaseName),
        ToTextTemplateName(templateBaseName),
        viewModel,
        attachments)
    {
    }

    /// <summary>
    /// Creates an email for To, CC and BCC recipients using the templates <c>EmailTemplates/{templateBaseName}.Subject|Html|Text</c>.
    /// </summary>
    /// <param name="to">The primary recipients.</param>
    /// <param name="cc">The carbon-copy recipients; may be empty.</param>
    /// <param name="bcc">The blind-carbon-copy recipients; may be empty.</param>
    /// <param name="templateBaseName">The base name of the templates in <c>Views/EmailTemplates</c>.</param>
    /// <param name="viewModel">The view model passed to all templates.</param>
    /// <param name="attachments">Optional attachments.</param>
    public RenderableEmail(IEmailRecipient[] to, IEmailRecipient[] cc, IEmailRecipient[] bcc, string templateBaseName, object viewModel, params IEmailAttachment[] attachments) : this(
        to,
        cc,
        bcc,
        DefaultTemplateDirectoryName,
        ToSubjectTemplateName(templateBaseName),
        ToHtmlTemplateName(templateBaseName),
        ToTextTemplateName(templateBaseName),
        viewModel,
        attachments)
    {
    }

    /// <summary>
    /// Creates an email for multiple To recipients using the templates <c>EmailTemplates/{templateBaseName}.Subject|Html|Text</c>.
    /// </summary>
    /// <param name="to">The primary recipients.</param>
    /// <param name="templateBaseName">The base name of the templates in <c>Views/EmailTemplates</c>.</param>
    /// <param name="viewModel">The view model passed to all templates.</param>
    /// <param name="attachments">Optional attachments.</param>
    public RenderableEmail(IEmailRecipient[] to, string templateBaseName, object viewModel, params IEmailAttachment[] attachments) : this(
        to,
        [],
        [],
        DefaultTemplateDirectoryName,
        ToSubjectTemplateName(templateBaseName),
        ToHtmlTemplateName(templateBaseName),
        ToTextTemplateName(templateBaseName),
        viewModel,
        attachments)
    {
    }

    /// <summary>
    /// Creates an email with explicitly named templates for a single recipient.
    /// </summary>
    /// <param name="recipientAddress">The email address of the recipient; also used as display name.</param>
    /// <param name="templateDirectoryName">The directory below <c>Views</c> that contains the templates.</param>
    /// <param name="subjectTemplateName">The name of the subject template (without <c>.cshtml</c>).</param>
    /// <param name="htmlTemplateName">The name of the HTML body template.</param>
    /// <param name="textTemplateName">The name of the optional text body template.</param>
    /// <param name="viewModel">The view model passed to all templates.</param>
    /// <param name="attachments">Optional attachments.</param>
    public RenderableEmail(string recipientAddress, string templateDirectoryName, string subjectTemplateName, string htmlTemplateName, string textTemplateName, object viewModel,
        params IEmailAttachment[] attachments) : this(
        [
            new EmailRecipient
            {
                Name = recipientAddress,
                EmailAddress = recipientAddress,
            }
        ],
        [],
        [],
        templateDirectoryName,
        subjectTemplateName,
        htmlTemplateName,
        textTemplateName,
        viewModel,
        attachments
    )
    {
    }

    private const string DefaultTemplateDirectoryName = "EmailTemplates";
    private static string ToSubjectTemplateName(string baseName) => $"{baseName}.Subject";
    private static string ToHtmlTemplateName(string baseName) => $"{baseName}.Html";
    private static string ToTextTemplateName(string baseName) => $"{baseName}.Text";
}
