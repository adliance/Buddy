using Adliance.AspNetCore.Buddy.Testing.Shared.Containers;
using Adliance.AspNetCore.Buddy.Testing.Shared.Database;
using Adliance.AspNetCore.Buddy.Testing.Shared.InProcess;
using Adliance.AspNetCore.Buddy.Testing.Shared.Playwright;

namespace Adliance.AspNetCore.Buddy.Testing.Shared;

/// <summary>
/// Describes which dependencies a <see cref="BuddyFixtureBase{TOptions,TEntryPoint}"/> starts.
/// Derive from this class, set the properties in the parameterless constructor and pass the derived type as
/// <c>TOptions</c> to the fixture. Every option that is left <c>null</c> (or empty) is not started.
/// </summary>
/// <typeparam name="TEntryPoint">
/// A type from the web app's assembly, usually its <c>Program</c> class (for top-level statements add
/// <c>public partial class Program;</c> so it's visible to the test project).
/// </typeparam>
/// <example>
/// <code>
/// public class MyOptions : BuddyFixtureOptions&lt;Program&gt;
/// {
///     public MyOptions()
///     {
///         InProcess = new InProcessOptions&lt;Program&gt; { DbConnectionStringConfigurationKey = "ConnectionStrings:Default" };
///         Database = new DatabaseOptions { Type = DatabaseType.UsePostgresContainer };
///     }
/// }
/// </code>
/// </example>
public class BuddyFixtureOptions<TEntryPoint> where TEntryPoint : class
{
    /// <summary>
    /// If set, the web app is hosted in the test process via <c>WebApplicationFactory</c>. Default: <c>null</c>.
    /// </summary>
    public InProcessOptions<TEntryPoint>? InProcess { get; set; }

    /// <summary>
    /// If set, a database (SQL Server or PostgreSQL, in a container or an existing local one) is provided
    /// before any app is started. Default: <c>null</c>.
    /// </summary>
    public DatabaseOptions? Database { get; set; }

    /// <summary>
    /// Containers to start (e.g. the web app built from its Dockerfile, or mock services). They are started one after
    /// another in list order. Default: empty.
    /// </summary>
    public List<ContainerOptions> InContainer { get; set; } = new();

    /// <summary>
    /// If set, a Playwright Chromium browser is launched for UI tests. Default: <c>null</c>.
    /// </summary>
    public PlaywrightOptions? Playwright { get; set; }
}
