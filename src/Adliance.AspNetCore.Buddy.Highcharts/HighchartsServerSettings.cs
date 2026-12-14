namespace Adliance.AspNetCore.Buddy.Highcharts;

/// <summary>
/// Settings for <see cref="HighchartsServer"/>. Register an implementation via
/// <see cref="Extensions.BuddyServiceCollectionExtensions.AddHighchartsServer(Microsoft.Extensions.DependencyInjection.IServiceCollection, IHighchartsServerSettings)"/>,
/// or use <see cref="HighchartsServerDefaultSettings"/> bound from configuration.
/// </summary>
public interface IHighchartsServerSettings
{
    /// <summary>
    /// Absolute URL of the Highcharts Export Server endpoint. <see cref="HighchartsServer.Render"/> POSTs the JSON request body
    /// to exactly this URL (no path is appended).
    /// </summary>
    string HighchartsServerUrl { get; }
}

/// <summary>
/// Default <see cref="IHighchartsServerSettings"/> implementation, bound from configuration by
/// <see cref="Extensions.BuddyServiceCollectionExtensions.AddHighchartsServer(Microsoft.Extensions.DependencyInjection.IServiceCollection, Microsoft.Extensions.Configuration.IConfigurationSection)"/>.
/// </summary>
public class HighchartsServerDefaultSettings : IHighchartsServerSettings
{
    /// <summary>
    /// Absolute URL of the Highcharts Export Server endpoint (configuration key <c>HighchartsServerUrl</c>).
    /// Defaults to <c>https://highcharts.adliance.dev</c>, an export server operated by Adliance.
    /// </summary>
    public string HighchartsServerUrl { get; set; } = "https://highcharts.adliance.dev";
}
