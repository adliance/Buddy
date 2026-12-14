# Adliance.AspNetCore.Buddy.Testing.v3

Integration tests for ASP.NET Core apps with **xUnit v3**. A single class fixture starts the app under test (in-process via `WebApplicationFactory`, or in a Docker container built from its Dockerfile), a SQL Server or PostgreSQL database via Testcontainers, and a Playwright Chromium browser for UI tests. It disposes all of them again after the tests.

This package only contains the xUnit v3 adapter `BuddyFixture<TOptions, TEntryPoint>`. Everything else (options, helpers, `Page` extensions) comes from [Adliance.AspNetCore.Buddy.Testing.Shared](https://www.nuget.org/packages/Adliance.AspNetCore.Buddy.Testing.Shared/), which is referenced transitively. Its README has the full option reference: https://github.com/adliance/Buddy/blob/master/src/Adliance.AspNetCore.Buddy.Testing.Shared/README.md

Using xUnit v2? Use [Adliance.AspNetCore.Buddy.Testing](https://www.nuget.org/packages/Adliance.AspNetCore.Buddy.Testing/) instead. Don't reference both. xUnit v3 requires the fixture to live in a separate assembly from the v2 one (see https://github.com/xunit/xunit/issues/3183).

## Installation

```
dotnet add package Adliance.AspNetCore.Buddy.Testing.v3
```

Target framework: net11.0. Depends on: `xunit.v3.extensibility.core` 4.0.x and Adliance.AspNetCore.Buddy.Testing.Shared (Microsoft.AspNetCore.Mvc.Testing, Testcontainers.MsSql, Testcontainers.PostgreSql, Microsoft.Playwright).

Your test project additionally needs `xunit.v3`, `Microsoft.NET.Test.Sdk`, `xunit.runner.visualstudio` (xUnit v3 test projects are executables, `<OutputType>Exe</OutputType>`) and a reference to the web project.

### Prerequisites

- **Docker** must be running if you use a container (app in container, prebuilt image, or `UseSqlServerContainer`/`UsePostgresContainer`).
- **Playwright browsers** must be installed if you set `Playwright`. After building the test project, run `pwsh bin/Debug/net11.0/playwright.ps1 install` (plus `install-deps` on Linux build agents).
- The web app's `Program` class must be visible to the test project. With top-level statements, add `public partial class Program;` to `Program.cs`.

## Usage

### 1. Describe the dependencies

```csharp
using Adliance.AspNetCore.Buddy.Testing.Shared;
using Adliance.AspNetCore.Buddy.Testing.Shared.Database;
using Adliance.AspNetCore.Buddy.Testing.Shared.InProcess;
using Adliance.AspNetCore.Buddy.Testing.Shared.Playwright;
using DotNet.Testcontainers.Builders;

public class InProcessOptionsSqlServer : BuddyFixtureOptions<Program>
{
    public InProcessOptionsSqlServer()
    {
        InProcess = new InProcessOptions<Program>
        {
            ContentRoot = CommonDirectoryPath.GetProjectDirectory().DirectoryPath,
            DbConnectionStringConfigurationKey = "DatabaseConnectionString",
            UseKestrel = true // so the Playwright browser can reach the in-process app
        };

        Playwright = new PlaywrightOptions();

        Database = new DatabaseOptions
        {
            Type = DatabaseType.UseSqlServerContainer
        };
    }
}
```

To run the app in a container built from its Dockerfile, add `ContainerOptions` to `InContainer`:

```csharp
InContainer.Add(new ContainerOptions
{
    DockerFileDirectory = CommonDirectoryPath.GetSolutionDirectory().DirectoryPath,
    DockerFileName = "MyApp.dockerfile",
    DbConnectionStringConfigurationKey = "DatabaseConnectionString"
});
```

You can also run a prebuilt image next to (or instead of) the app, for example a mock API:

```csharp
InContainer.Add(new ContainerOptions
{
    Image = new DockerImage("mockoon/cli:latest"),
    Port = 3000,
    ConfigureContainer = builder => builder
        .WithResourceMapping(Path.Combine(CommonDirectoryPath.GetProjectDirectory().DirectoryPath, "api-mock.json"), "/config")
        .WithEntrypoint("mockoon-cli", "start", "--data", "/config/api-mock.json")
});
```

### 2. (Optional) derive a fixture to add your own setup

```csharp
using Adliance.AspNetCore.Buddy.Testing.v3;
using Microsoft.EntityFrameworkCore;

public class WithDatabaseFixture<TOptions> : BuddyFixture<TOptions, Program>, IDisposable
    where TOptions : BuddyFixtureOptions<Program>, new()
{
    public MyDbContext Db = null!;

    protected override async Task AfterInit()
    {
        Db = new MyDbContext(new DbContextOptionsBuilder<MyDbContext>()
            .UseSqlServer(Database!.DbConnectionStringExternal).Options);
        await Db.Table.ExecuteDeleteAsync();
    }

    public void Dispose() => Db?.Dispose();
}
```

Hooks you can override, in call order: `BeforeInit`, `AfterDatabaseInit`, `AfterInit`, `BeforeDispose`, `AfterDispose`.

### 3. Write the tests

```csharp
using System.Net.Mime;
using Adliance.AspNetCore.Buddy.Testing.Shared.Extensions;
using Xunit;

public class DatabaseTest(WithDatabaseFixture<InProcessOptionsSqlServer> fixture)
    : IClassFixture<WithDatabaseFixture<InProcessOptionsSqlServer>>
{
    [Fact]
    public async Task Can_Get_Database()
    {
        var ct = TestContext.Current.CancellationToken;
        await fixture.Db.Table.AddAsync(new TableRow { Name = "Row 1" }, ct);
        await fixture.Db.SaveChangesAsync(ct);

        var response = await fixture.Client.GetAsync("/Home/Database", ct);
        response.EnsureSuccessStatusCode();
        Assert.Contains("There are 1 rows in the database.", await response.Content.ReadAsStringAsync(ct));
    }

    [Fact]
    public async Task Can_Make_Screenshot()
    {
        Assert.SkipWhen(fixture.Options.Playwright == null, "Playwright disabled.");

        await fixture.Page.Navigate(fixture.Client, "/Home/Database");
        var screenshot = await fixture.Page.Screenshot("database"); // also saved to ./screenshots/database.png
        TestContext.Current.AddAttachment("database.png", screenshot, MediaTypeNames.Image.Png);
        Assert.Contains("rows in the database", await fixture.Page.ContentAsync());
    }
}
```

`fixture.Client` is the `HttpClient` of the in-process app, or of the first container if there is no in-process app. To talk to a specific container, use `fixture.InContainers[i].Client`. `fixture.Page` is a Playwright page that is created on first access and then shared. `fixture.Database`, `fixture.InProcess` and `fixture.Playwright` give access to the underlying resources.

The sample project disables parallelization, because tests of a fixture share the database and the browser page:

```csharp
using Xunit.Sdk;
using Xunit.v3;

[assembly: Parallelization(Mode = ParallelMode.None)]
```

More examples: https://github.com/adliance/Buddy/tree/master/test/Adliance.AspNetCore.Buddy.Testing.v3.Test

## API overview

- `Adliance.AspNetCore.Buddy.Testing.v3.BuddyFixture<TOptions, TEntryPoint>`: the xUnit v3 fixture. It implements `IAsyncLifetime` with `ValueTask InitializeAsync()`/`DisposeAsync()` and derives from `Adliance.AspNetCore.Buddy.Testing.Shared.BuddyFixtureBase<TOptions, TEntryPoint>`.
- Options, results and helpers (`BuddyFixtureOptions`, `InProcessOptions`, `ContainerOptions`, `DatabaseOptions`, `PlaywrightOptions`, `PageExtensions`, ...) are documented in the Testing.Shared README.

## Notes

- xUnit creates one class fixture per test class, so each test class starts its own containers. Fixture initialization is serialized process-wide.
- The fixture doesn't create the database `db` that the connection strings point to. The app (e.g. EF Core `MigrateAsync()` on startup) or your fixture must create it.
- A Playwright browser can't reach the in-memory TestServer. For UI tests against the in-process app, set `InProcessOptions.UseKestrel = true`, or run the app in a container.
