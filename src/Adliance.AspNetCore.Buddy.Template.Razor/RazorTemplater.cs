using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Routing;

namespace Adliance.AspNetCore.Buddy.Template.Razor;

/// <summary>
/// Default <see cref="ITemplater"/> that renders Razor views outside of an HTTP request, using the MVC
/// <see cref="IRazorViewEngine"/>. Requires the MVC view services (e.g. <c>services.AddControllersWithViews()</c>).
/// </summary>
/// <remarks>
/// The view is located like a controller view: <c>directoryName</c> acts as controller name, so the engine searches
/// <c>Views/{directoryName}/{templateName}.cshtml</c> and <c>Views/Shared/{templateName}.cshtml</c>. The view is rendered with a
/// fresh <see cref="DefaultHttpContext"/> (no request, user or route values except the controller name).
/// </remarks>
public class RazorTemplater : ITemplater
{
    #region Constructor

    private readonly IRazorViewEngine _razorViewEngine;
    private readonly ITempDataProvider _tempDataProvider;
    private readonly IServiceProvider _serviceProvider;

    /// <summary>
    /// Creates the templater; normally resolved from dependency injection.
    /// </summary>
    /// <param name="razorViewEngine">The MVC Razor view engine used to find views.</param>
    /// <param name="tempDataProvider">The temp data provider required by the view context.</param>
    /// <param name="serviceProvider">The service provider set as <c>RequestServices</c>, so views can inject services.</param>
    public RazorTemplater(
        IRazorViewEngine razorViewEngine,
        ITempDataProvider tempDataProvider,
        IServiceProvider serviceProvider)
    {
        _razorViewEngine = razorViewEngine;
        _tempDataProvider = tempDataProvider;
        _serviceProvider = serviceProvider;
    }

    #endregion Constructor

    /// <inheritdoc />
    /// <param name="directoryName">The directory below <c>Views</c> containing the template.</param>
    /// <param name="templateName">The template's name, without <c>.cshtml</c>.</param>
    /// <param name="model">The view model data for the razor template.</param>
    /// <exception cref="Exception">The <paramref name="templateName"/> does not match any available view.</exception>
    public async Task<string> Render(string directoryName, string templateName, object model)
    {
        var httpContext = new DefaultHttpContext { RequestServices = _serviceProvider };
        var routeData = new RouteData();
        routeData.Values["Controller"] = directoryName;
        var actionContext = new ActionContext(httpContext, routeData, new ActionDescriptor());

        using (var sw = new StringWriter())
        {
            var viewResult = _razorViewEngine.FindView(actionContext, templateName, false);

            if (viewResult.View == null)
            {
                throw new Exception($"{templateName} does not match any available view.");
            }

            var viewDictionary = new ViewDataDictionary(new EmptyModelMetadataProvider(), new ModelStateDictionary())
            {
                Model = model
            };

            var viewContext = new ViewContext(
                actionContext,
                viewResult.View,
                viewDictionary,
                new TempDataDictionary(actionContext.HttpContext, _tempDataProvider),
                sw,
                new HtmlHelperOptions()
            );

            await viewResult.View.RenderAsync(viewContext);
            return sw.ToString();
        }
    }
}
