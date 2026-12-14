namespace Adliance.AspNetCore.Buddy.Npgsql;

/// <summary>
/// Settings for a PostgreSQL database, typically bound from the <c>"Database"</c> configuration section.
/// Used by <see cref="Extensions.ServiceCollectionExtensions"/>, <see cref="PostgresMigration"/> and
/// <see cref="Extensions.HangfireExtensions"/>. Can be subclassed to bind several databases from different sections.
/// </summary>
public class PostgresDatabaseOptions
{
    /// <summary>
    /// The Npgsql connection string (JSON key <c>ConnectionString</c>). Defaults to an empty string, which means "not configured".
    /// If it contains no <c>Password</c>, Microsoft Entra ID authentication is used (see <see cref="PostgresEntraAuthentication"/>).
    /// </summary>
    public string ConnectionString { get; set; } = string.Empty;

    /// <summary>
    /// <c>true</c> if <see cref="ConnectionString"/> is not empty or whitespace.
    /// </summary>
    public bool IsConfigured => !string.IsNullOrWhiteSpace(ConnectionString);

    /// <summary>
    /// Whether <see cref="PostgresMigration"/> applies pending migrations (JSON key <c>EnableMigrations</c>). Defaults to <c>true</c>.
    /// </summary>
    public bool EnableMigrations { get; set; } = true;

    /// <summary>
    /// The timeout in seconds for regular database commands (JSON key <c>CommandTimeoutSeconds</c>). Defaults to <c>10</c>.
    /// Kept short so that a database that has stopped answering does not hold every request open for the provider's default half-minute.
    /// </summary>
    public int CommandTimeoutSeconds { get; set; } = 10;

    /// <summary>
    /// The timeout in seconds for each command of a migration, which may rebuild indexes or move data around
    /// (JSON key <c>MigrationCommandTimeoutSeconds</c>). Defaults to <c>600</c>.
    /// </summary>
    public int MigrationCommandTimeoutSeconds { get; set; } = 600;
}
