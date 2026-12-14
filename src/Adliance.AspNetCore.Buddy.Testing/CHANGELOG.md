# Changelog

All notable changes to **Adliance.AspNetCore.Buddy.Testing** are documented in this file, newest first.

Versions are `<major>.<minor>.<patch>.<build>`; the build number is assigned by CI on every release, so one
section covers a range of builds. Versions and dates are taken from nuget.org.

Since 8.1.0 almost all functionality lives in the dependency
[Adliance.AspNetCore.Buddy.Testing.Shared](https://www.nuget.org/packages/Adliance.AspNetCore.Buddy.Testing.Shared/), which is
released together with this package. The most important changes are repeated here. The details are in its changelog:
https://github.com/adliance/Buddy/blob/master/src/Adliance.AspNetCore.Buddy.Testing.Shared/CHANGELOG.md

## Unreleased

### Added
- The package now ships a README, this changelog and complete XML documentation.

## 11.0.0.x (11.0.0.2, 2026-12-02)

Target framework: net11.0

### Breaking
- Requires .NET 11. (11.0.0.2, 2026-12-02)

## 10.0.0.x (10.0.0.1 – 10.0.0.13, 2026-03-20 – 2026-11-26)

Target framework: net10.0

### Breaking
- Requires .NET 10. (10.0.0.1, 2026-03-20)
- From Testing.Shared: `ContainerOptions.Clone` was removed, and container `HttpClient`s now time out after 10 seconds (`ContainerOptions.ClientTimeout`). (10.0.0.2, 2026-03-25)
- From Testing.Shared: `DatabaseResult.Container` was renamed to `MsSqlContainer`, and `DatabaseOptions.DockerImage` was replaced by `DefaultSqlServerDockerImage` (now `mcr.microsoft.com/mssql/server:2022-latest`) and `DefaultPostgresDockerImage`. Apps also get the configuration key `DatabaseType`. (10.0.0.10, 2026-08-27)

### Added
- From Testing.Shared: `InProcessOptions.UseKestrel` for Playwright tests against the in-process app. (10.0.0.1, 2026-03-20)
- From Testing.Shared: `ContainerOptions.Image` and `ContainerOptions.ConfigureContainer` for prebuilt images such as mock APIs. (10.0.0.2, 2026-03-25)
- From Testing.Shared: PostgreSQL databases (`DatabaseType.UsePostgresContainer`, `DatabaseType.UsePostgresLocal`). (10.0.0.10, 2026-08-27)

## 8.2.0.x (8.2.0.1 – 8.2.0.5, 2025-12-08 – 2026-01-13)

Target framework: net8.0

### Changed
- From Testing.Shared: `PageExtensions.Navigate` returns `Task<IResponse?>` and accepts `waitUntil`, which requires a recompile. (8.2.0.5, 2026-01-13)
- From Testing.Shared: `DatabaseOptions.DockerImage` was added. (8.2.0.4, 2025-12-22)

### Dependencies
- The package no longer declares its own references to ASP.NET Core testing, Testcontainers and Playwright. It gets them through Testing.Shared. (8.2.0.2)

## 8.1.0.x (8.1.0.3 – 8.1.0.6, 2025-11-01 – 2025-11-05)

Target framework: net8.0

### Breaking
- The library was split into three packages: Adliance.AspNetCore.Buddy.Testing.Shared (all options, helpers and the fixture logic in `BuddyFixtureBase`), this package (the xUnit v2 `BuddyFixture`), and the new Adliance.AspNetCore.Buddy.Testing.v3 (xUnit v3). Only `BuddyFixture<TOptions, TEntryPoint>` remains in the namespace `Adliance.AspNetCore.Buddy.Testing`. All other types moved to `Adliance.AspNetCore.Buddy.Testing.Shared.*`, so update your `using`s (e.g. `Adliance.AspNetCore.Buddy.Testing.Containers` becomes `Adliance.AspNetCore.Buddy.Testing.Shared.Containers`). (8.1.0.3, 2025-11-01)
- Testing.Shared was first published as 8.1.0.4. Use 8.1.0.4 or later. (8.1.0.4, 2025-11-01)
- The in-process app runs in the hosting environment `Test` instead of `Development` (`InProcessOptions.Environment`). (8.1.0.4, 2025-11-01)
- `PlaywrightHelper.SetupPage` and the `PlaywrightResult` constructor now require `PlaywrightOptions`. (8.1.0.5, 2025-11-05)
- Microsoft.NET.Test.Sdk is no longer referenced, so add it to your test project yourself. (8.1.0.5, 2025-11-05)

### Added
- `PageExtensions.Screenshot` returns the PNG bytes. (8.1.0.4, 2025-11-01)
- `PlaywrightOptions.Timeout` (milliseconds, default 30000). (8.1.0.5, 2025-11-05)

## 8.0.0.x (8.0.0.7 – 8.0.0.53, 2024-12-18 – 2025-06-23)

Target framework: net8.0

### Breaking
- Major redesign of the options. `IFixtureOptions`/`DefaultFixtureOptions` (`WebApp`, `Db`, `Playwright` enums and flat properties) and `WebContainerHelper`/`WebContainerOptions` were replaced by `BuddyFixtureOptions<TEntryPoint>` with `InProcess`, `InContainer` (a list, so multiple containers are supported), `Database` and `Playwright` sub-options, plus `*Helper` and `*Result` classes per area. The fixture now exposes `Database`, `InContainers`, `InProcess` and `Playwright` instead of `Factory`, `DbContainer`, `WebContainer`, `Browser` and the connection-string properties. `PlaywrightType` and `BuddyEnvironment` were added. (8.0.0.34, 2025-02-16)
- `DefaultFixtureOptions.DockerFileDirectory` defaults to `./` instead of the solution directory. (8.0.0.26, 2025-02-01)
- `BuddyFixture` members became public, and the constructor that took a `WebApplicationFactory` was removed. (8.0.0.18, 2025-01-27)
- `Options` is typed as `TOptions`, and `DbConnectionStringConfigurationKey` defaults to empty (no connection string passed) instead of `DatabaseConnectionString`. (8.0.0.9, 2024-12-26)

### Added
- `ContainerOptions.UseLocalAppInstead` to test against an already running app, and the `AfterDatabaseInit` hook. (8.0.0.34, 2025-02-16)
- Local SQL Server instead of a container (`LocalDbConnectionString`). (8.0.0.32, 2025-02-04)
- `BeforeDispose`/`AfterDispose` hooks. (8.0.0.26, 2025-02-01)
- Container network aliases, reusable container helpers, and methods to reset the Playwright browser and page. (8.0.0.21, 2025-01-31)
- Configurable wait strategies for the database and web app containers. (8.0.0.15, 2025-01-23)
- `BeforeInit`/`AfterInit` hooks. (8.0.0.9, 2024-12-26)
- Initial release: the `BuddyFixture` xUnit fixture hosts the app in-process or in a container built from its Dockerfile, with a SQL Server container and Playwright. (8.0.0.7, 2024-12-18)

### Fixed
- Multiple containers, and containers listening on a port other than 80. (8.0.0.40, 2025-03-04)
- No longer reuses Docker networks between runs. (8.0.0.39, 2025-02-17)

### Dependencies
- Regular dependency updates (Microsoft.AspNetCore.Mvc.Testing 8.0.x, Testcontainers.MsSql 4.1 – 4.6, Microsoft.Playwright 1.49 – 1.52, xunit 2.9.x). The Entity Framework Core dependency was removed in 8.0.0.9.
