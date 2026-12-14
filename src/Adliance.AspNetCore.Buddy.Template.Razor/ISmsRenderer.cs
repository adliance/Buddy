using System.Threading.Tasks;

namespace Adliance.AspNetCore.Buddy.Template.Razor;

/// <summary>
/// Renders an SMS text from a Razor template and sends it via the registered <see cref="Adliance.AspNetCore.Buddy.Abstractions.ISmser"/>
/// (e.g. from <c>Adliance.AspNetCore.Buddy.Sms.Twilio</c>). Register with
/// <see cref="Extensions.BuddyServiceCollectionExtensions.AddRazorSmsRenderer"/>.
/// </summary>
/// <remarks>
/// The rendered text is trimmed. If the template does not exist or fails to render, the error is swallowed and an
/// <b>empty</b> SMS is sent.
/// </remarks>
public interface ISmsRenderer
{
    /// <summary>
    /// Renders the template <c>Views/SmsTemplates/{templateBaseName}.cshtml</c> and sends the result as a SMS.
    /// </summary>
    /// <param name="recipientAddress">The phone number of the recipient, preferably in E.164 format (e.g. <c>+436641234567</c>).</param>
    /// <param name="templateBaseName">The template's base name.</param>
    /// <param name="viewModel">The view model data for the razor template.</param>
    Task RenderAndSendAsync(string recipientAddress, string templateBaseName, object viewModel);

    /// <summary>
    /// Renders a razor template with name <paramref name="textTemplateName"/> provided in the
    /// <paramref name="templateDirectoryName"/> directory and sends the result as a SMS.
    /// </summary>
    /// <param name="recipientAddress">The phone number of the recipient, preferably in E.164 format (e.g. <c>+436641234567</c>).</param>
    /// <param name="templateDirectoryName">The directory below <c>Views</c> the template is located in.</param>
    /// <param name="textTemplateName">The template's name, without <c>.cshtml</c>.</param>
    /// <param name="viewModel">The view model data for the razor template.</param>
    Task RenderAndSendAsync(string recipientAddress, string templateDirectoryName, string textTemplateName, object viewModel);
}
