# Changelog

All notable changes to **Adliance.AspNetCore.Buddy** are documented in this file, newest first.

Versions are `<major>.<minor>.<patch>.<build>`; the build number is assigned by CI on every release, so one
section covers a range of builds. Versions and dates are taken from nuget.org.

## Unreleased

### Added
- The package now ships a README, this CHANGELOG and complete XML documentation for all public types and members.

## 8.2.0.x (8.2.0.1 – 8.2.0.13, 2025-12-12 – 2026-12-02)

Target framework: net8.0

### Dependencies
- No functional changes. Code formatting (`dotnet format`) and regular dependency updates only.

## 8.0.0.x (8.0.0.2 – 8.0.0.12, 2024-03-15 – 2025-11-05)

Target framework: net8.0

### Breaking
- Requires .NET 8 (`net8.0`). (8.0.0.2, 2024-03-15)
- The constructors of `ApiKeyAuthenticationHandler` and `BasicAuthenticationHandler` no longer take an `ISystemClock`,
  following the ASP.NET Core 8 `AuthenticationHandler<T>` base class. This only affects code that subclasses or
  instantiates the handlers directly. (8.0.0.2, 2024-03-15)

### Added
- `CultureSwitcher`: an `IDisposable` that temporarily sets `CultureInfo.CurrentCulture`/`CurrentUICulture`. (8.0.0.4, 2024-05-28)

### Dependencies
- Package metadata: MIT license expression and repository URL. (8.0.0.3, 2024-04-11)

## 7.0.0.x (7.0.0.1 – 7.0.0.14, 2022-11-27 – 2023-11-20)

Target framework: net7.0

### Breaking
- Requires .NET 7 (`net7.0`). (7.0.0.1, 2022-11-27)
- `DateTimeExtensions` was removed again and moved to the new package `Adliance.Buddy.DateTime`. The NodaTime dependency
  was removed as well. (7.0.0.5, 2023-01-03)
- The `Crypto` class (`Hash`, `HashWithoutSalt`, `RandomString`) was removed and moved to the new package `Adliance.Buddy.Crypto`.
  (7.0.0.8, 2023-10-23)

### Added
- `DateTimeExtensions` (`UtcToCet`, `CetToUtc`, `FormatDate`, `FormatUtcAsCetDate`, ...) with a dependency on NodaTime.
  (7.0.0.3, 2022-12-18)

## 6.0.x (6.0.1 – 6.0.16, 2022-06-08 – 2022-11-16)

Target framework: net6.0 (6.0.1 – 6.0.2: netcoreapp3.1)

### Breaking
- Requires .NET 6 (`net6.0`). (6.0.3, 2022-06-08)
- `CookieExtensions` methods are now real extension methods (`Request.Cookies.Get(...)`, `Response.Cookies.Set(...)`).
  Cookies written by `Set` are now `Secure`, `HttpOnly`, `SameSite=Strict` and `IsEssential`. (6.0.10, 2022-07-25)

### Added
- `EnumExtensions.GetDisplayName()`: returns the `[Display(Name = ...)]` of an enum value. (6.0.1, 2022-06-08)
- `CookieExtensions.Get(..., int defaultValue)` and `Set(..., int value[, TimeSpan expiration])` overloads. (6.0.10, 2022-07-25)

### Fixed
- `BasicAuthenticationHandler` no longer fails on a `null` `BasicAuthenticationUser.Id`/`Name`; empty claims are emitted instead.
  (6.0.3, 2022-06-08)

## 5.4.x (5.4.1 – 5.4.13, 2021-06-05 – 2022-05-30)

Target framework: netcoreapp3.1

- Dependency updates only.

## 5.3.x (5.3.1 – 5.3.2, 2021-04-02)

Target framework: netcoreapp3.1

- Dependency updates only.

## 5.2.x (5.2.1 – 5.2.2, 2021-01-14 – 2021-03-03)

Target framework: netcoreapp3.1

### Breaking
- `IApiKeyAuthenticationService` was reworked. `IsValidApiKey`, `GetUserName` and `GetRoles` were replaced by a single
  `ValidateKey(string? apiKey)` that returns an `ApiKeyAuthenticationServiceResult` (`IsValid`, `UserName`, `Roles`, `Claims`).
  (5.2.1, 2021-01-14)

### Added
- Additional claims can be returned via `ApiKeyAuthenticationServiceResult.Claims`. (5.2.1, 2021-01-14)

## 5.1.x (5.1.1 – 5.1.2, 2020-12-01)

Target framework: netcoreapp3.1

- Dependency updates only.

## 5.0.x (5.0.2 – 5.0.7, 2020-11-19)

Target framework: netcoreapp3.1

- Dependency updates only.

## 4.0.x (4.0.1 – 4.0.10, 2020-09-13 – 2020-09-21)

Target framework: netcoreapp3.1

- First version built from this repository. It contains the API key and Basic authentication handlers, `Crypto`,
  `CookieExtensions`, `UriHelperExtensions` and `ViewExtensions`. (4.0.1, 2020-09-13)

## Earlier versions (0.0.1 – 3.2.6, 2018-02-22 – 2020-05-17)

Target frameworks: netstandard2.0 (0.0.x – 0.1.x), netstandard2.1 (3.0.x – 3.1.x), netcoreapp3.1 (3.2.x)

No detailed history available.
