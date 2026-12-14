# Changelog

All notable changes to **Adliance.AspNetCore.Buddy.Storage** are documented in this file, newest first.

Versions are `<major>.<minor>.<patch>.<build>`; the build number is assigned by CI on every release, so one
section covers a range of builds. Versions and dates are taken from nuget.org.

## 10.0.0.x (10.0.0.2 – 10.0.0.21, 2026-03-12 – 2026-11-26)

Target framework: net10.0

### Breaking
- Requires .NET 10. (10.0.0.2, 2026-03-12)
- Configuration key and `IStorageConfiguration` property `AzureStorageManagedIdentityClientId` renamed to
  `UseManagedIdentityClientId`. Update your appsettings, otherwise the system-assigned managed identity is used. (10.0.0.13, 2026-07-30)
- `IStorageConfiguration` has a new member `UseDefaultAzureCredential`; custom implementations must add it. (10.0.0.13, 2026-07-30)
- `IStorage`: the members an implementation must provide are now the overloads taking `string[] path` and a
  `CancellationToken`. The previous `params string[] path` overloads are now default interface methods that forward to them.
  Custom `IStorage` implementations must implement the new overloads. (10.0.0.19, 2026-10-27)

### Added
- `IStorage` overloads that take an `IStorageFile` (from `List`) instead of a path for `Save`, `Load`, `Exists`, `Delete`,
  `GetUpdatedUtc`, `GetCreatedUtc` and `GetDownloadUrl`. (10.0.0.2, 2026-03-12)
- `UseDefaultAzureCredential` option: authenticate against `AzureStorageUrl` with `DefaultAzureCredential` (e.g. Visual Studio or
  Azure CLI sign-in), useful for local development. (10.0.0.13, 2026-07-30)
- `CancellationToken` overloads for all `IStorage` operations and for `AzureStorage.GetContainerClient`/`GetBlobClient`;
  `StorageHealthCheck` now passes its token through. (10.0.0.19, 2026-10-27)

### Dependencies
- No longer references `Microsoft.Extensions.DependencyInjection.Abstractions` and `System.Text.Json` explicitly (they come
  with the shared framework). (10.0.0.2, 2026-03-12)
- Regular dependency updates (Azure.Storage.Blobs 12.27 – 12.30.2, Azure.Identity 1.19 – 1.21,
  Azure.Extensions.AspNetCore.DataProtection.Blobs 1.5.x, Adliance.AspNetCore.Buddy.Abstractions 8.2.0.11 – 8.2.0.20).

## 8.2.0.x (8.2.0.1 – 8.2.0.4, 2025-12-12 – 2025-12-18)

Target framework: net8.0

### Breaking
- `IStorageConfiguration` has a new member `IgnoreCertificateErrors`; custom implementations must add it. (8.2.0.4, 2025-12-18)

### Added
- `IgnoreCertificateErrors` option to disable TLS certificate validation for Azure Blob Storage, for test storage with
  self-signed certificates. (8.2.0.4, 2025-12-18)

### Dependencies
- Regular dependency updates (Adliance.AspNetCore.Buddy.Abstractions 8.2.0.x, Azure.Storage.Blobs 12.26.0, Azure.Identity 1.17.1).

## 8.0.0.x (8.0.0.2 – 8.0.0.36, 2024-03-15 – 2025-11-05)

Target framework: net8.0

### Breaking
- Requires .NET 8. (8.0.0.2, 2024-03-15)
- `AddStorage(IConfigurationSection)` throws an `ArgumentNullException` if the section is missing or empty. (8.0.0.2, 2024-03-15)
- `IStorage` moved from the `Adliance.AspNetCore.Buddy.Abstractions` package and namespace into this package, namespace
  `Adliance.AspNetCore.Buddy.Storage`. (8.0.0.19, 2025-05-30)
- `AzureStorage` moved to namespace `Adliance.AspNetCore.Buddy.Storage.Azure`, `LocalStorage` to
  `Adliance.AspNetCore.Buddy.Storage.Local`. (8.0.0.19, 2025-05-30)
- `IStorageConfiguration`: `LocalStorageBasePath`, `AzureStorageConnectionString` and `DataProtectionContainer` are now
  nullable, and the new members `AzureStorageUrl` and `AzureStorageManagedIdentityClientId` must be implemented by custom
  configurations. (8.0.0.19, 2025-05-30)
- New `IStorage` members that custom implementations must provide: `List` (8.0.0.19, 2025-05-30), `GetUpdatedUtc` and
  `GetCreatedUtc` (8.0.0.31, 2025-07-23), `ListContainers` (8.0.0.35, 2025-11-03).

### Added
- Authentication via Microsoft Entra ID managed identities: set `AzureStorageUrl` instead of a connection string, optionally
  with `AzureStorageManagedIdentityClientId` for a user-assigned identity. (8.0.0.19, 2025-05-30)
- `IStorage.List(container)` returning `IStorageFile` metadata (`Path`, `UpdatedUtc`, `CreatedUtc`, `SizeBytes`), with
  `AzureStorageFile` and `LocalStorageFile`. (8.0.0.19, 2025-05-30)
- `AddAzureStorage(...)` and `AddLocalStorage(...)` to register a specific backend. (8.0.0.26, 2025-06-02)
- `IStorage.GetUpdatedUtc(...)` and `GetCreatedUtc(...)`. (8.0.0.31, 2025-07-23)
- Data Protection key storage on Azure also works with Entra ID authentication (`AzureStorageUrl`); new public static helpers
  `AzureStorage.GetContainerClient(...)` and `AzureStorage.GetBlobClient(...)`. (8.0.0.34, 2025-09-29)
- `IStorage.ListContainers()` and `AzureStorage.GetServiceClient(...)`. (8.0.0.35, 2025-11-03)

### Changed
- `AzureStorage.GetDownloadUrl` throws a descriptive exception if no `AzureStorageConnectionString` is configured, since the
  SAS token is signed with the account key. (8.0.0.19, 2025-05-30)
- `LocalStorage.Save` flushes and closes the file and sets its last write time to the current time. (8.0.0.19, 2025-05-30)

### Fixed
- `AddStorage(...)` with `Type: Local` did not register `IStorage` in 8.0.0.26. (8.0.0.27, 2025-06-03)

### Dependencies
- Adds a dependency on Azure.Identity. (8.0.0.19, 2025-05-30)
- Regular dependency updates (Azure.Storage.Blobs 12.19 – 12.25.1, Azure.Extensions.AspNetCore.DataProtection.Blobs 1.3 – 1.5.1,
  Adliance.AspNetCore.Buddy.Abstractions 8.0.0.x).

## 7.0.0.x (7.0.0.7 – 7.0.0.10, 2023-11-23 – 2024-03-15)

Target framework: net6.0

### Breaking
- `Save(byte[], ...)` and `Save(Stream, ...)` have a new `bool overwrite` parameter before the path:
  `Save(bytes, overwrite = true, params string[] path)`. Calls like `Save(bytes, "container", "file")` must become
  `Save(bytes, true, "container", "file")`. With `overwrite: false`, saving over an existing file throws. (7.0.0.7, 2023-11-23)

### Dependencies
- Regular dependency updates.

## 6.0.x (6.0.1 – 6.0.16, 2022-06-08 – 2022-11-16)

Target framework: netstandard2.1 (6.0.1 – 6.0.3), net6.0 (from 6.0.4)

### Breaking
- Requires .NET 6 and the ASP.NET Core shared framework. (6.0.4, 2022-06-20)
- Azure Data Protection keys are now stored via Azure.Extensions.AspNetCore.DataProtection.Blobs as blob `aspnetcore-keys` in
  the container `DataProtectionContainer` (previously Microsoft.AspNetCore.DataProtection.AzureStorage with
  `DataProtectionContainer` as relative blob path). Keys at the old location are not read anymore. (6.0.4, 2022-06-20)

### Dependencies
- Depends on Adliance.AspNetCore.Buddy.Abstractions 6.x; regular dependency updates.

## 5.x (5.0.6 – 5.4.13, 2020-11-19 – 2022-05-30)

Target framework: netstandard2.1

### Added
- Initial release: `AzureStorage` and `LocalStorage` implementing `IStorage` (from Adliance.AspNetCore.Buddy.Abstractions),
  `DefaultStorageConfiguration`, `AddStorage(...)`, `StorageHealthCheck` and `AddStorageCheck()`. (5.0.6, 2020-11-19)
- `GetDownloadUrl(niceName, expiresOn, path)`: SAS download URL on Azure, `file://` URL locally. (5.0.6, 2020-11-19)
- `ConfigureDataProtection` and `DataProtectionContainer` options to persist ASP.NET Core Data Protection keys to Azure Blob
  Storage or the local file system. (5.3.1, 2021-04-02)

### Dependencies
- Regular dependency updates.
