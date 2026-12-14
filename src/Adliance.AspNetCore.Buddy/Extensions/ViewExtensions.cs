using Microsoft.AspNetCore.Mvc.Localization;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Adliance.AspNetCore.Buddy.Extensions;

/// <summary>
/// Helpers to pass the page title and a page CSS class from a view to its layout via <c>ViewBag</c>
/// (<c>ViewBag.pageTitle</c> and <c>ViewBag.pageCssClass</c>).
/// </summary>
/// <example>
/// <code>
/// @* in the view *@
/// @{ ViewContext.SetTitle("Orders"); ViewContext.SetCssClass("page-orders"); }
///
/// @* in _Layout.cshtml *@
/// &lt;title&gt;@ViewContext.GetTitle()&lt;/title&gt;
/// &lt;body class="@ViewContext.GetCssClass()"&gt;
/// </code>
/// </example>
public static class ViewExtensions
{
    /// <summary>
    /// Stores a CSS class for the page in <c>ViewBag.pageCssClass</c>.
    /// </summary>
    /// <param name="view">The current view context (<c>ViewContext</c> in Razor).</param>
    /// <param name="cssClass">The CSS class.</param>
    public static void SetCssClass(this ViewContext view, string cssClass)
    {
        view.ViewBag.pageCssClass = cssClass;
    }

    /// <summary>
    /// Returns the CSS class stored by <see cref="SetCssClass"/>.
    /// </summary>
    /// <param name="view">The current view context.</param>
    /// <returns>The CSS class, or <see langword="null"/> if none was set (despite the non-nullable return type).</returns>
    public static string GetCssClass(this ViewContext view)
    {
        return view.ViewBag.pageCssClass;
    }

    /// <summary>
    /// Stores the page title in <c>ViewBag.pageTitle</c>.
    /// </summary>
    /// <param name="view">The current view context.</param>
    /// <param name="title">The page title.</param>
    public static void SetTitle(this ViewContext view, string title)
    {
        view.ViewBag.pageTitle = title;
    }

    /// <summary>
    /// Stores the value of a localized string (e.g. from <c>IViewLocalizer</c>) as page title in <c>ViewBag.pageTitle</c>.
    /// </summary>
    /// <param name="view">The current view context.</param>
    /// <param name="title">The localized page title; its <see cref="LocalizedHtmlString.Value"/> is stored.</param>
    public static void SetTitle(this ViewContext view, LocalizedHtmlString title)
    {
        view.ViewBag.pageTitle = title.Value;
    }

    /// <summary>
    /// Returns the page title stored by <c>SetTitle</c>.
    /// </summary>
    /// <param name="view">The current view context.</param>
    /// <returns>The title, or <see langword="null"/> if none was set (despite the non-nullable return type).</returns>
    public static string GetTitle(this ViewContext view)
    {
        return view.ViewBag.pageTitle;
    }
}
