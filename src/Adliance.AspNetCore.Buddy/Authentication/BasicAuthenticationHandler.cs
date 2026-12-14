using System;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Adliance.AspNetCore.Buddy.Authentication;

/// <summary>
/// Authentication handler for HTTP Basic authentication (<c>Authorization: Basic base64(username:password)</c>). Credentials are
/// verified by <see cref="IBasicAuthenticationService"/>. Register it with <c>AddBasicAuthentication&lt;TAuthService&gt;()</c>;
/// it is not meant to be instantiated directly.
/// </summary>
/// <remarks>
/// The challenge does not send a <c>WWW-Authenticate</c> header, so browsers will not show a login prompt.
/// Based on https://github.com/cornflourblue/aspnet-core-basic-authentication-api.
/// </remarks>
/// <param name="options">The scheme options monitor.</param>
/// <param name="logger">The logger factory.</param>
/// <param name="encoder">The URL encoder.</param>
/// <param name="authenticationService">Verifies user name and password.</param>
public class BasicAuthenticationHandler(
    IOptionsMonitor<BasicAuthenticationOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    IBasicAuthenticationService authenticationService)
    : AuthenticationHandler<BasicAuthenticationOptions>(options, logger, encoder)
{
    /// <summary>
    /// Parses the <c>Authorization</c> header, decodes the UTF-8 <c>username:password</c> pair and calls
    /// <see cref="IBasicAuthenticationService.AuthenticateAsync"/>. On success the principal gets a <see cref="ClaimTypes.NameIdentifier"/>
    /// claim (<see cref="BasicAuthenticationUser.Id"/>) and a <see cref="ClaimTypes.Name"/> claim (<see cref="BasicAuthenticationUser.Name"/>).
    /// </summary>
    /// <returns>
    /// Success with the principal; failure <c>"Missing Authorization Header"</c>, <c>"Invalid Authorization Header"</c>
    /// (malformed header, or the service threw), or <c>"Invalid Username or Password"</c> (service returned <see langword="null"/>).
    /// </returns>
    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.ContainsKey("Authorization") || Request.Headers.Authorization.Count == 0)
        {
            return AuthenticateResult.Fail("Missing Authorization Header");
        }

        BasicAuthenticationUser? user;
        try
        {
            var authHeader = AuthenticationHeaderValue.Parse(Request.Headers.Authorization[0]!);
            var credentialBytes = Convert.FromBase64String(authHeader.Parameter ?? "");
            var credentials = Encoding.UTF8.GetString(credentialBytes).Split(':');
            var username = credentials[0];
            var password = credentials[1];
            user = await authenticationService.AuthenticateAsync(username, password);
        }
        catch
        {
            return AuthenticateResult.Fail("Invalid Authorization Header");
        }

        // ReSharper disable once ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
        if (user == null)
        {
            return AuthenticateResult.Fail("Invalid Username or Password");
        }

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id ?? ""),
            new Claim(ClaimTypes.Name, user.Name ?? "")
        };
        var identity = new ClaimsIdentity(claims, Scheme.Name);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, Scheme.Name);

        return AuthenticateResult.Success(ticket);
    }
}
