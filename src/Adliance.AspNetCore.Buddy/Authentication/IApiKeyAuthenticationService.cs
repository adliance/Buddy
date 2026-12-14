using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Adliance.AspNetCore.Buddy.Authentication;

/// <summary>
/// Validates API keys for <see cref="ApiKeyAuthenticationHandler"/>. Implement it yourself (e.g. lookup in a database) and pass the type to
/// <c>AddApiKey&lt;TAuthConfiguration, TAuthService&gt;()</c>; it is registered as transient and called once per authenticated request.
/// </summary>
/// <example>
/// <code>
/// services.AddAuthentication(options =>
/// {
///     // the scheme name has to match the one passed to AddApiKey
///     options.DefaultAuthenticateScheme = "api";
///     options.DefaultChallengeScheme = "api";
/// }).AddApiKey&lt;MyApiKeyConfiguration, MyApiKeyService&gt;("api");
/// </code>
/// </example>
public interface IApiKeyAuthenticationService
{
    /// <summary>
    /// Validates the provided <paramref name="apiKey"/>.
    /// </summary>
    /// <param name="apiKey">The API key from the request. Only <see langword="null"/> or blank if <see cref="IApiKeyAuthenticationConfiguration.AllowEmptyApiKey"/> is set.</param>
    /// <returns>
    /// A result whose <see cref="ApiKeyAuthenticationServiceResult.IsValid"/> decides whether authentication succeeds, plus the optional
    /// user name, roles and claims to put on the principal.
    /// </returns>
    Task<ApiKeyAuthenticationServiceResult> ValidateKey(string? apiKey);
}

/// <summary>
/// The result of <see cref="IApiKeyAuthenticationService.ValidateKey"/>.
/// </summary>
public class ApiKeyAuthenticationServiceResult
{
    /// <summary>
    /// <see langword="true"/> if the API key is valid; otherwise authentication fails with <c>"API key invalid"</c> and the other properties are ignored.
    /// </summary>
    public bool IsValid { get; set; }

    /// <summary>
    /// Optional user name, added as <see cref="ClaimTypes.Name"/> claim if not blank (becomes <c>User.Identity.Name</c>).
    /// </summary>
    public string? UserName { get; set; }

    /// <summary>
    /// Optional roles, each added as <see cref="ClaimTypes.Role"/> claim (usable with <c>[Authorize(Roles = ...)]</c>).
    /// </summary>
    public IEnumerable<string>? Roles { get; set; }

    /// <summary>
    /// Optional additional claims added to the identity as-is.
    /// </summary>
    public IEnumerable<Claim>? Claims { get; set; }
}
