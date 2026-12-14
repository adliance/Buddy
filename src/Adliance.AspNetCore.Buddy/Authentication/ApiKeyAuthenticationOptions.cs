using Microsoft.AspNetCore.Authentication;

namespace Adliance.AspNetCore.Buddy.Authentication;

/// <summary>
/// Options for the API key authentication scheme. Adds nothing to <see cref="AuthenticationSchemeOptions"/>; where the key is read from
/// is configured via <see cref="IApiKeyAuthenticationConfiguration"/>.
/// </summary>
public class ApiKeyAuthenticationOptions : AuthenticationSchemeOptions
{
}
