using Microsoft.Extensions.DependencyInjection;

namespace Adliance.AspNetCore.Buddy.Email.Mailjet.Extensions;

/// <summary>
/// Registration of the Mailjet health check.
/// </summary>
public static class HealthChecksBuilderExtensions
{
    /// <summary>
    /// Adds <see cref="MailjetHealthCheck"/> under the name <c>"Mailjet"</c>. Requires <see cref="Abstractions.IEmailConfiguration"/> and
    /// <see cref="IMailjetConfiguration"/> to be registered (e.g. by <c>AddBuddy().AddMailjet(...)</c>).
    /// </summary>
    /// <param name="builder">The health checks builder returned by <c>services.AddHealthChecks()</c>.</param>
    /// <returns>The same <paramref name="builder"/>, for chaining.</returns>
    public static IHealthChecksBuilder AddMailjetCheck(this IHealthChecksBuilder builder)
    {
        return builder.AddCheck<MailjetHealthCheck>("Mailjet");
    }
}
