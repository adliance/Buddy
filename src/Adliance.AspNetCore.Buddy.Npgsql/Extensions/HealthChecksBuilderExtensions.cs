using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Adliance.AspNetCore.Buddy.Npgsql.Extensions;

/// <summary>
/// Extension methods for <see cref="IHealthChecksBuilder"/>.
/// </summary>
public static class HealthChecksBuilderExtensions
{
    /// <param name="builder">The health checks builder.</param>
    extension(IHealthChecksBuilder builder)
    {
        /// <summary>
        /// Adds a health check that reports the database as failed when no connection string is configured,
        /// the database cannot be reached (including failed Entra authentication) or, if <paramref name="checkPendingMigrations"/> is set,
        /// migrations are pending (their names are added to the result data under <c>PendingMigrations</c>).
        /// The <typeparamref name="T"/> context is resolved from the request's service scope.
        /// </summary>
        /// <typeparam name="T">The registered <see cref="DbContext"/> type.</typeparam>
        /// <param name="name">The health check name; defaults to the name of <typeparamref name="T"/>.</param>
        /// <param name="failureStatus">The status reported on failure; defaults to <see cref="HealthStatus.Unhealthy"/>.</param>
        /// <param name="tags">Tags to filter health checks by.</param>
        /// <param name="timeout">An optional timeout for the check.</param>
        /// <param name="checkPendingMigrations">Whether pending migrations count as failure. Defaults to <c>true</c>.</param>
        /// <returns>The builder so that additional calls can be chained.</returns>
        public IHealthChecksBuilder AddPostgresCheck<T>(
            string? name = null,
            HealthStatus? failureStatus = null,
            IEnumerable<string>? tags = null,
            TimeSpan? timeout = null,
            bool checkPendingMigrations = true) where T : DbContext
        {
            return builder.Add(new HealthCheckRegistration(
                name ?? typeof(T).Name,
                serviceProvider => new PostgresHealthCheck<T>(serviceProvider.GetRequiredService<T>(), checkPendingMigrations),
                failureStatus,
                tags,
                timeout));
        }
    }
}
