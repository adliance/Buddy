using System;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.DependencyInjection;

namespace Adliance.AspNetCore.Buddy.Authentication;

/// <summary>
/// Extension methods to register the API key authentication scheme (<see cref="ApiKeyAuthenticationHandler"/>).
/// </summary>
/// <example>
/// <code>
/// builder.Services
///     .AddAuthentication(ApiKeyAuthenticationDefaults.AuthenticationScheme)
///     .AddApiKey&lt;MyApiKeyConfiguration, MyApiKeyService&gt;();
/// </code>
/// </example>
public static class ApiKeyAuthenticationExtensions
{
    /// <summary>
    /// Registers the API key authentication handler under the scheme <see cref="ApiKeyAuthenticationDefaults.AuthenticationScheme"/> (<c>"ApiKey"</c>)
    /// and registers <typeparamref name="TAuthConfiguration"/> and <typeparamref name="TAuthService"/> as transient services.
    /// </summary>
    /// <typeparam name="TAuthConfiguration">Your implementation of <see cref="IApiKeyAuthenticationConfiguration"/>; registered as transient.</typeparam>
    /// <typeparam name="TAuthService">Your implementation of <see cref="IApiKeyAuthenticationService"/>; registered as transient.</typeparam>
    /// <param name="builder">The authentication builder returned by <c>services.AddAuthentication(...)</c>.</param>
    /// <returns>The <paramref name="builder"/> for chaining.</returns>
    public static AuthenticationBuilder AddApiKey<TAuthConfiguration, TAuthService>(this AuthenticationBuilder builder)
        where TAuthConfiguration : class, IApiKeyAuthenticationConfiguration
        where TAuthService : class, IApiKeyAuthenticationService
    {
        return AddApiKey<TAuthConfiguration, TAuthService>(builder, ApiKeyAuthenticationDefaults.AuthenticationScheme, _ => { });
    }

    /// <summary>
    /// Registers the API key authentication handler under the given <paramref name="authenticationScheme"/>
    /// and registers <typeparamref name="TAuthConfiguration"/> and <typeparamref name="TAuthService"/> as transient services.
    /// </summary>
    /// <typeparam name="TAuthConfiguration">Your implementation of <see cref="IApiKeyAuthenticationConfiguration"/>; registered as transient.</typeparam>
    /// <typeparam name="TAuthService">Your implementation of <see cref="IApiKeyAuthenticationService"/>; registered as transient.</typeparam>
    /// <param name="builder">The authentication builder returned by <c>services.AddAuthentication(...)</c>.</param>
    /// <param name="authenticationScheme">The scheme name to register the handler under.</param>
    /// <returns>The <paramref name="builder"/> for chaining.</returns>
    public static AuthenticationBuilder AddApiKey<TAuthConfiguration, TAuthService>(this AuthenticationBuilder builder, string authenticationScheme)
        where TAuthConfiguration : class, IApiKeyAuthenticationConfiguration
        where TAuthService : class, IApiKeyAuthenticationService
    {
        return AddApiKey<TAuthConfiguration, TAuthService>(builder, authenticationScheme, _ => { });
    }

    /// <summary>
    /// Registers the API key authentication handler under the scheme <see cref="ApiKeyAuthenticationDefaults.AuthenticationScheme"/> (<c>"ApiKey"</c>)
    /// with custom options, and registers <typeparamref name="TAuthConfiguration"/> and <typeparamref name="TAuthService"/> as transient services.
    /// </summary>
    /// <typeparam name="TAuthConfiguration">Your implementation of <see cref="IApiKeyAuthenticationConfiguration"/>; registered as transient.</typeparam>
    /// <typeparam name="TAuthService">Your implementation of <see cref="IApiKeyAuthenticationService"/>; registered as transient.</typeparam>
    /// <param name="builder">The authentication builder returned by <c>services.AddAuthentication(...)</c>.</param>
    /// <param name="configureOptions">Configures the standard <see cref="AuthenticationSchemeOptions"/> (e.g. <c>ForwardDefault</c>, <c>Events</c>).</param>
    /// <returns>The <paramref name="builder"/> for chaining.</returns>
    public static AuthenticationBuilder AddApiKey<TAuthConfiguration, TAuthService>(this AuthenticationBuilder builder, Action<ApiKeyAuthenticationOptions> configureOptions)
        where TAuthConfiguration : class, IApiKeyAuthenticationConfiguration
        where TAuthService : class, IApiKeyAuthenticationService
    {
        return AddApiKey<TAuthConfiguration, TAuthService>(builder, ApiKeyAuthenticationDefaults.AuthenticationScheme, configureOptions);
    }

    /// <summary>
    /// Registers the API key authentication handler under the given <paramref name="authenticationScheme"/> with custom options,
    /// and registers <typeparamref name="TAuthConfiguration"/> and <typeparamref name="TAuthService"/> as transient services
    /// (as <see cref="IApiKeyAuthenticationConfiguration"/> and <see cref="IApiKeyAuthenticationService"/>).
    /// </summary>
    /// <typeparam name="TAuthConfiguration">Your implementation of <see cref="IApiKeyAuthenticationConfiguration"/>; registered as transient.</typeparam>
    /// <typeparam name="TAuthService">Your implementation of <see cref="IApiKeyAuthenticationService"/>; registered as transient.</typeparam>
    /// <param name="builder">The authentication builder returned by <c>services.AddAuthentication(...)</c>.</param>
    /// <param name="authenticationScheme">The scheme name to register the handler under.</param>
    /// <param name="configureOptions">Configures the standard <see cref="AuthenticationSchemeOptions"/> (e.g. <c>ForwardDefault</c>, <c>Events</c>).</param>
    /// <returns>The <paramref name="builder"/> for chaining.</returns>
    public static AuthenticationBuilder AddApiKey<TAuthConfiguration, TAuthService>(this AuthenticationBuilder builder, string authenticationScheme, Action<ApiKeyAuthenticationOptions> configureOptions)
        where TAuthConfiguration : class, IApiKeyAuthenticationConfiguration
        where TAuthService : class, IApiKeyAuthenticationService
    {
        builder.Services.AddTransient<IApiKeyAuthenticationConfiguration, TAuthConfiguration>();
        builder.Services.AddTransient<IApiKeyAuthenticationService, TAuthService>();

        return builder.AddScheme<ApiKeyAuthenticationOptions, ApiKeyAuthenticationHandler>(authenticationScheme, configureOptions);
    }
}
