# Adliance.AspNetCore.Buddy.Testing.Shared

Shared infrastructure for integration tests of ASP.NET Core apps: a test fixture that starts the app under test either in-process (`WebApplicationFactory`) or in a Docker container built from its Dockerfile, provides a SQL Server or PostgreSQL database via [Testcontainers](https://dotnet.testcontainers.org/), and launches a [Playwright](https://playwright.dev/dotnet/) Chromium browser for UI tests.

This package is test-framework independent. You normally don't reference it directly. Reference the package for your xUnit version, which brings this one in transitively and adds the `BuddyFixture` class that xUnit can use:

| xUnit version | Package | Fixture class |
|---|---|---|
| xUnit v2 (`xunit` 2.x) | [Adliance.AspNetCore.Buddy.Testing](https://www.nuget.org/packages/Adliance.AspNetCore.Buddy.Testing/) | `Adliance.AspNetCore.Buddy.Testing.BuddyFixture<TOptions, TEntryPoint>` |
| xUnit v3 (`xunit.v3`) | [Adliance.AspNetCore.Buddy.Testing.v3](https://www.nuget.org/packages/Adliance.AspNetCore.Buddy.Testing.v3/) | `Adliance.AspNetCore.Buddy.Testing.v3.BuddyFixture<TOptions, TEntryPoint>` |

All option, result and helper types live in this package, in the `Adliance.AspNetCore.Buddy.Testing.Shared.*` namespaces.

## Installation

```
dotnet add package Adliance.AspNetCore.Buddy.Testing.Shared
```

Target framework: net11.0. Depends on: `Microsoft.AspNetCore.App` (framework reference), Microsoft.AspNetCore.Mvc.Testing, Testcontainers.MsSql, Testcontainers.PostgreSql, Microsoft.Playwright, Npgsql.EntityFrameworkCore.PostgreSQL, Newtonsoft.Json.

## Setup

1. Make the app's entry point visible to the test project. With top-level statements, add this to the end of `Program.cs`:

   ```csharp
   public partial class Program;
   ```

2. Describe the dependencies in an options class that derives from `BuddyFixtureOptions<TEntryPoint>` and sets its properties in the parameterless constructor. Anything left `null`/empty is not started.

   ```csharp
   using Adliance.AspNetCore.Buddy.Testing.Shared;
   using Adliance.AspNetCore.Buddy.Testing.Shared.Database;
   using Adliance.AspNetCore.Buddy.Testing.Shared.InProcess;
   using Adliance.AspNetCore.Buddy.Testing.Shared.Playwright;
   using DotNet.Testcontainers.Builders;

   public class MyOptions : BuddyFixtureOptions<Program>
   {
       public MyOptions()
       {
           InProcess = new InProcessOptions<Program>
           {
               ContentRoot = CommonDirectoryPath.GetProjectDirectory().DirectoryPath,
               DbConnectionStringConfigurationKey = "DatabaseConnectionString",
               UseKestrel = true // required for Playwright against the in-process app
           };
           Database = new DatabaseOptions { Type = DatabaseType.UsePostgresContainer };
           Playwright = new PlaywrightOptions();
       }
   }
   ```

3. Use the options type with `BuddyFixture<MyOptions, Program>` from the xUnit-specific package (see its README).

### `BuddyFixtureOptions<TEntryPoint>`

| Property | Type | Default | Description |
|---|---|---|---|
| `InProcess` | `InProcessOptions<TEntryPoint>?` | `null` | Host the app in the test process. |
| `InContainer` | `List<ContainerOptions>` | empty | Containers to start (the app from its Dockerfile, or prebuilt images such as mock APIs), sequentially in list order. |
| `Database` | `DatabaseOptions?` | `null` | Database to provide before any app starts. |
| `Playwright` | `PlaywrightOptions?` | `null` | Launch a Chromium browser. |

### `InProcessOptions<TEntryPoint>` (namespace `...Testing.Shared.InProcess`)

| Property | Type | Default | Description |
|---|---|---|---|
| `ContentRoot` | `string` | `"./"` | Content root of the app (appsettings, `wwwroot`, views). The default is the current working directory; usually set to the web project's directory. |
| `Environment` | `string` | `"Test"` | Hosting environment name (so `appsettings.Test.json` is loaded). |
| `UseKestrel` | `bool` | `false` | Run on a real Kestrel server instead of the in-memory TestServer. Required if a Playwright browser should open the in-process app. |
| `Configuration` | `Dictionary<string, string?>` | empty | Extra configuration (`:` as section separator). Overrides `appsettings*.json`; environment variables override it. |
| `DbConnectionStringConfigurationKey` | `string` | `""` | If set and a database is configured, the external connection string is added to `Configuration` under this key. |
| `ConfigureWebAppServices` | `Action<IServiceCollection>?` | `null` | Applied via `IWebHostBuilder.ConfigureServices`. |
| `ConfigureWebAppTestServices` | `Action<IServiceCollection>?` | `null` | Applied via `ConfigureTestServices` (after the app's registrations). Use it to replace services with fakes. |

### `ContainerOptions` (namespace `...Testing.Shared.Containers`)

| Property | Type | Default | Description |
|---|---|---|---|
| `Image` | `DockerImage?` | `null` | Prebuilt image to run. If `null`, the image `localhost/{Repository}:latest` is built from the Dockerfile. |
| `Repository` | `string` | `"webapp"` | Image name when building from the Dockerfile. |
| `DockerFileDirectory` | `string` | `"./"` | Docker build context containing the Dockerfile. Usually `CommonDirectoryPath.GetSolutionDirectory().DirectoryPath`. |
| `DockerFileName` | `string` | `"dockerfile"` | Dockerfile name, relative to `DockerFileDirectory`. |
| `Port` | `int` | `80` | Port the service listens on inside the container; mapped to a random host port. |
| `NetworkAlias` | `string` | `"webapp"` | Host name of the container inside the Docker network. |
| `Configuration` | `Dictionary<string, string?>` | empty | Environment variables for the container (use `__` as section separator, e.g. `Smtp__Host`). |
| `DbConnectionStringConfigurationKey` | `string` | `""` | If set and a database is configured, the internal connection string is added to `Configuration` under this key. |
| `WaitStrategy` | `IWaitForContainerOS?` | wait until `Port` is open inside the container | When the container counts as ready. |
| `ConfigureContainer` | `Func<ContainerBuilder, ContainerBuilder>?` | `null` | Last-chance customization of the Testcontainers builder (resource mappings, entrypoint, ...). |
| `ClientTimeout` | `TimeSpan` | 10 seconds | Timeout of the container's `HttpClient`. |
| `UseLocalAppInstead` | `Uri?` | `null` | Don't start a container; use an already running app at this URL (handy for debugging). |
| `Logger` | `ILogger` | new `InMemoryLogger` | Logger Testcontainers uses for this container's operations. |
| `Network` | `INetwork?` | `null` | Always overwritten by the fixture with its shared network. |

### `DatabaseOptions` (namespace `...Testing.Shared.Database`)

| Property | Type | Default | Description |
|---|---|---|---|
| `Type` | `DatabaseType` | `UseSqlServerContainer` | `UseSqlServerContainer`, `UseSqlServerLocal`, `UsePostgresContainer` or `UsePostgresLocal`. |
| `DefaultSqlServerDockerImage` | `string` | `"mcr.microsoft.com/mssql/server:2022-latest"` | Image for `UseSqlServerContainer`. |
| `DefaultPostgresDockerImage` | `string` | `"docker.io/library/postgres:18-alpine"` | Image for `UsePostgresContainer`. |
| `LocalDbConnectionString` | `string?` | `null` | Connection string of an existing server (as seen from the test process). Required for the `...Local` types. |
| `DbWaitStrategy` | `IWaitForContainerOS?` | `null` (wait until port 1433/5432 is open) | When the database container counts as ready. |
| `Logger` | `ILogger` | new `InMemoryLogger` | Logger Testcontainers uses for the database container. |
| `Network` | `INetwork?` | `null` | Set by the fixture. |

### `PlaywrightOptions` (namespace `...Testing.Shared.Playwright`)

| Property | Type | Default | Description |
|---|---|---|---|
| `Playwright` | `PlaywrightType` | `HeadlessOnlyWhenRunningInAgent` | `HeadlessAlways`, `HeadedAlways`, or headless only on an Azure DevOps agent (`TF_BUILD` set). |
| `Timeout` | `int` | `30000` | Default action and navigation timeout of the page, in milliseconds. |
| `Headless` | `bool` (read-only) | | The effective headless flag. |

## Usage

### What the fixture does

`InitializeAsync()` runs these steps in order:

1. `BeforeInit()` (virtual hook).
2. Creates a Docker network if a database container or an app container is needed.
3. Provides the database (container alias `db`).
4. `AfterDatabaseInit()` (virtual hook).
5. Starts the containers in `InContainer`. If a database exists, each container gets the **internal** connection string under its `DbConnectionStringConfigurationKey` and `DatabaseType=<enum name>` as environment variables.
6. Starts the in-process app. It gets the **external** connection string under its `DbConnectionStringConfigurationKey` and `DatabaseType`.
7. Launches Playwright Chromium.
8. `AfterInit()` (virtual hook).

`DisposeAsync()` calls `BeforeDispose()`, disposes everything in parallel (containers are stopped and removed), then calls `AfterDispose()`.

Once initialized, the fixture exposes:

- `Client`: an `HttpClient` for the in-process app if configured, otherwise for the first container.
- `Page`: the Playwright page. It's created on first access and then reused.
- `Database`: a `DatabaseResult` with `DbConnectionStringExternal` (from the test process, `localhost:<mapped port>`) and `DbConnectionStringInternal` (from containers, host `db`), plus the Testcontainers container.
- `InContainers`, `InProcess`, `Playwright`, `Network`, `Options`: the underlying results.

### Accessing the database from tests

Override `AfterInit` in a derived fixture to create your own `DbContext` on the external connection string:

```csharp
public class MyFixture : BuddyFixture<MyOptions, Program>, IDisposable
{
    public MyDbContext Db { get; private set; } = null!;

    protected override Task AfterInit()
    {
        Db = new MyDbContext(new DbContextOptionsBuilder<MyDbContext>()
            .UseNpgsql(Database!.DbConnectionStringExternal).Options);
        return Task.CompletedTask;
    }

    public void Dispose() => Db.Dispose();
}
```

The app can use the `DatabaseType` configuration value (the `DatabaseType` enum name) to pick the matching EF Core provider.

### Running the app in a container

```csharp
InContainer.Add(new ContainerOptions
{
    DockerFileDirectory = CommonDirectoryPath.GetSolutionDirectory().DirectoryPath,
    DockerFileName = "MyApp.dockerfile",
    DbConnectionStringConfigurationKey = "DatabaseConnectionString"
});
```

The container gets `ASPNETCORE_URLS=http://+`, so the app listens on port 80 (the default `Port`).

### Running a prebuilt image, e.g. a mock API

```csharp
InContainer.Add(new ContainerOptions
{
    Image = new DockerImage("mockoon/cli:latest"),
    Port = 3000,
    ConfigureContainer = builder => builder
        .WithResourceMapping(Path.Combine(CommonDirectoryPath.GetProjectDirectory().DirectoryPath, "api-mock.json"), "/config")
        .WithEntrypoint("mockoon-cli", "start", "--data", "/config/api-mock.json")
});
// in a test: fixture.InContainers[0].Client
```

### Playwright helpers

`Adliance.AspNetCore.Buddy.Testing.Shared.Extensions.PageExtensions`:

```csharp
await fixture.Page.Navigate(fixture.Client, "/Home/Database");        // base address of the client + relative URL
var png = await fixture.Page.Screenshot("database");                  // full page, saved to ./screenshots/database.png
```

Use `PlaywrightHelper.SetupPage(fixture.Playwright!, fixture.Options.Playwright!)` to get a fresh page, and `PlaywrightHelper.SetupBrowser(...)` followed by `SetupPage(...)` for a fresh browser.

## API overview

`Adliance.AspNetCore.Buddy.Testing.Shared`
- `BuddyFixtureBase<TOptions, TEntryPoint>`: the fixture logic, with lifecycle hooks `BeforeInit`, `AfterDatabaseInit`, `AfterInit`, `BeforeDispose`, `AfterDispose`.
- `BuddyFixtureOptions<TEntryPoint>`: the base class for your options.
- `BuddyEnvironment.IsRunningInAgent`: `true` on Azure DevOps agents.
- `InMemoryLogger`: an `ILogger` that collects entries in `Logs`.

`...Testing.Shared.InProcess`: `InProcessOptions<TEntryPoint>`, `InProcessHelper`, `InProcessResult<TEntryPoint>` (`Factory`, `Client`).

`...Testing.Shared.Containers`: `ContainerOptions`, `ContainerHelper` (usable without a fixture), `ContainerResult` (`Image`, `Container`, `Url`, `Client`).

`...Testing.Shared.Database`: `DatabaseOptions`, `DatabaseType`, `DatabaseHelper`, `DatabaseResult` (`MsSqlContainer`, `PostgresContainer`, `DbConnectionStringInternal`, `DbConnectionStringExternal`).

`...Testing.Shared.Playwright`: `PlaywrightOptions`, `PlaywrightType`, `PlaywrightHelper` (`Setup`, `SetupBrowser`, `SetupPage`), `PlaywrightResult` (`Playwright`, `Browser`, `Page`).

`...Testing.Shared.Extensions`: `PageExtensions` (`Navigate`, `Screenshot`).

## Notes

- **Docker** must be running for container apps and container databases. The SQL Server image is x64 only; on Apple Silicon it runs under emulation.
- **Playwright browsers** must be installed once per machine/agent. After building the test project, run `pwsh bin/Debug/net11.0/playwright.ps1 install` (plus `install-deps` on Linux agents).
- The fixture does not create the database named `db` the connection strings point to. Let the app create it (e.g. EF Core `Database.MigrateAsync()` on startup) or create it in `AfterDatabaseInit`.
- For the `...Local` database types, the internal connection string is the local one with `localhost` replaced by `host.docker.internal`. Nothing is created or cleaned up.
- Initialization of all fixtures in a test process is serialized by a static lock. xUnit creates one class fixture instance per test class, so every class gets its own containers. Share a fixture through an xUnit collection fixture to save startup time.
- The Playwright page is shared by all tests of a fixture. The sample projects disable test parallelization.
- An in-process app without `UseKestrel = true` runs on the in-memory TestServer, which a browser cannot reach. For Playwright, use `UseKestrel` or a container.
- `PlaywrightHelper.SetupBrowser` closes the current page but leaves it assigned. Call `SetupPage` afterwards.
- `Screenshot` writes to `./screenshots` relative to the current working directory (usually the test output directory) and overwrites existing files.
