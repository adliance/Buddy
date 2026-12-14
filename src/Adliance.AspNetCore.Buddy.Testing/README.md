# Adliance.AspNetCore.Buddy.Testing

Integration tests for ASP.NET Core apps with **xUnit v2**. A single class fixture starts the app under test (in-process via `WebApplicationFactory`, or in a Docker container built from its Dockerfile), a SQL Server or PostgreSQL database via Testcontainers, and a Playwright Chromium browser for UI tests. It disposes all of them again after the tests.

This package only contains the xUnit v2 adapter `BuddyFixture<TOptions, TEntryPoint>`. Everything else (options, helpers, `Page` extensions) comes from [Adliance.AspNetCore.Buddy.Testing.Shared](https://www.nuget.org/packages/Adliance.AspNetCore.Buddy.Testing.Shared/), which is referenced transitively. Its README has the full option reference: https://github.com/adliance/Buddy/blob/master/src/Adliance.AspNetCore.Buddy.Testing.Shared/README.md

Using xUnit v3? Use [Adliance.AspNetCore.Buddy.Testing.v3](https://www.nuget.org/packages/Adliance.AspNetCore.Buddy.Testing.v3/) instead. Don't reference both.

## Installation

```
dotnet add package Adliance.AspNetCore.Buddy.Testing
```

Target framework: net11.0. Depends on: `xunit` 2.9.x and Adliance.AspNetCore.Buddy.Testing.Shared (Microsoft.AspNetCore.Mvc.Testing, Testcontainers.MsSql, Testcontainers.PostgreSql, Microsoft.Playwright).

Your test project additionally needs the usual xUnit v2 runner packages (`Microsoft.NET.Test.Sdk`, `xunit.runner.visualstudio`) and a reference to the web project.

### Prerequisites

- **Docker** must be running if you use a container (app in container, or `UseSqlServerContainer`/`UsePostgresContainer`).
- **Playwright browsers** must be installed if you set `Playwright`. After building the test project, run `pwsh bin/Debug/net11.0/playwright.ps1 install` (plus `install-deps` on Linux build agents).
- The web app's `Program` class must be visible to the test project. With top-level statements, add `public partial class Program;` to `Program.cs`.

## Usage

### 1. Describe the dependencies

```csharp
using Adliance.AspNetCore.Buddy.Testing.Shared;
using Adliance.AspNetCore.Buddy.Testing.Shared.Database;
using Adliance.AspNetCore.Buddy.Testing.Shared.InProcess;
using DotNet.Testcontainers.Builders;

public class InProcessOptionsSqlServer : BuddyFixtureOptions<Program>
{
    public InProcessOptionsSqlServer()
    {
        InProcess = new InProcessOptions<Program>
        {
            ContentRoot = CommonDirectoryPath.GetProjectDirectory().DirectoryPath,
            DbConnectionStringConfigurationKey = "DatabaseConnectionString"
        };

        Database = new DatabaseOptions
        {
            Type = DatabaseType.UseSqlServerContainer
        };
    }
}
```

To run the app in a container (built from its Dockerfile) with a browser instead:

```csharp
using Adliance.AspNetCore.Buddy.Testing.Shared.Containers;
using Adliance.AspNetCore.Buddy.Testing.Shared.Playwright;

public class InContainerOptions : BuddyFixtureOptions<Program>
{
    public InContainerOptions()
    {
        InContainer.Add(new ContainerOptions
        {
            DockerFileDirectory = CommonDirectoryPath.GetSolutionDirectory().DirectoryPath,
            DockerFileName = "MyApp.dockerfile",
            DbConnectionStringConfigurationKey = "DatabaseConnectionString"
        });

        Playwright = new PlaywrightOptions();

        Database = new DatabaseOptions { Type = DatabaseType.UsePostgresContainer };
    }
}
```

### 2. (Optional) derive a fixture to add your own setup

```csharp
using Adliance.AspNetCore.Buddy.Testing;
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
using Adliance.AspNetCore.Buddy.Testing.Shared.Extensions;
using Xunit;

public class DatabaseTest(WithDatabaseFixture<InContainerOptions> fixture)
    : IClassFixture<WithDatabaseFixture<InContainerOptions>>
{
    [Fact]
    public async Task Can_Get_Database()
    {
        await fixture.Db.Table.AddAsync(new TableRow { Name = "Row 1" });
        await fixture.Db.SaveChangesAsync();

        var response = await fixture.Client.GetAsync("/Home/Database");
        response.EnsureSuccessStatusCode();
        Assert.Contains("There are 1 rows in the database.", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Can_Make_Screenshot()
    {
        if (fixture.Options.Playwright == null) return; // xUnit v2 has no Assert.Skip

        await fixture.Page.Navigate(fixture.Client, "/Home/Database");
        await fixture.Page.Screenshot("database"); // ./screenshots/database.png
        Assert.Contains("rows in the database", await fixture.Page.ContentAsync());
    }
}
```

`fixture.Client` is the `HttpClient` of the in-process app, or of the first container if there is no in-process app. `fixture.Page` is a Playwright page that is created on first access and then shared. `fixture.Database`, `fixture.InContainers`, `fixture.InProcess` and `fixture.Playwright` give access to the underlying resources.

The sample project disables parallelization, because tests of a fixture share the database and the browser page:

```csharp
[assembly: CollectionBehavior(DisableTestParallelization = true)]
```

More examples: https://github.com/adliance/Buddy/tree/master/test/Adliance.AspNetCore.Buddy.Testing.Test

## API overview

- `Adliance.AspNetCore.Buddy.Testing.BuddyFixture<TOptions, TEntryPoint>`: the xUnit v2 fixture (`IAsyncLifetime` with `Task` methods). It derives from `Adliance.AspNetCore.Buddy.Testing.Shared.BuddyFixtureBase<TOptions, TEntryPoint>`.
- Options, results and helpers (`BuddyFixtureOptions`, `InProcessOptions`, `ContainerOptions`, `DatabaseOptions`, `PlaywrightOptions`, `PageExtensions`, ...) are documented in the Testing.Shared README.

## Notes

- Up to version 8.0.0.x, all types lived in this package under `Adliance.AspNetCore.Buddy.Testing.*`. Since 8.1.0 they are in Testing.Shared under `Adliance.AspNetCore.Buddy.Testing.Shared.*`, and only `BuddyFixture` remains in `Adliance.AspNetCore.Buddy.Testing`. See the CHANGELOG.
- xUnit creates one class fixture per test class, so each test class starts its own containers. Fixture initialization is serialized process-wide.
- The fixture doesn't create the database `db` that the connection strings point to. The app (e.g. EF Core `MigrateAsync()` on startup) or your fixture must create it.
- A Playwright browser can't reach the in-memory TestServer. For UI tests against the in-process app, set `InProcessOptions.UseKestrel = true`, or run the app in a container.
