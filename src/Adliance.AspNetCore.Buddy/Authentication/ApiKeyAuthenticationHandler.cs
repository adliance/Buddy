using System;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Adliance.AspNetCore.Buddy.Authentication;

/// <summary>
/// Authentication handler that authenticates requests by an API key read from an HTTP header and/or a query string parameter
/// (names from <see cref="IApiKeyAuthenticationConfiguration"/>) and validated by <see cref="IApiKeyAuthenticationService"/>.
/// Register it with <c>AddApiKey&lt;TAuthConfiguration, TAuthService&gt;()</c>; it is not meant to be instantiated directly.
/// </summary>
/// <param name="options">The scheme options monitor.</param>
/// <param name="logger">The logger factory.</param>
/// <param name="encoder">The URL encoder.</param>
/// <param name="authenticationService">Validates the API key and provides user name, roles and claims.</param>
/// <param name="conf">Defines where the API key is read from.</param>
// ReSharper disable once ClassNeverInstantiated.Global
public class ApiKeyAuthenticationHandler(
    IOptionsMonitor<ApiKeyAuthenticationOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    IApiKeyAuthenticationService authenticationService,
    IApiKeyAuthenticationConfiguration conf)
    : AuthenticationHandler<ApiKeyAuthenticationOptions>(options, logger, encoder)
{
    /// <summary>
    /// Reads the API key from the configured query string parameter and HTTP header (the header wins if both are present and not blank),
    /// validates it with <see cref="IApiKeyAuthenticationService.ValidateKey"/> and, on success, creates a <see cref="ClaimsPrincipal"/>
    /// with a <see cref="ClaimTypes.Name"/> claim (if a user name is returned), one <see cref="ClaimTypes.Role"/> claim per role and all additional claims.
    /// </summary>
    /// <returns>
    /// Success with the principal; failure <c>"No API key specified."</c> if no key is present and <see cref="IApiKeyAuthenticationConfiguration.AllowEmptyApiKey"/>
    /// is <see langword="false"/>; failure <c>"API key invalid"</c> if the service rejects the key.
    /// </returns>
    /// <exception cref="Exception">Thrown when neither <see cref="IApiKeyAuthenticationConfiguration.HttpHeaderKey"/> nor
    /// <see cref="IApiKeyAuthenticationConfiguration.QueryStringKey"/> is configured.</exception>
    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (string.IsNullOrWhiteSpace(conf.HttpHeaderKey) && string.IsNullOrWhiteSpace(conf.QueryStringKey))
        {
            throw new Exception("No HTTP header and no query string key configured.");
        }

        string? apiKey = null;
        if (!string.IsNullOrWhiteSpace(conf.QueryStringKey) && Request.Query.ContainsKey(conf.QueryStringKey) &&
            !string.IsNullOrWhiteSpace(Request.Query[conf.QueryStringKey]))
        {
            apiKey = Request.Query[conf.QueryStringKey];
        }

        // HTTP header takes precedence over querystring
        if (!string.IsNullOrWhiteSpace(conf.HttpHeaderKey) && Request.Headers.TryGetValue(conf.HttpHeaderKey, out var value) && !string.IsNullOrWhiteSpace(value))
        {
            apiKey = value;
        }

        if (!conf.AllowEmptyApiKey && string.IsNullOrWhiteSpace(apiKey))
        {
            return AuthenticateResult.Fail("No API key specified.");
        }

        var validationResult = await authenticationService.ValidateKey(apiKey);
        if (!validationResult.IsValid)
        {
            return AuthenticateResult.Fail("API key invalid");
        }

        var identity = new ClaimsIdentity(ApiKeyAuthenticationDefaults.AuthenticationScheme, ClaimTypes.Name,
            ClaimTypes.Role);
        if (!string.IsNullOrWhiteSpace(validationResult.UserName))
        {
            identity.AddClaim(new Claim(ClaimTypes.Name, validationResult.UserName));
        }

        if (validationResult.Roles != null)
        {
            foreach (var r in validationResult.Roles)
            {
                identity.AddClaim(new Claim(ClaimTypes.Role, r));
            }
        }

        if (validationResult.Claims != null)
        {
            foreach (var c in validationResult.Claims)
            {
                identity.AddClaim(c);
            }
        }

        var ticket = new AuthenticationTicket(new ClaimsPrincipal(identity), null,
            ApiKeyAuthenticationDefaults.AuthenticationScheme);
        return AuthenticateResult.Success(ticket);
    }

    /// <summary>
    /// Sets the <c>WWW-Authenticate: API key, charset="UTF-8"</c> response header and returns the default 401 challenge.
    /// </summary>
    /// <param name="properties">The authentication properties of the challenge.</param>
    /// <returns>A task.</returns>
    protected override async Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        Response.Headers["WWW-Authenticate"] = "API key, charset=\"UTF-8\"";
        await base.HandleChallengeAsync(properties);
    }
}
