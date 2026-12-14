using System;
using System.Buffers.Text;
using System.Text.Json;
using System.Threading;
using Azure.Core;
using Azure.Identity;
using Npgsql;

namespace Adliance.AspNetCore.Buddy.Npgsql;

/// <summary>
/// Passwordless authentication against Azure Database for PostgreSQL with Microsoft Entra ID access tokens
/// (scope <c>https://ossrdbms-aad.database.windows.net/.default</c>) that are used as the password and refreshed in the background.
/// </summary>
public static class PostgresEntraAuthentication
{
    private const string Scope = "https://ossrdbms-aad.database.windows.net/.default";

    // Managed identity tokens live for about a day and user tokens for about an hour. The credential
    // caches the token itself, so asking it this often costs nothing until one is actually about to expire.
    private static readonly TimeSpan RefreshInterval = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan FailedRefreshInterval = TimeSpan.FromSeconds(10);

    /// <summary>
    /// Determines whether Entra authentication is needed, i.e. whether <paramref name="connectionString"/> contains no password.
    /// </summary>
    /// <param name="connectionString">An Npgsql connection string.</param>
    /// <returns><c>true</c> if the connection string has no (or an empty) <c>Password</c>; this is also the case for an empty connection string.</returns>
    /// <exception cref="ArgumentException">Thrown if <paramref name="connectionString"/> is not a valid Npgsql connection string.</exception>
    public static bool IsRequired(string connectionString)
        => string.IsNullOrWhiteSpace(new NpgsqlConnectionStringBuilder(connectionString).Password);

    /// <summary>
    /// Configures <paramref name="builder"/> to authenticate with Entra ID tokens obtained from a new
    /// <see cref="DefaultAzureCredential"/> (managed identity in Azure, developer sign-in locally).
    /// See <see cref="Configure(NpgsqlDataSourceBuilder, TokenCredential)"/> for details.
    /// </summary>
    /// <param name="builder">The data source builder to configure; modified in place.</param>
    public static void Configure(NpgsqlDataSourceBuilder builder)
    {
        Configure(builder, new DefaultAzureCredential());
    }

    /// <summary>
    /// Configures <paramref name="builder"/> to authenticate with Entra ID access tokens from <paramref name="credential"/>.
    /// A periodic password provider requests a token every 5 minutes (the credential caches it until shortly before expiry),
    /// retrying after 10 seconds on failure.
    /// </summary>
    /// <remarks>
    /// If the connection string has no <c>Username</c>, a token is requested synchronously right away and the username is
    /// derived from it: the last segment of the <c>xms_mirid</c> claim for managed identities (the identity name, or for a
    /// system-assigned identity the name of the resource it belongs to, e.g. the App Service), otherwise the <c>upn</c>,
    /// <c>preferred_username</c> or <c>unique_name</c> claim for users. Set <c>Username</c> explicitly when access is granted
    /// via a group or the PostgreSQL role has a different name.
    /// </remarks>
    /// <param name="builder">The data source builder to configure; its connection string username may be set.</param>
    /// <param name="credential">The credential that provides the access tokens.</param>
    /// <exception cref="InvalidOperationException">Thrown if no username is configured and none can be derived from the token.</exception>
    public static void Configure(NpgsqlDataSourceBuilder builder, TokenCredential credential)
    {
        var tokenRequest = new TokenRequestContext([Scope]);

        // PostgreSQL still needs a role to log in as. Without one in the connection string, it is the
        // name the identity was added to the server under, which by default is its display name - and
        // for a managed identity that is the last segment of its resource id. This guess is wrong when
        // access is granted through a group.
        if (string.IsNullOrWhiteSpace(builder.ConnectionStringBuilder.Username))
        {
            builder.ConnectionStringBuilder.Username = UsernameFromToken(credential.GetToken(tokenRequest, CancellationToken.None).Token);
        }

        builder.UsePeriodicPasswordProvider(
            async (_, cancellationToken) => (await credential.GetTokenAsync(tokenRequest, cancellationToken)).Token,
            RefreshInterval,
            FailedRefreshInterval);
    }

    private static string UsernameFromToken(string token)
    {
        var parts = token.Split('.');
        if (parts.Length < 2)
        {
            throw new InvalidOperationException("The Entra access token for PostgreSQL is not a JWT.");
        }

        using var claims = JsonDocument.Parse(Base64Url.DecodeFromChars(parts[1]));

        // A managed identity: /subscriptions/.../userAssignedIdentities/{name}, or for a system-assigned
        // one the resource it belongs to, e.g. /subscriptions/.../sites/{app name}.
        if (claims.RootElement.TryGetProperty("xms_mirid", out var resourceId) && resourceId.GetString() is { Length: > 0 } id)
        {
            return id.TrimEnd('/').Split('/')[^1];
        }

        // A user, which is what a developer running the site locally signs in as.
        foreach (var claim in new[] { "upn", "preferred_username", "unique_name" })
        {
            if (claims.RootElement.TryGetProperty(claim, out var value) && value.GetString() is { Length: > 0 } name)
            {
                return name;
            }
        }

        throw new InvalidOperationException("Unable to derive a PostgreSQL username from the Entra access token. Add \"Username=...\" to the database connection string.");
    }
}
