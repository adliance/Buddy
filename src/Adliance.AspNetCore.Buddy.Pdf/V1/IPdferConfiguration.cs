// ReSharper disable AutoPropertyCanBeMadeGetOnly.Global
// ReSharper disable ClassNeverInstantiated.Global

using System.Reflection;

namespace Adliance.AspNetCore.Buddy.Pdf.V1;

/// <summary>
/// Connection settings for the Adliance PDF service V1 (wkhtmltopdf), used by <see cref="AdliancePdfer"/>.
/// </summary>
public interface IPdferConfiguration
{
    /// <summary>
    /// The base URL of the PDF service, e.g. <c>https://pdf.example.com</c>. <c>/html-to-pdf</c> is appended
    /// automatically unless the URL already ends with it. Must not be empty.
    /// </summary>
    string ServerUrl { get; }

    /// <summary>
    /// The value sent as <c>User-Agent</c> header with every request. No header is sent if <c>null</c> or whitespace.
    /// </summary>
    string? UserAgent { get; }

    /// <summary>
    /// The HTTP timeout per request attempt, in seconds.
    /// </summary>
    int TimeoutSeconds { get; }
}

/// <summary>
/// Default, settable implementation of <see cref="IPdferConfiguration"/>. This is the type that
/// <see cref="Extensions.BuddyServiceCollectionExtensions.AddPdf(Adliance.AspNetCore.Buddy.Abstractions.IBuddyServiceCollection, Microsoft.Extensions.Configuration.IConfigurationSection)"/>
/// binds the configuration section to.
/// </summary>
// ReSharper disable once UnusedType.Global
public class DefaultPdferConfiguration : IPdferConfiguration
{
    /// <summary>
    /// The base URL of the PDF service (configuration key <c>ServerUrl</c>). Defaults to an empty string, which
    /// makes every conversion fail, so it must be set.
    /// </summary>
    public string ServerUrl { get; set; } = "";

    /// <summary>
    /// The HTTP timeout per request attempt, in seconds (configuration key <c>TimeoutSeconds</c>). Defaults to <c>60</c>.
    /// </summary>
    public int TimeoutSeconds { get; set; } = 60;

    /// <summary>
    /// The <c>User-Agent</c> header sent to the PDF service (configuration key <c>UserAgent</c>). Defaults to
    /// <c>"{entry assembly name} ({entry assembly informational version})"</c>; set to <c>null</c> or empty to send no header.
    /// </summary>
    public string? UserAgent { get; set; } = Assembly.GetEntryAssembly()?.GetName().Name + " (" + Assembly.GetEntryAssembly()?.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion + ")";
}
