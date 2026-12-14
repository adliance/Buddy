using System;
using Adliance.AspNetCore.Buddy.Abstractions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

// ReSharper disable UnusedType.Global
// ReSharper disable MemberCanBePrivate.Global
// ReSharper disable UnusedMember.Global

namespace Adliance.AspNetCore.Buddy.Pdf.V2.Extensions;

/// <summary>
/// Extension methods for <see cref="IBuddyServiceCollection"/> to register the PDF service V2.
/// Use either these or the ones in <c>Adliance.AspNetCore.Buddy.Pdf.V1.Extensions</c>; the method names are identical,
/// so the imported namespace decides which version is registered.
/// </summary>
/// <example>
/// <code>
/// using Adliance.AspNetCore.Buddy.Abstractions.Extensions;
/// using Adliance.AspNetCore.Buddy.Pdf.V2.Extensions;
///
/// builder.Services.AddBuddy().AddPdf(builder.Configuration.GetSection("Pdf"));
/// builder.Services.AddHealthChecks().AddPdfCheck();
/// </code>
/// </example>
public static class BuddyServiceCollectionExtensions
{
    /// <summary>
    /// Registers <paramref name="pdferConfiguration"/> as singleton <see cref="IPdferConfiguration"/> and
    /// <see cref="AdliancePdfer"/> as transient <see cref="IPdfer"/>.
    /// </summary>
    /// <param name="buddyServices">The Buddy service collection, see <c>services.AddBuddy()</c>.</param>
    /// <param name="pdferConfiguration">The PDF service settings.</param>
    /// <returns>The <paramref name="buddyServices"/> so that additional calls can be chained.</returns>
    public static IBuddyServiceCollection AddPdf(
        this IBuddyServiceCollection buddyServices,
        IPdferConfiguration pdferConfiguration)
    {
        buddyServices.Services.AddSingleton(pdferConfiguration);
        return AddPdf(buddyServices);
    }

    /// <summary>
    /// Binds <paramref name="pdferConfigurationSection"/> to a <see cref="DefaultPdferConfiguration"/>
    /// (keys <c>ServerUrl</c>, <c>ApiKeyPdf</c>, <c>ApiKeyTemplate</c>, <c>TimeoutSeconds</c>, <c>UserAgent</c>), registers it as
    /// singleton <see cref="IPdferConfiguration"/> (plus <c>IOptions&lt;DefaultPdferConfiguration&gt;</c>) and
    /// <see cref="AdliancePdfer"/> as transient <see cref="IPdfer"/>. The section is read once at registration time;
    /// later configuration changes are not picked up by <see cref="IPdferConfiguration"/>.
    /// </summary>
    /// <param name="buddyServices">The Buddy service collection, see <c>services.AddBuddy()</c>.</param>
    /// <param name="pdferConfigurationSection">The configuration section, e.g. <c>configuration.GetSection("Pdf")</c>.</param>
    /// <returns>The <paramref name="buddyServices"/> so that additional calls can be chained.</returns>
    /// <exception cref="ArgumentNullException">The section does not exist or has no values.</exception>
    public static IBuddyServiceCollection AddPdf(
        this IBuddyServiceCollection buddyServices,
        IConfigurationSection pdferConfigurationSection)
    {
        var pdferOptions = pdferConfigurationSection.Get<DefaultPdferConfiguration>();
        buddyServices.Services.Configure<DefaultPdferConfiguration>(pdferConfigurationSection);
        ArgumentNullException.ThrowIfNull(pdferOptions, "PDFer Configuration");
        return AddPdf(buddyServices, pdferOptions);
    }

    /// <summary>
    /// Registers <see cref="AdliancePdfer"/> as transient <see cref="IPdfer"/> only. An <see cref="IPdferConfiguration"/>
    /// must be registered separately, otherwise resolving <see cref="IPdfer"/> fails.
    /// </summary>
    /// <param name="buddyServices">The Buddy service collection, see <c>services.AddBuddy()</c>.</param>
    /// <returns>The <paramref name="buddyServices"/> so that additional calls can be chained.</returns>
    public static IBuddyServiceCollection AddPdf(
        this IBuddyServiceCollection buddyServices)
    {
        buddyServices.Services.AddTransient<IPdfer, AdliancePdfer>();
        return buddyServices;
    }
}
