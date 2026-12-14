using Microsoft.Extensions.DependencyInjection;

namespace Adliance.AspNetCore.Buddy.Email.SendGrid.Extensions;

/// <summary>
/// Registration of the SendGrid health check.
/// </summary>
public static class HealthChecksBuilderExtensions
{
    /// <summary>
    /// Adds <see cref="SendgridHealthCheck"/> under the name <c>"SendGrid"</c>. Requires <see cref="ISendgridConfiguration"/> to be registered
    /// (e.g. by <c>AddBuddy().AddSendGrid(...)</c>).
    /// </summary>
    /// <param name="builder">The health checks builder returned by <c>services.AddHealthChecks()</c>.</param>
    /// <returns>The same <paramref name="builder"/>, for chaining.</returns>
    public static IHealthChecksBuilder AddSendgridCheck(this IHealthChecksBuilder builder)
    {
        return builder.AddCheck<SendgridHealthCheck>("SendGrid");
    }
}
