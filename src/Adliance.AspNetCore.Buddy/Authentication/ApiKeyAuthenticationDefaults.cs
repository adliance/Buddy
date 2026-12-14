namespace Adliance.AspNetCore.Buddy.Authentication;

/// <summary>
/// Default values for the API key authentication scheme.
/// </summary>
public class ApiKeyAuthenticationDefaults
{
    /// <summary>
    /// The default authentication scheme name used by <c>AddApiKey&lt;,&gt;()</c>: <c>"ApiKey"</c>.
    /// Also used as the authentication type of the created <see cref="System.Security.Claims.ClaimsIdentity"/>, regardless of the scheme name actually registered.
    /// </summary>
    public const string AuthenticationScheme = "ApiKey";
}
