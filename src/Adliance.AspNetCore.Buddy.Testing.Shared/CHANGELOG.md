# Changelog

All notable changes to **Adliance.AspNetCore.Buddy.Testing.Shared** are documented in this file, newest first.

Versions are `<major>.<minor>.<patch>.<build>`; the build number is assigned by CI on every release, so one
section covers a range of builds. Versions and dates are taken from nuget.org.

This package was split off from [Adliance.AspNetCore.Buddy.Testing](https://www.nuget.org/packages/Adliance.AspNetCore.Buddy.Testing/)
in 8.1.0. For the history before that, see the changelog of that package.

## Unreleased

### Added
- The package now ships a README, this changelog and complete XML documentation for all public types and members.

## 11.0.0.x (11.0.0.1 – 11.0.0.2, 2026-12-02)

Target framework: net11.0

### Breaking
- Requires .NET 11. (11.0.0.1, 2026-12-02)

### Dependencies
- Microsoft.AspNetCore.Mvc.Testing 11.0.0, Npgsql.EntityFrameworkCore.PostgreSQL 11.0.0, Microsoft.Playwright 1.65.2.

## 10.0.0.x (10.0.0.1 – 10.0.0.13, 2026-03-20 – 2026-11-26)

Target framework: net10.0

### Breaking
- Requires .NET 10. (10.0.0.1, 2026-03-20)
- `ContainerOptions.Clone(string, ContainerOptions)` was removed. (10.0.0.2, 2026-03-25)
- The `HttpClient` of a container (`ContainerResult.Client`) now times out after `ContainerOptions.ClientTimeout`, default 10 seconds. Previously it used the `HttpClient` default of 100 seconds. (10.0.0.2, 2026-03-25)
- `DatabaseResult.Container` was renamed to `DatabaseResult.MsSqlContainer`. (10.0.0.10, 2026-08-27)
- `DatabaseOptions.DockerImage` was removed. Use `DatabaseOptions.DefaultSqlServerDockerImage` (default `mcr.microsoft.com/mssql/server:2022-latest`, previously `mcr.microsoft.com/mssql/server:2022-CU24-ubuntu-22.04`) or `DatabaseOptions.DefaultPostgresDockerImage` (default `docker.io/library/postgres:18-alpine`). (10.0.0.10, 2026-08-27)
- If a database is configured, the fixture now also adds the configuration key `DatabaseType` (the `DatabaseType` enum name) to the configuration of every container and of the in-process app. Existing keys are not overwritten. (10.0.0.10, 2026-08-27)

### Added
- `InProcessOptions.UseKestrel`: runs the in-process app on a real Kestrel server so a Playwright browser can reach it. (10.0.0.1, 2026-03-20)
- `ContainerOptions.Image`: runs a prebuilt image instead of building one from the Dockerfile. (10.0.0.2, 2026-03-25)
- `ContainerOptions.ConfigureContainer`: customizes the Testcontainers `ContainerBuilder` before the container starts. (10.0.0.2, 2026-03-25)
- `ContainerOptions.ClientTimeout`. (10.0.0.2, 2026-03-25)
- PostgreSQL support: `DatabaseType.UsePostgresContainer`, `DatabaseType.UsePostgresLocal` and `DatabaseResult.PostgresContainer`. (10.0.0.10, 2026-08-27)

### Changed
- `ContainerOptions.WaitStrategy` now waits for the configured `ContainerOptions.Port` by default, and setting it to `null` restores that default. Previously it always waited for port 80. (10.0.0.2, 2026-03-25)
- `DatabaseOptions.DbWaitStrategy` now defaults to `null`. The database port (1433/5432) is still awaited when it is `null`. (10.0.0.10, 2026-08-27)
- The default SQL Server image changed from `2022-CU14-ubuntu-22.04` to `2022-CU24-ubuntu-22.04`. (10.0.0.1, 2026-03-20)

### Dependencies
- Added Testcontainers.PostgreSql and Npgsql.EntityFrameworkCore.PostgreSQL. (10.0.0.10)
- Dropped the explicit references to Microsoft.Extensions.DependencyInjection.Abstractions and System.Text.Json. (10.0.0.1)
- Regular dependency updates (Microsoft.AspNetCore.Mvc.Testing 10.0.x, Testcontainers 4.11 – 4.17, Microsoft.Playwright 1.58 – 1.65).

## 8.2.0.x (8.2.0.1 – 8.2.0.6, 2025-12-08 – 2026-03-20)

Target framework: net8.0 (8.2.0.6: net10.0)

### Breaking
- 8.2.0.6 was built from the same sources as 10.0.0.1 and already targets net10.0. Stay on 8.2.0.5 for .NET 8. (8.2.0.6, 2026-03-20)
- `PageExtensions.Navigate` now returns `Task<IResponse?>` (was `Task`) and has a new optional parameter `waitUntil` (default `WaitUntilState.Load`). This is source compatible, but code compiled against older versions must be recompiled. (8.2.0.5, 2026-01-13)

### Added
- `DatabaseOptions.DockerImage` to choose the SQL Server image (default `mcr.microsoft.com/mssql/server:2022-CU14-ubuntu-22.04`). (8.2.0.4, 2025-12-22)

### Changed
- The default `ContainerOptions.WaitStrategy` and `DatabaseOptions.DbWaitStrategy` now wait until the port is available *inside* the container (`UntilInternalTcpPortIsAvailable`), not on the host. (8.2.0.2, 2025-12-12)

### Dependencies
- Microsoft.AspNetCore.Mvc.Testing 8.0.22, Testcontainers.MsSql 4.9.0, Microsoft.Playwright 1.57.0, Newtonsoft.Json 13.0.4.

## 8.1.0.x (8.1.0.4 – 8.1.0.6, 2025-11-01 – 2025-11-05)

Target framework: net8.0

First release as a separate package. It contains everything that was previously in Adliance.AspNetCore.Buddy.Testing 8.0.0.x except the xUnit-specific `BuddyFixture`, so it can be shared between the xUnit v2 package (Adliance.AspNetCore.Buddy.Testing) and the xUnit v3 package (Adliance.AspNetCore.Buddy.Testing.v3).

### Breaking
- All namespaces changed from `Adliance.AspNetCore.Buddy.Testing.*` to `Adliance.AspNetCore.Buddy.Testing.Shared.*` (`BuddyFixtureOptions`, `BuddyEnvironment`, `InMemoryLogger`, `Containers`, `Database`, `InProcess`, `Playwright`, `Extensions`). The fixture logic moved to the new base class `BuddyFixtureBase<TOptions, TEntryPoint>`. (8.1.0.4, 2025-11-01)
- The in-process app now runs in the hosting environment `Test` (`InProcessOptions.Environment`) instead of the `WebApplicationFactory` default `Development`. `appsettings.Development.json` is no longer loaded and `appsettings.Test.json` is. (8.1.0.4, 2025-11-01)
- `PlaywrightHelper.SetupPage` now takes a second parameter, `PlaywrightOptions`, and `PlaywrightResult` now requires `PlaywrightOptions` in its constructor. (8.1.0.5, 2025-11-05)
- `PageExtensions.Screenshot` now returns `Task<byte[]>` with the PNG bytes (was `Task`). Recompile required. (8.1.0.4, 2025-11-01)

### Added
- `InProcessOptions.Environment` (default `Test`). (8.1.0.4, 2025-11-01)
- `PlaywrightOptions.Timeout`: default action and navigation timeout of the page in milliseconds (default 30000). (8.1.0.5, 2025-11-05)

### Dependencies
- No longer references Microsoft.NET.Test.Sdk and is not marked as a test project. (8.1.0.5)
