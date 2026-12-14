using Microsoft.Extensions.DependencyInjection;

namespace Adliance.AspNetCore.Buddy.Abstractions.Extensions;

/// <summary>
/// Extension methods for <see cref="IServiceCollection"/>.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Entry point for registering Buddy services: wraps <paramref name="services"/> in a new <see cref="IBuddyServiceCollection"/>
    /// on which the extension methods of the individual Buddy packages can be chained. Does not register any services itself and
    /// can be called multiple times.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection" /> to add services to.</param>
    /// <returns>The <see cref="IBuddyServiceCollection" /> so that additional calls can be chained.</returns>
    /// <example>
    /// <code>
    /// using Adliance.AspNetCore.Buddy.Abstractions.Extensions;
    ///
    /// builder.Services.AddBuddy()
    ///     .AddSmtp(builder.Configuration.GetSection("Email"), builder.Configuration.GetSection("Smtp"))
    ///     .AddTwilio(builder.Configuration.GetSection("Twilio"));
    /// </code>
    /// </example>
    public static IBuddyServiceCollection AddBuddy(this IServiceCollection services)
    {
        return new BuddyServiceCollection(services);
    }
}
