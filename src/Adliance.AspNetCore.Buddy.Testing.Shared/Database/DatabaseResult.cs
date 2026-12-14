using Testcontainers.MsSql;
using Testcontainers.PostgreSql;

namespace Adliance.AspNetCore.Buddy.Testing.Shared.Database;

/// <summary>
/// The database provided by <see cref="DatabaseHelper.Setup"/>. Disposing it stops and removes the database container, if any.
/// </summary>
public class DatabaseResult : IAsyncDisposable
{
    /// <summary>
    /// The SQL Server container for <see cref="DatabaseType.UseSqlServerContainer"/>; otherwise <c>null</c>.
    /// </summary>
    public MsSqlContainer? MsSqlContainer { get; set; }

    /// <summary>
    /// The PostgreSQL container for <see cref="DatabaseType.UsePostgresContainer"/>; otherwise <c>null</c>.
    /// </summary>
    public PostgreSqlContainer? PostgresContainer { get; set; }

    /// <summary>
    /// The connection string to use from other containers in the same Docker network (host <c>db</c>, or
    /// <c>host.docker.internal</c> for local databases). Passed to app containers.
    /// </summary>
    public string? DbConnectionStringInternal { get; set; }

    /// <summary>
    /// The connection string to use from the test process and the in-process app (<c>localhost</c> with the mapped port).
    /// Use it e.g. in <see cref="BuddyFixtureBase{TOptions,TEntryPoint}.AfterInit"/> to create a DbContext for arranging and asserting data.
    /// </summary>
    public string? DbConnectionStringExternal { get; set; }

    /// <summary>
    /// Stops and removes the database container, if one was started. Local databases are left untouched.
    /// </summary>
    /// <returns>A task that completes when the container has been removed.</returns>
    public async ValueTask DisposeAsync()
    {
        if (MsSqlContainer != null)
        {
            await MsSqlContainer.DisposeAsync().ConfigureAwait(false);
        }

        if (PostgresContainer != null)
        {
            await PostgresContainer.DisposeAsync().ConfigureAwait(false);
        }
    }
}
