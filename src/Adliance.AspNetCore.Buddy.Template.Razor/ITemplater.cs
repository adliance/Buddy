using System.Threading.Tasks;

namespace Adliance.AspNetCore.Buddy.Template.Razor;

/// <summary>
/// Renders a Razor view (<c>.cshtml</c>) with a view model into a string, outside of a controller action.
/// Register with <see cref="Extensions.BuddyServiceCollectionExtensions.AddRazorTemplater"/>; the default implementation is
/// <see cref="RazorTemplater"/>.
/// </summary>
/// <example>
/// <code>
/// // renders Views/Reports/Summary.cshtml
/// string html = await templater.Render("Reports", "Summary", viewModel);
/// </code>
/// </example>
public interface ITemplater
{
    /// <summary>
    /// Renders the Razor template <c>Views/{directoryName}/{templateName}.cshtml</c> (or <c>Views/Shared/{templateName}.cshtml</c>).
    /// </summary>
    /// <param name="directoryName">The directory below <c>Views</c> containing the template.</param>
    /// <param name="templateName">The template's name, without <c>.cshtml</c>.</param>
    /// <param name="viewModel">The view model data for the razor template.</param>
    /// <returns>The rendered template as string (not trimmed).</returns>
    Task<string> Render(string directoryName, string templateName, object viewModel);
}
