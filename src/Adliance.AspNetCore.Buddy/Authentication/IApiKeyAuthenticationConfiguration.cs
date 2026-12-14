namespace Adliance.AspNetCore.Buddy.Authentication;

/// <summary>
/// Defines where <see cref="ApiKeyAuthenticationHandler"/> reads the API key from. Implement it yourself (e.g. bound from configuration)
/// and pass the type to <c>AddApiKey&lt;TAuthConfiguration, TAuthService&gt;()</c>. At least one of <see cref="HttpHeaderKey"/> and
/// <see cref="QueryStringKey"/> must be set, otherwise every authentication attempt throws.
/// </summary>
public interface IApiKeyAuthenticationConfiguration
{
    /// <summary>
    /// The name of the HTTP header that contains the API key, e.g. <c>"X-API-Key"</c>. Empty or <see langword="null"/> disables the header lookup.
    /// If both header and query string contain a key, the header wins.
    /// </summary>
    string HttpHeaderKey { get; }

    /// <summary>
    /// The name of the query string parameter that contains the API key, e.g. <c>"key"</c>. Empty or <see langword="null"/> disables the query string lookup.
    /// </summary>
    string QueryStringKey { get; }

    /// <summary>
    /// If <see langword="true"/>, requests without an API key are not rejected up front; <see cref="IApiKeyAuthenticationService.ValidateKey"/>
    /// is then called with <see langword="null"/> and decides.
    /// </summary>
    bool AllowEmptyApiKey { get; }
}
