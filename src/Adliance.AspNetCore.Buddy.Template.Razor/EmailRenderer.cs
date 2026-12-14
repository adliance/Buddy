using System;
using System.Threading.Tasks;
using Adliance.AspNetCore.Buddy.Abstractions;

namespace Adliance.AspNetCore.Buddy.Template.Razor;

/// <summary>
/// Default <see cref="IEmailRenderer"/>: renders the templates with <see cref="ITemplater"/> and sends the result with
/// <see cref="IEmailer"/>. All members are virtual so they can be overridden.
/// </summary>
/// <param name="templater">Renders the Razor templates.</param>
/// <param name="mailer">Sends the rendered email.</param>
public class EmailRenderer(ITemplater templater, IEmailer mailer) : IEmailRenderer
{
    /// <inheritdoc />
    public virtual async Task<SendableEmail> Render(RenderableEmail email)
    {
        var subject = (await templater.Render(email.TemplateDirectoryName, email.SubjectTemplateName, email.ViewModel)).Trim();
        var html = (await templater.Render(email.TemplateDirectoryName, email.HtmlTemplateName, email.ViewModel)).Trim();

        string text;
        try
        {
            text = (await templater.Render(email.TemplateDirectoryName, $"{email.TextTemplateName}", email.ViewModel)).Trim();
        }
        catch // support e-mails without a text version, just to avoid having to "duplicate" the HTML template all the time
        {
            text = "";
        }

        return new SendableEmail(email.Sender, email.To, email.Cc, email.Bcc, subject, html, text, email.Attachments);
    }

    /// <inheritdoc />
    public virtual async Task RenderAndSend(RenderableEmail email)
    {
        await mailer.Send(await Render(email));
    }

    /// <inheritdoc />
    public virtual async Task RenderAndSend(Action<Exception?> onCompleted, RenderableEmail email)
    {
        var sendableEmail = await Render(email);
        mailer.Send(onCompleted, sendableEmail);
    }

    /// <inheritdoc />
    public virtual async Task RenderAndSend(string recipientAddress, string templateBaseName, object viewModel, params IEmailAttachment[] attachments)
        => await RenderAndSend(new RenderableEmail(recipientAddress, templateBaseName, viewModel, attachments));

    /// <inheritdoc />
    public virtual async Task RenderAndSend(IEmailRecipient[] to, IEmailRecipient[] cc, IEmailRecipient[] bcc, string templateBaseName, object viewModel, params IEmailAttachment[] attachments)
        => await RenderAndSend(new RenderableEmail(to, cc, bcc, templateBaseName, viewModel, attachments));

    /// <inheritdoc />
    public virtual async Task RenderAndSend(IEmailRecipient[] to, string templateBaseName, object viewModel, params IEmailAttachment[] attachments)
        => await RenderAndSend(new RenderableEmail(to, templateBaseName, viewModel, attachments));

    /// <inheritdoc />
    public virtual async Task RenderAndSend(string recipientAddress, string templateDirectoryName, string subjectTemplateName, string htmlTemplateName, string textTemplateName, object viewModel,
        params IEmailAttachment[] attachments)
        => await RenderAndSend(new RenderableEmail(recipientAddress, templateDirectoryName, subjectTemplateName, htmlTemplateName, textTemplateName, viewModel, attachments));

    /// <inheritdoc />
    public virtual async Task RenderAndSend(IEmailRecipient[] to, IEmailRecipient[] cc, IEmailRecipient[] bcc, string templateDirectoryName, string subjectTemplateName, string htmlTemplateName,
        string textTemplateName, object viewModel, params IEmailAttachment[] attachments)
        => await RenderAndSend(new RenderableEmail(to, cc, bcc, templateDirectoryName, subjectTemplateName, htmlTemplateName, textTemplateName, viewModel, attachments));

    /// <inheritdoc />
    public virtual async Task RenderAndSend(IEmailRecipient[] to, string templateDirectoryName, string subjectTemplateName, string htmlTemplateName, string textTemplateName, object viewModel,
        params IEmailAttachment[] attachments)
        => await RenderAndSend(new RenderableEmail(to, templateDirectoryName, subjectTemplateName, htmlTemplateName, textTemplateName, viewModel, attachments));
}
