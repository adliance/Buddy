using System;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace Adliance.AspNetCore.Buddy.Extensions;

/// <summary>
/// Extension methods for <see cref="IUrlHelper"/> that build absolute URLs, e.g. for links in emails.
/// </summary>
public static class UriHelperExtensions
{
    /// <summary>
    /// Builds an absolute URI for a controller action, using scheme, host and port of the current request.
    /// </summary>
    /// <param name="urlHelper">The URL helper (e.g. <c>Url</c> in a controller or view).</param>
    /// <param name="action">The action name.</param>
    /// <param name="controller">The controller name (without the <c>Controller</c> suffix).</param>
    /// <param name="routeValues">The route values, e.g. <c>new { id = 5 }</c>.</param>
    /// <returns>The absolute URI, e.g. <c>https://example.com/orders/details/5</c>.</returns>
    /// <exception cref="Exception">Thrown when there is no current HTTP request.</exception>
    public static Uri GetAbsoluteUri(this IUrlHelper urlHelper, string action, string controller, object routeValues)
    {
        if (urlHelper?.ActionContext?.HttpContext?.Request == null)
        {
            throw new Exception("No current request available. Are you sure you're inside an HTTP request?");
        }

        return GetAbsoluteUri(urlHelper, new Uri(urlHelper.ActionContext.HttpContext.Request.GetDisplayUrl()), action, controller, routeValues);
    }

    /// <summary>
    /// Builds an absolute URI for a controller action, using scheme, host and port of <paramref name="baseUri"/> (its path is ignored).
    /// Useful outside of a request or behind a reverse proxy where the request URL isn't the public one.
    /// </summary>
    /// <param name="urlHelper">The URL helper.</param>
    /// <param name="baseUri">The base URI; only scheme, host and port are used.</param>
    /// <param name="action">The action name.</param>
    /// <param name="controller">The controller name (without the <c>Controller</c> suffix).</param>
    /// <param name="routeValues">The route values, e.g. <c>new { id = 5 }</c>.</param>
    /// <returns>The absolute URI. If no route matches, the result is just the authority of <paramref name="baseUri"/>.</returns>
    public static Uri GetAbsoluteUri(this IUrlHelper urlHelper, Uri baseUri, string action, string controller, object routeValues)
    {
        return new Uri(baseUri.GetLeftPart(UriPartial.Authority) + urlHelper.Action(action, controller, routeValues));
    }
}
