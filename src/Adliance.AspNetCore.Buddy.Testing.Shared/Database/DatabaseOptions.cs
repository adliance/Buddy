using DotNet.Testcontainers.Configurations;
using DotNet.Testcontainers.Networks;
using Microsoft.Extensions.Logging;

namespace Adliance.AspNetCore.Buddy.Testing.Shared.Database;

/// <summary>
/// Describes the database a fixture provides (see <see cref="BuddyFixtureOptions{TEntryPoint}.Database"/>).
/// </summary>
public class DatabaseOptions
{
    /// <summary>
    /// The Docker network the database container joins (alias <c>db</c>). Set by the fixture to its shared network; only needs to be
    /// set when calling <see cref="DatabaseHelper.Setup"/> directly with a container type.
    /// </summary>
    public INetwork? Network { get; set; }

    /// <summary>
    /// Which database to use. Default: <see cref="DatabaseType.UseSqlServerContainer"/>.
    /// </summary>
    public DatabaseType Type { get; set; }

    /// <summary>
    /// The wait strategy that determines when the database container is ready. Default (<c>null</c>): until the database port
    /// (1433 or 5432) is available inside the container.
    /// </summary>
    public IWaitForContainerOS? DbWaitStrategy { get; set; }

    /// <summary>
    /// The connection string of an existing server, as seen from the test process (e.g. using <c>localhost</c>). Required for
    /// <see cref="DatabaseType.UseSqlServerLocal"/> and <see cref="DatabaseType.UsePostgresLocal"/>, ignored otherwise. Default: <c>null</c>.
    /// </summary>
    public string? LocalDbConnectionString { get; set; }

    /// <summary>
    /// The logger Testcontainers uses for the database container's operations. Default: a new <see cref="InMemoryLogger"/>.
    /// </summary>
    public ILogger Logger { get; set; } = new InMemoryLogger();

    /// <summary>
    /// The Docker image used for <see cref="DatabaseType.UseSqlServerContainer"/>. Default: <c>mcr.microsoft.com/mssql/server:2022-latest</c>.
    /// </summary>
    /// <seealso href="https://mcr.microsoft.com/en-us/artifact/mar/mssql/server/tags">
    /// SQL Server Container Versioning
    /// </seealso>
    public string DefaultSqlServerDockerImage { get; set; } = "mcr.microsoft.com/mssql/server:2022-latest";

    /// <summary>
    /// The Docker image used for <see cref="DatabaseType.UsePostgresContainer"/>. Default: <c>docker.io/library/postgres:18-alpine</c>.
    /// </summary>
    /// <seealso href="https://hub.docker.com/_/postgres">
    /// Postgres Container Versioning
    /// </seealso>
    public string DefaultPostgresDockerImage { get; set; } = "docker.io/library/postgres:18-alpine";
}

/// <summary>
/// The kind of database a fixture provides. The fixture passes the member name to the app as configuration key <c>DatabaseType</c>.
/// </summary>
public enum DatabaseType
{
    /// <summary>Starts a SQL Server container (see <see cref="DatabaseOptions.DefaultSqlServerDockerImage"/>).</summary>
    UseSqlServerContainer,

    /// <summary>Uses an existing SQL Server via <see cref="DatabaseOptions.LocalDbConnectionString"/>.</summary>
    UseSqlServerLocal,

    /// <summary>Starts a PostgreSQL container (see <see cref="DatabaseOptions.DefaultPostgresDockerImage"/>).</summary>
    UsePostgresContainer,

    /// <summary>Uses an existing PostgreSQL server via <see cref="DatabaseOptions.LocalDbConnectionString"/>.</summary>
    UsePostgresLocal
}
