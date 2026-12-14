using Microsoft.Extensions.DependencyInjection;

namespace Adliance.AspNetCore.Buddy.Highcharts.Extensions;

/// <summary>Extension methods for registering the Highcharts Export Server health check.</summary>
public static class HealthChecksBuilderExtensions
{
    /// <summary>
    /// Adds <see cref="HighchartsServerHealthCheck"/> under the name <c>"HighchartsServer"</c>. Despite the method name, this checks the
    /// Highcharts Export Server (it renders a test PDF), not a PDF service. Requires <see cref="HighchartsServer"/> to be registered,
    /// e.g. via <see cref="BuddyServiceCollectionExtensions.AddHighchartsServer(IServiceCollection, Microsoft.Extensions.Configuration.IConfigurationSection)"/>.
    /// </summary>
    /// <param name="builder">The health checks builder returned by <c>services.AddHealthChecks()</c>.</param>
    /// <returns>The same <paramref name="builder"/> for chaining.</returns>
    public static IHealthChecksBuilder AddPdfCheck(this IHealthChecksBuilder builder)
    {
        return builder.AddCheck<HighchartsServerHealthCheck>("HighchartsServer");
    }
}
