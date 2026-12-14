using Adliance.AspNetCore.Buddy.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace Adliance.AspNetCore.Buddy.Template.Razor.Extensions;

/// <summary>
/// Extension methods for <see cref="IBuddyServiceCollection"/> to register the Razor templating services.
/// All services are registered as transient. Razor rendering needs the MVC view services, so also call
/// <c>services.AddControllersWithViews()</c> (or <c>AddMvc()</c>/<c>AddRazorPages()</c>).
/// </summary>
/// <example>
/// <code>
/// using Adliance.AspNetCore.Buddy.Abstractions.Extensions;
/// using Adliance.AspNetCore.Buddy.Pdf.V2.Extensions;
/// using Adliance.AspNetCore.Buddy.Template.Razor.Extensions;
///
/// builder.Services.AddControllersWithViews();
/// builder.Services.AddBuddy()
///     .AddPdf(builder.Configuration.GetSection("Pdf"))
///     .AddRazorPdfV2Renderer();
/// </code>
/// </example>
public static class BuddyServiceCollectionExtensions
{
    /// <summary>
    /// Registers <see cref="RazorTemplater"/> as <see cref="ITemplater"/>.
    /// </summary>
    /// <param name="services">The <see cref="IBuddyServiceCollection" /> to add services to.</param>
    /// <returns>The <see cref="IBuddyServiceCollection" /> so that additional calls can be chained.</returns>
    public static IBuddyServiceCollection AddRazorTemplater(this IBuddyServiceCollection services)
    {
        services.Services.AddTransient<ITemplater, RazorTemplater>();
        return services;
    }

    /// <summary>
    /// Registers <see cref="RazorTemplater"/> as <see cref="ITemplater"/> and <see cref="V1.PdfRenderer"/> as <see cref="V1.IPdfRenderer"/>.
    /// Requires the V1 <c>IPdfer</c>, registered with <c>AddPdf(...)</c> from <c>Adliance.AspNetCore.Buddy.Pdf.V1.Extensions</c>.
    /// </summary>
    /// <param name="services">The <see cref="IBuddyServiceCollection" /> to add services to.</param>
    /// <returns>The <see cref="IBuddyServiceCollection" /> so that additional calls can be chained.</returns>
    public static IBuddyServiceCollection AddRazorPdfV1Renderer(this IBuddyServiceCollection services)
    {
        services.Services.AddTransient<ITemplater, RazorTemplater>();
        services.Services.AddTransient<V1.IPdfRenderer, V1.PdfRenderer>();
        return services;
    }

    /// <summary>
    /// Registers <see cref="RazorTemplater"/> as <see cref="ITemplater"/> and <see cref="V2.PdfRenderer"/> as <see cref="V2.IPdfRenderer"/>.
    /// Requires the V2 <c>IPdfer</c>, registered with <c>AddPdf(...)</c> from <c>Adliance.AspNetCore.Buddy.Pdf.V2.Extensions</c>.
    /// </summary>
    /// <param name="services">The <see cref="IBuddyServiceCollection" /> to add services to.</param>
    /// <returns>The <see cref="IBuddyServiceCollection" /> so that additional calls can be chained.</returns>
    public static IBuddyServiceCollection AddRazorPdfV2Renderer(this IBuddyServiceCollection services)
    {
        services.Services.AddTransient<ITemplater, RazorTemplater>();
        services.Services.AddTransient<V2.IPdfRenderer, V2.PdfRenderer>();
        return services;
    }

    /// <summary>
    /// Registers <see cref="RazorTemplater"/> as <see cref="ITemplater"/> and <see cref="EmailRenderer"/> as <see cref="IEmailRenderer"/>.
    /// Requires an <see cref="IEmailer"/>, registered by one of the <c>Adliance.AspNetCore.Buddy.Email.*</c> packages.
    /// </summary>
    /// <param name="services">The <see cref="IBuddyServiceCollection" /> to add services to.</param>
    /// <returns>The <see cref="IBuddyServiceCollection" /> so that additional calls can be chained.</returns>
    public static IBuddyServiceCollection AddRazorEmailRenderer(this IBuddyServiceCollection services)
    {
        services.Services.AddTransient<ITemplater, RazorTemplater>();
        services.Services.AddTransient<IEmailRenderer, EmailRenderer>();
        return services;
    }

    /// <summary>
    /// Registers <see cref="RazorTemplater"/> as <see cref="ITemplater"/> and <see cref="SmsRenderer"/> as <see cref="ISmsRenderer"/>.
    /// Requires an <see cref="ISmser"/>, e.g. from <c>Adliance.AspNetCore.Buddy.Sms.Twilio</c>.
    /// </summary>
    /// <param name="services">The <see cref="IBuddyServiceCollection" /> to add services to.</param>
    /// <returns>The <see cref="IBuddyServiceCollection" /> so that additional calls can be chained.</returns>
    public static IBuddyServiceCollection AddRazorSmsRenderer(this IBuddyServiceCollection services)
    {
        services.AddRazorTemplater();
        services.Services.AddTransient<ISmsRenderer, SmsRenderer>();
        return services;
    }
}
