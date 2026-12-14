using System.Threading.Tasks;

namespace Adliance.AspNetCore.Buddy.Authentication;

/// <summary>
/// Verifies user name and password for <see cref="BasicAuthenticationHandler"/>. Implement it yourself and pass the type to
/// <c>AddBasicAuthentication&lt;TAuthService&gt;()</c>; it is registered as transient and called once per authenticated request.
/// </summary>
/// <example>
/// <code>
/// services.AddAuthentication(BasicAuthenticationDefaults.AuthenticationScheme)
///     .AddBasicAuthentication&lt;MyBasicAuthenticationService&gt;();
/// </code>
/// </example>
public interface IBasicAuthenticationService
{
    /// <summary>
    /// Authenticates a user by the specified <paramref name="username"/> and <paramref name="password"/> and
    /// returns the user if successful.
    /// </summary>
    /// <param name="username">The user name from the <c>Authorization</c> header (the part before the first <c>:</c>).</param>
    /// <param name="password">The password from the <c>Authorization</c> header (the part between the first and a possible second <c>:</c>).</param>
    /// <returns>The user on success, or <see langword="null"/> if the credentials are invalid. Exceptions are treated as an invalid header.</returns>
    Task<BasicAuthenticationUser> AuthenticateAsync(string username, string password);
}
