# Changelog

All notable changes to **Adliance.AspNetCore.Buddy.Testing.v3** are documented in this file, newest first.

Versions are `<major>.<minor>.<patch>.<build>`; the build number is assigned by CI on every release, so one
section covers a range of builds. Versions and dates are taken from nuget.org.

Almost all functionality lives in the dependency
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
- Built against xunit.v3.extensibility.core 4.x (was 3.x), so use xunit.v3 4.x in your test project. (10.0.0.8, 2026-08-24)
- From Testing.Shared: `ContainerOptions.Clone` was removed, and container `HttpClient`s now time out after 10 seconds (`ContainerOptions.ClientTimeout`). (10.0.0.2, 2026-03-25)
- From Testing.Shared: `DatabaseResult.Container` was renamed to `MsSqlContainer`, and `DatabaseOptions.DockerImage` was replaced by `DefaultSqlServerDockerImage` (now `mcr.microsoft.com/mssql/server:2022-latest`) and `DefaultPostgresDockerImage`. Apps also get the configuration key `DatabaseType`. (10.0.0.10, 2026-08-27)

### Added
- From Testing.Shared: `InProcessOptions.UseKestrel` for Playwright tests against the in-process app. (10.0.0.1, 2026-03-20)
- From Testing.Shared: `ContainerOptions.Image` and `ContainerOptions.ConfigureContainer` for prebuilt images such as mock APIs. (10.0.0.2, 2026-03-25)
- From Testing.Shared: PostgreSQL databases (`DatabaseType.UsePostgresContainer`, `DatabaseType.UsePostgresLocal`). (10.0.0.10, 2026-08-27)

### Dependencies
- xunit.v3.extensibility.core 3.2.2 → 4.0.3.

## 8.2.0.x (8.2.0.1 – 8.2.0.5, 2025-12-08 – 2026-01-13)

Target framework: net8.0

### Changed
- From Testing.Shared: `PageExtensions.Navigate` returns `Task<IResponse?>` and accepts `waitUntil`, which requires a recompile. (8.2.0.5, 2026-01-13)
- From Testing.Shared: `DatabaseOptions.DockerImage` was added. (8.2.0.4, 2025-12-22)

### Dependencies
- xunit.v3.extensibility.core 3.2.1. (8.2.0.2)

## 8.1.0.x (8.1.0.3 – 8.1.0.6, 2025-11-01 – 2025-11-05)

Target framework: net8.0

### Added
- Initial release: `Adliance.AspNetCore.Buddy.Testing.v3.BuddyFixture<TOptions, TEntryPoint>` for xUnit v3. It implements xUnit v3's `IAsyncLifetime` (`ValueTask InitializeAsync()`/`DisposeAsync()`) on top of `BuddyFixtureBase` from Testing.Shared and offers the same features as the xUnit v2 package. Testing.Shared was first published as 8.1.0.4, so use 8.1.0.4 or later. (8.1.0.3, 2025-11-01)

### Changed
- From Testing.Shared: `PlaywrightHelper.SetupPage` and the `PlaywrightResult` constructor require `PlaywrightOptions`, and `PlaywrightOptions.Timeout` was added. (8.1.0.5, 2025-11-05)

### Dependencies
- xunit.v3.extensibility.core 3.1.0.
