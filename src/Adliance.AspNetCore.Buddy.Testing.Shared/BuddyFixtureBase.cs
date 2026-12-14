using Adliance.AspNetCore.Buddy.Testing.Shared.Containers;
using Adliance.AspNetCore.Buddy.Testing.Shared.Database;
using Adliance.AspNetCore.Buddy.Testing.Shared.InProcess;
using Adliance.AspNetCore.Buddy.Testing.Shared.Playwright;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Networks;
using Microsoft.Playwright;

namespace Adliance.AspNetCore.Buddy.Testing.Shared;

internal static class SemaphoreHelper
{
    internal static readonly SemaphoreSlim SemaphoreSlim = new(1);
}

/// <summary>
/// Test-framework independent base of the Buddy test fixture. It starts the dependencies described by
/// <typeparamref name="TOptions"/> (database, app containers, in-process app, Playwright browser) and disposes them again.
/// Don't use it directly; use <c>BuddyFixture</c> from <c>Adliance.AspNetCore.Buddy.Testing</c> (xUnit v2) or
/// <c>Adliance.AspNetCore.Buddy.Testing.v3</c> (xUnit v3), which wire <see cref="InitializeAsync"/> and
/// <see cref="DisposeAsync"/> to xUnit's <c>IAsyncLifetime</c>.
/// </summary>
/// <remarks>
/// <see cref="InitializeAsync"/> runs in this order: <see cref="BeforeInit"/>, Docker network, database,
/// <see cref="AfterDatabaseInit"/>, containers, in-process app, Playwright, <see cref="AfterInit"/>.
/// Requires a running Docker daemon as soon as a container is involved.
/// </remarks>
/// <typeparam name="TOptions">The options type describing the dependencies; instantiated once per fixture via its parameterless constructor.</typeparam>
/// <typeparam name="TEntryPoint">A type from the web app's assembly, usually its <c>Program</c> class.</typeparam>
public class BuddyFixtureBase<TOptions, TEntryPoint>
    where TOptions : BuddyFixtureOptions<TEntryPoint>, new() where TEntryPoint : class
{
    /// <summary>
    /// The Docker network shared by the database and app containers. Created by <see cref="InitializeAsync"/> only when a
    /// database container or a container without <see cref="ContainerOptions.UseLocalAppInstead"/> is configured; otherwise <c>null</c>.
    /// If you assign a network before initialization (e.g. in <see cref="BeforeInit"/>), it is used instead of creating one.
    /// </summary>
    public INetwork? Network;

    /// <summary>
    /// The database provided for this fixture, with its connection strings. <c>null</c> if <see cref="BuddyFixtureOptions{TEntryPoint}.Database"/> is not set
    /// or before initialization.
    /// </summary>
    public DatabaseResult? Database { get; set; }

    /// <summary>
    /// The started containers, in the order of <see cref="BuddyFixtureOptions{TEntryPoint}.InContainer"/>.
    /// </summary>
    public List<ContainerResult> InContainers { get; set; } = [];

    /// <summary>
    /// The in-process app. <c>null</c> if <see cref="BuddyFixtureOptions{TEntryPoint}.InProcess"/> is not set or before initialization.
    /// </summary>
    public InProcessResult<TEntryPoint>? InProcess { get; set; }

    /// <summary>
    /// The Playwright instance and browser. <c>null</c> if <see cref="BuddyFixtureOptions{TEntryPoint}.Playwright"/> is not set or before initialization.
    /// </summary>
    public PlaywrightResult? Playwright { get; set; }

    /// <summary>
    /// The options instance of this fixture, created with <c>new TOptions()</c>. <see cref="InitializeAsync"/> mutates it
    /// (sets networks and adds the connection-string and <c>DatabaseType</c> configuration entries).
    /// </summary>
    public TOptions Options { get; } = new();

    /// <summary>
    /// Starts all configured dependencies. Initialization of all fixtures in the process is serialized by a static lock,
    /// so only one fixture initializes at a time.
    /// </summary>
    /// <remarks>
    /// If a database is configured, the connection string is added to the app's configuration under
    /// <see cref="ContainerOptions.DbConnectionStringConfigurationKey"/> / <see cref="InProcessOptions{TEntryPoint}.DbConnectionStringConfigurationKey"/>
    /// (containers get <see cref="DatabaseResult.DbConnectionStringInternal"/>, the in-process app gets
    /// <see cref="DatabaseResult.DbConnectionStringExternal"/>), and the key <c>DatabaseType</c> is set to the
    /// <see cref="DatabaseType"/> name. Existing keys in the configuration dictionaries are not overwritten.
    /// </remarks>
    /// <exception cref="Exception">Thrown when a dependency cannot be set up, e.g. a local database without connection string, or Docker/Playwright errors.</exception>
    public async Task InitializeAsync()
    {
        await SemaphoreHelper.SemaphoreSlim.WaitAsync().ConfigureAwait(false);

        try
        {
            // ReSharper disable once VirtualMemberCallInConstructor
            await BeforeInit().ConfigureAwait(false);

            await InitNetworkIfNecessary().ConfigureAwait(false);

            if (Options.Database != null)
            {
                Options.Database.Network = Network!;
                Database = await DatabaseHelper.Setup(Options.Database).ConfigureAwait(false);
            }

            await AfterDatabaseInit().ConfigureAwait(false);

            if (Options.InContainer.Any())
            {
                foreach (var o in Options.InContainer)
                {
                    o.Network = Network!;
                }

                if (Database != null)
                {
                    foreach (var o in Options.InContainer)
                    {
                        if (!string.IsNullOrWhiteSpace(o.DbConnectionStringConfigurationKey))
                        {
                            o.Configuration.TryAdd(o.DbConnectionStringConfigurationKey, Database.DbConnectionStringInternal);
                        }

                        o.Configuration.TryAdd("DatabaseType", Options.Database!.Type.ToString());
                    }
                }

                foreach (var o in Options.InContainer)
                {
                    InContainers.Add(await ContainerHelper.Setup(o).ConfigureAwait(false));
                }
            }

            if (Options.InProcess != null)
            {
                if (Database != null)
                {
                    if (!string.IsNullOrWhiteSpace(Options.InProcess.DbConnectionStringConfigurationKey))
                    {
                        Options.InProcess.Configuration.TryAdd(Options.InProcess.DbConnectionStringConfigurationKey, Database.DbConnectionStringExternal);
                    }

                    Options.InProcess.Configuration.TryAdd("DatabaseType", Options.Database!.Type.ToString());
                }

                InProcess = await InProcessHelper.Setup(Options.InProcess).ConfigureAwait(false);
            }

            if (Options.Playwright != null)
            {
                Playwright = await PlaywrightHelper.Setup(Options.Playwright).ConfigureAwait(false);
            }

            // ReSharper disable once VirtualMemberCallInConstructor
            await AfterInit().ConfigureAwait(false);
        }
        finally
        {
            SemaphoreHelper.SemaphoreSlim.Release();
        }
    }

    /// <summary>
    /// Is called before any initialization of the fixture dependencies (containers etc.).
    /// Override it to adjust <see cref="Options"/> at runtime. The default implementation does nothing.
    /// </summary>
    /// <returns>A task that completes when the hook is done.</returns>
    protected virtual async Task BeforeInit()
    {
        await Task.CompletedTask;
    }

    /// <summary>
    /// Is called after the initialization of all fixture dependencies (containers etc.).
    /// Use (override) to initialize your test-specific stuff, for example a DbContext on
    /// <see cref="DatabaseResult.DbConnectionStringExternal"/> or additional containers. The default implementation does nothing.
    /// </summary>
    /// <returns>A task that completes when the hook is done.</returns>
    protected virtual async Task AfterInit()
    {
        await Task.CompletedTask;
    }

    /// <summary>
    /// Is called after the database has been provided (or right after the network if no database is configured), before
    /// any app container or in-process app is started. Use it e.g. to seed data the app needs on startup.
    /// The default implementation does nothing.
    /// </summary>
    /// <returns>A task that completes when the hook is done.</returns>
    protected virtual async Task AfterDatabaseInit()
    {
        await Task.CompletedTask;
    }

    /// <summary>
    /// Is called before any dependencies are being disposed.
    /// Use (override) to dispose your own dependencies that you create in, for example, <see cref="AfterInit"/>.
    /// The default implementation does nothing.
    /// </summary>
    /// <returns>A task that completes when the hook is done.</returns>
    protected virtual async Task BeforeDispose()
    {
        await Task.CompletedTask;
    }

    /// <summary>
    /// Is called after all dependencies have been disposed. The default implementation does nothing.
    /// </summary>
    /// <returns>A task that completes when the hook is done.</returns>
    protected virtual async Task AfterDispose()
    {
        await Task.CompletedTask;
    }

    private async Task InitNetworkIfNecessary()
    {
        var networkIsRequired = false;
        networkIsRequired = networkIsRequired || Options.Database?.Type is DatabaseType.UseSqlServerContainer or DatabaseType.UsePostgresContainer;
        networkIsRequired = networkIsRequired || Options.InContainer.Any(x => x.UseLocalAppInstead == null);
        if (!networkIsRequired)
        {
            return;
        }

        if (Network != null)
        {
            return;
        }

        var networkBuilder = new NetworkBuilder();
        Network = networkBuilder.Build();
        await Network.CreateAsync().ConfigureAwait(false);
    }

    /// <summary>
    /// Calls <see cref="BeforeDispose"/>, then disposes the Playwright browser, containers, network, in-process app and
    /// database in parallel (containers are stopped and removed), then calls <see cref="AfterDispose"/>.
    /// </summary>
    /// <returns>A task that completes when everything has been disposed.</returns>
    public async Task DisposeAsync()
    {
        await BeforeDispose();

        var disposeTasks = new List<Task>();
        if (Playwright != null)
        {
            disposeTasks.Add(Playwright.DisposeAsync().AsTask());
        }

        foreach (var c in InContainers)
        {
            disposeTasks.Add(c.DisposeAsync().AsTask());
        }

        if (Network != null)
        {
            disposeTasks.Add(Network.DisposeAsync().AsTask());
        }

        if (InProcess != null)
        {
            disposeTasks.Add(InProcess.DisposeAsync().AsTask());
        }

        if (Database != null)
        {
            disposeTasks.Add(Database.DisposeAsync().AsTask());
        }

        await Task.WhenAll(disposeTasks).ConfigureAwait(false);

        await AfterDispose();
    }

    /// <summary>
    /// Convenience property that returns the HttpClient that is most likely useful: the client of the in-process app if
    /// configured, otherwise the client of the first container. Its base address is the app's root URL.
    /// </summary>
    /// <exception cref="Exception">Thrown if neither an in-process app nor a container has been started.</exception>
    public HttpClient Client
    {
        get
        {
            if (InProcess != null)
            {
                return InProcess.Client;
            }

            if (InContainers.Any())
            {
                return InContainers.First().Client;
            }

            throw new Exception("No HttpClient initialized.");
        }
    }

    /// <summary>
    /// Convenience property that returns the fixture's Playwright page (<see cref="PlaywrightResult.Page"/>). The page is
    /// created on first access and the same instance is returned afterwards, so it is shared by all tests using this fixture.
    /// </summary>
    /// <exception cref="Exception">Thrown if <see cref="BuddyFixtureOptions{TEntryPoint}.Playwright"/> is not configured.</exception>
    public IPage Page
    {
        get
        {
            if (Playwright != null)
            {
                return Playwright.Page;
            }

            throw new Exception("No Playwright initialized.");
        }
    }
}
