# Changelog

All notable changes to **Adliance.Buddy.DateTime** are documented in this file, newest first.

Versions are `<major>.<minor>.<patch>.<build>`; the build number is assigned by CI on every release, so one
section covers a range of builds. Versions and dates are taken from nuget.org.

## 8.2.0.x (8.2.0.1 – 8.2.0.7, 2025-12-12 – 2026-12-02)

Target framework: net8.0 (8.2.0.1 – 8.2.0.6), netstandard2.0 (from 8.2.0.7)

### Changed
- Retargeted from `net8.0` to `netstandard2.0` for broader compatibility (e.g. .NET Framework). The API is unchanged and
  projects on .NET 8 or later keep working without changes. (8.2.0.7, 2026-12-02)

### Dependencies
- Regular dependency updates (NodaTime 3.2.3 – 3.3.7).

## 8.0.0.x (8.0.0.2 – 8.0.0.14, 2024-03-15 – 2025-06-03)

Target framework: net8.0

### Breaking
- Requires .NET 8 (previously `netstandard2.0`). (8.0.0.2, 2024-03-15)

### Dependencies
- Regular dependency updates (NodaTime 3.1.11 – 3.2.2).

## 7.0.0.x (7.0.0.2 – 7.0.0.12, 2023-01-03 – 2023-11-23)

Target framework: netstandard2.0

### Breaking
- The date/time extensions moved out of `Adliance.AspNetCore.Buddy` into this standalone package, which does not depend on
  ASP.NET Core. Their namespace changed from `Adliance.AspNetCore.Buddy.Extensions` to `Adliance.Buddy.DateTime`.
  (7.0.0.2, 2023-01-03)

### Added
- Initial release: `UtcToCet`, `CetToUtc`, `FormatDate`, `FormatDateTime`, `FormatUtcAsCetDate` and
  `FormatUtcAsCetDateTime` extension methods for `DateTime` and `DateTime?`, based on NodaTime. (7.0.0.2, 2023-01-03)

### Dependencies
- Regular dependency updates (NodaTime 3.1.6 – 3.1.9).
