using System;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.DependencyInjection;

namespace Adliance.AspNetCore.Buddy.Authentication;

/// <summary>
/// Extension methods to register the HTTP Basic authentication scheme (<see cref="BasicAuthenticationHandler"/>).
/// </summary>
/// <example>
/// <code>
/// builder.Services
///     .AddAuthentication(BasicAuthenticationDefaults.AuthenticationScheme)
///     .AddBasicAuthentication&lt;MyBasicAuthenticationService&gt;();
/// </code>
/// </example>
public static class BasicAuthenticationExtensions
{
    /// <summary>
    /// Registers the Basic authentication handler under the scheme <see cref="BasicAuthenticationDefaults.AuthenticationScheme"/>
    /// (<c>"BasicAuthentication"</c>) and registers <typeparamref name="TAuthService"/> as transient <see cref="IBasicAuthenticationService"/>.
    /// </summary>
    /// <typeparam name="TAuthService">Your implementation of <see cref="IBasicAuthenticationService"/>; registered as transient.</typeparam>
    /// <param name="builder">The authentication builder returned by <c>services.AddAuthentication(...)</c>.</param>
    /// <returns>The <paramref name="builder"/> for chaining.</returns>
    public static AuthenticationBuilder AddBasicAuthentication<TAuthService>(this AuthenticationBuilder builder)
        where TAuthService : class, IBasicAuthenticationService
    {
        return AddBasicAuthentication<TAuthService>(builder, BasicAuthenticationDefaults.AuthenticationScheme, _ => { });
    }

    /// <summary>
    /// Registers the Basic authentication handler under the given <paramref name="authenticationScheme"/>
    /// and registers <typeparamref name="TAuthService"/> as transient <see cref="IBasicAuthenticationService"/>.
    /// </summary>
    /// <typeparam name="TAuthService">Your implementation of <see cref="IBasicAuthenticationService"/>; registered as transient.</typeparam>
    /// <param name="builder">The authentication builder returned by <c>services.AddAuthentication(...)</c>.</param>
    /// <param name="authenticationScheme">The scheme name to register the handler under.</param>
    /// <returns>The <paramref name="builder"/> for chaining.</returns>
    public static AuthenticationBuilder AddBasicAuthentication<TAuthService>(this AuthenticationBuilder builder, string authenticationScheme)
        where TAuthService : class, IBasicAuthenticationService
    {
        return AddBasicAuthentication<TAuthService>(builder, authenticationScheme, _ => { });
    }

    /// <summary>
    /// Registers the Basic authentication handler under the scheme <see cref="BasicAuthenticationDefaults.AuthenticationScheme"/>
    /// with custom options, and registers <typeparamref name="TAuthService"/> as transient <see cref="IBasicAuthenticationService"/>.
    /// </summary>
    /// <typeparam name="TAuthService">Your implementation of <see cref="IBasicAuthenticationService"/>; registered as transient.</typeparam>
    /// <param name="builder">The authentication builder returned by <c>services.AddAuthentication(...)</c>.</param>
    /// <param name="configureOptions">Configures the standard <see cref="AuthenticationSchemeOptions"/> (e.g. <c>ForwardDefault</c>, <c>Events</c>).</param>
    /// <returns>The <paramref name="builder"/> for chaining.</returns>
    public static AuthenticationBuilder AddBasicAuthentication<TAuthService>(this AuthenticationBuilder builder, Action<BasicAuthenticationOptions> configureOptions)
        where TAuthService : class, IBasicAuthenticationService
    {
        return AddBasicAuthentication<TAuthService>(builder, BasicAuthenticationDefaults.AuthenticationScheme, configureOptions);
    }

    /// <summary>
    /// Registers the Basic authentication handler under the given <paramref name="authenticationScheme"/> with custom options,
    /// and registers <typeparamref name="TAuthService"/> as transient <see cref="IBasicAuthenticationService"/>.
    /// </summary>
    /// <typeparam name="TAuthService">Your implementation of <see cref="IBasicAuthenticationService"/>; registered as transient.</typeparam>
    /// <param name="builder">The authentication builder returned by <c>services.AddAuthentication(...)</c>.</param>
    /// <param name="authenticationScheme">The scheme name to register the handler under.</param>
    /// <param name="configureOptions">Configures the standard <see cref="AuthenticationSchemeOptions"/> (e.g. <c>ForwardDefault</c>, <c>Events</c>).</param>
    /// <returns>The <paramref name="builder"/> for chaining.</returns>
    public static AuthenticationBuilder AddBasicAuthentication<TAuthService>(this AuthenticationBuilder builder, string authenticationScheme, Action<BasicAuthenticationOptions> configureOptions)
        where TAuthService : class, IBasicAuthenticationService
    {
        builder.Services.AddTransient<IBasicAuthenticationService, TAuthService>();

        return builder.AddScheme<BasicAuthenticationOptions, BasicAuthenticationHandler>(authenticationScheme, configureOptions);
    }
}
