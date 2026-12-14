namespace Adliance.AspNetCore.Buddy.Authentication;

/// <summary>
/// The authenticated user returned by <see cref="IBasicAuthenticationService.AuthenticateAsync"/>.
/// </summary>
public class BasicAuthenticationUser
{
    /// <summary>
    /// The user identifier, emitted as <see cref="System.Security.Claims.ClaimTypes.NameIdentifier"/> claim (empty string if <see langword="null"/>).
    /// </summary>
    public string? Id { get; set; }

    /// <summary>
    /// The user name, emitted as <see cref="System.Security.Claims.ClaimTypes.Name"/> claim (empty string if <see langword="null"/>).
    /// </summary>
    public string? Name { get; set; }
}
