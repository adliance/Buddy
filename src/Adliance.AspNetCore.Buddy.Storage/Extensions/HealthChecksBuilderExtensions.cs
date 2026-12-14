using Microsoft.Extensions.DependencyInjection;

namespace Adliance.AspNetCore.Buddy.Storage.Extensions;

/// <summary>
/// Extension methods for <see cref="IHealthChecksBuilder"/>.
/// </summary>
public static class HealthChecksBuilderExtensions
{
    /// <summary>
    /// Adds the <see cref="StorageHealthCheck"/> under the name <c>"Storage"</c>. Requires an <see cref="IStorage"/>
    /// registration, e.g. via <see cref="BuddyServiceCollectionExtensions.AddStorage(Abstractions.IBuddyServiceCollection, IStorageConfiguration)"/>.
    /// </summary>
    /// <param name="builder">The health checks builder.</param>
    /// <returns>The <paramref name="builder"/> so that additional calls can be chained.</returns>
    public static IHealthChecksBuilder AddStorageCheck(this IHealthChecksBuilder builder)
    {
        return builder.AddCheck<StorageHealthCheck>("Storage");
    }
}
