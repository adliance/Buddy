# Changelog

All notable changes to **Adliance.AspNetCore.Buddy.Highcharts** are documented in this file, newest first.

Versions are `<major>.<minor>.<patch>.<build>`; the build number is assigned by CI on every release, so one
section covers a range of builds. Versions and dates are taken from nuget.org.

## Unreleased

### Added
- XML documentation for all public types and members, mapping each chart class and property to its Highcharts option path.
- `README.md` and `CHANGELOG.md` are shipped in the package.

## 8.2.0.x (8.2.0.1 – 8.2.0.2, 2025-12-12 – 2026-11-26)

Target framework: net8.0

### Dependencies
- Newtonsoft.Json 13.0.4 (8.2.0.1, 2025-12-12). Build tooling and code style updates only; no API changes.

## 8.0.0.x (8.0.0.1 – 8.0.0.11, 2024-05-10 – 2025-06-03)

Target framework: net8.0

### Breaking
- Requires .NET 8 (previously .NET 6). (8.0.0.1, 2024-05-10)
- All `AddHighchartsServer(...)` overloads now extend and return `Microsoft.Extensions.DependencyInjection.IServiceCollection` instead of
  `IBuddyServiceCollection`. Call `services.AddHighchartsServer(...)` directly instead of on the Buddy builder. (8.0.0.1, 2024-05-10)
- The package no longer depends on `Adliance.AspNetCore.Buddy.Abstractions`. (8.0.0.1, 2024-05-10)

### Added
- `Label.Align` (serialized as `align`) for annotation, axis and plot band labels. (8.0.0.1, 2024-05-10)

### Changed
- `AddHighchartsServer(IConfigurationSection)` throws `ArgumentNullException` with parameter name `Highchart Configuration` when the
  section is missing or empty (previously an `ArgumentNullException` for `implementationInstance` was thrown by the DI container). (8.0.0.1, 2024-05-10)

### Dependencies
- Newtonsoft.Json 13.0.3 (8.0.0.1). Later 8.0.0.x builds only contain build tooling and code style updates.

## 6.0.x (6.0.1 – 6.0.16, 2022-06-08 – 2022-11-16)

Target frameworks: netstandard2.1 (6.0.1 – 6.0.3), net6.0 (from 6.0.4)

### Breaking
- Requires .NET 6 and references the `Microsoft.AspNetCore.App` shared framework instead of individual `Microsoft.Extensions.*` packages. (6.0.4, 2022-06-20)
- Removed `IHighchartsServerConfiguration` and `DefaultHighchartsServerConfiguration` (property `ServerUrl`). `AddHighchartsServer` now takes an
  `IHighchartsServerSettings`, and the configuration overload binds `HighchartsServerDefaultSettings`, so the configuration key changed from
  `ServerUrl` to `HighchartsServerUrl`. (6.0.7, 2022-07-10)
- Default `HighchartsServerDefaultSettings.HighchartsServerUrl` changed from `https://adliance-highcharts-server.azurewebsites.net` to
  `https://highcharts.adliance.dev`. (6.0.7, 2022-07-10)

### Fixed
- `AddHighchartsServer(...)` now registers the settings as `IHighchartsServerSettings`, which `HighchartsServer` actually requires; previously
  `HighchartsServer` could not be resolved after using the settings/configuration overloads. (6.0.7, 2022-07-10)

### Changed
- `HighchartsServerHealthCheck` loads the annotations module from cdnjs (Highcharts 8.1.0) instead of `code.highcharts.com`. (6.0.7, 2022-07-10)

### Dependencies
- Microsoft.Extensions.* 6.0, Newtonsoft.Json 13.0.1, Adliance.AspNetCore.Buddy.Abstractions 6.0.x.

## 5.x (5.1.1 – 5.4.13, 2020-12-01 – 2022-05-30)

Target frameworks: netstandard2.0 (5.1.1), netstandard2.1 (from 5.1.2)

### Added
- Initial release in the Buddy repository: chart option classes (`Chart`, `Options`, `Axis`, `Series`, `DataPoint`, `Annotation`, `Label`, ...),
  `ChartExtensions.ToJson`, `HighchartsServer` export server client, `IHighchartsServerSettings` and `HighchartsServerHealthCheck`,
  in namespace `Adliance.AspNetCore.Buddy.Highcharts`. (5.1.1, 2020-12-01)
- `AddHighchartsServer(...)` extensions on `IBuddyServiceCollection` and `AddPdfCheck()` on `IHealthChecksBuilder`. (5.1.2, 2020-12-01)

### Dependencies
- Regular dependency updates (Microsoft.Extensions.* 3.1.x, Newtonsoft.Json 12.0.x/13.0.x, Adliance.AspNetCore.Buddy.Abstractions 5.x).
