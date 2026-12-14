using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Adliance.AspNetCore.Buddy.Storage;

/// <summary>
/// Health check for the registered <see cref="IStorage"/> (Azure or local). It writes a 3-byte file to
/// <c>healthcheck/healthcheck_file.bin</c>, reads it back and deletes it, so the container/directory <c>healthcheck</c>
/// must exist or <see cref="IStorageConfiguration.AutomaticallyCreateDirectories"/> must be enabled.
/// Register it with <see cref="Extensions.HealthChecksBuilderExtensions.AddStorageCheck"/>.
/// </summary>
/// <param name="storage">The storage to check.</param>
public class StorageHealthCheck(IStorage storage) : IHealthCheck
{
    /// <summary>
    /// Runs the write/read/delete round trip.
    /// </summary>
    /// <param name="context">The health check context.</param>
    /// <param name="cancellationToken">A token to cancel the check.</param>
    /// <returns><see cref="HealthCheckResult.Healthy(string?, System.Collections.Generic.IReadOnlyDictionary{string, object}?)"/> if the round trip succeeds;
    /// <see cref="HealthStatus.Unhealthy"/> with the exception if any storage operation throws.</returns>
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context,
        CancellationToken cancellationToken = default(CancellationToken))
    {
        try
        {
            var path = new[] { "healthcheck", "healthcheck_file.bin" };

            await storage.Save(new byte[] { 1, 2, 3 }, true, path, cancellationToken);
            var bytes = await storage.Load(path, cancellationToken);
            await storage.Delete(path, cancellationToken);

            if (bytes != null && bytes.Length != 3 && bytes[0] != 1 && bytes[1] != 2 && bytes[2] != 3)
            {
                return new HealthCheckResult(HealthStatus.Unhealthy, "Content does not match");
            }

            return HealthCheckResult.Healthy();
        }
        catch (Exception ex)
        {
            return new HealthCheckResult(HealthStatus.Unhealthy, null, ex);
        }
    }
}
