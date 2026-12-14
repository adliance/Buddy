using System.Reflection;

namespace Adliance.AspNetCore.Buddy.Pdf.V2;

/// <summary>
/// Connection settings for the Adliance PDF service V2, used by <see cref="AdliancePdfer"/> and <see cref="PdferHealthCheck"/>.
/// </summary>
public interface IPdferConfiguration
{
    /// <summary>
    /// The base URL of the PDF service, e.g. <c>https://pdf.example.com</c>. Endpoint paths (<c>/template</c>,
    /// <c>/add-watermark</c>, <c>/pdf-metadata</c>, <c>/health</c>) are appended to it. Must not be empty.
    /// </summary>
    string ServerUrl { get; }

    /// <summary>
    /// API key sent as <c>x-api-key</c> header for HTML to PDF, watermark and metadata requests. No header is sent if <c>null</c> or whitespace.
    /// </summary>
    string? ApiKeyPdf { get; }

    /// <summary>
    /// API key sent as <c>x-api-key</c> header for template to PDF requests. No header is sent if <c>null</c> or whitespace.
    /// </summary>
    string? ApiKeyTemplate { get; }

    /// <summary>
    /// The HTTP timeout per request attempt, in seconds.
    /// </summary>
    int TimeoutSeconds { get; }

    /// <summary>
    /// The value sent as <c>User-Agent</c> header with every request. No header is sent if <c>null</c> or whitespace.
    /// </summary>
    string? UserAgent { get; }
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
    /// makes every request fail, so it must be set.
    /// </summary>
    public string ServerUrl { get; set; } = "";

    /// <summary>
    /// API key for HTML to PDF, watermark and metadata requests (configuration key <c>ApiKeyPdf</c>). Defaults to <c>null</c> (no key sent).
    /// </summary>
    public string? ApiKeyPdf { get; set; }

    /// <summary>
    /// API key for template to PDF requests (configuration key <c>ApiKeyTemplate</c>). Defaults to <c>null</c> (no key sent).
    /// </summary>
    public string? ApiKeyTemplate { get; set; }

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
