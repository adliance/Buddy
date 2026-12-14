# Adliance.AspNetCore.Buddy.Storage

A small file storage abstraction (`IStorage`) for ASP.NET Core with two backends: Azure Blob Storage (built on
`Azure.Storage.Blobs`, authenticated via connection string or Microsoft Entra ID through `Azure.Identity`) and the local
file system. It can also persist ASP.NET Core Data Protection keys to the same storage and provides a health check.

## Installation

```
dotnet add package Adliance.AspNetCore.Buddy.Storage
```

Target framework: `net10.0` (references the `Microsoft.AspNetCore.App` shared framework). Depends on
`Adliance.AspNetCore.Buddy.Abstractions` (for `AddBuddy()`), `Azure.Storage.Blobs`, `Azure.Identity` and
`Azure.Extensions.AspNetCore.DataProtection.Blobs`.

## Setup

Register the storage on the Buddy service collection. The backend is selected by the `Type` setting.

```csharp
using Adliance.AspNetCore.Buddy.Abstractions.Extensions; // AddBuddy()
using Adliance.AspNetCore.Buddy.Storage.Extensions;      // AddStorage(), AddStorageCheck()

builder.Services.AddBuddy().AddStorage(builder.Configuration.GetSection("Storage"));
builder.Services.AddHealthChecks().AddStorageCheck(); // optional
```

`AddStorage` registers the configuration as singleton `IStorageConfiguration` and `AzureStorage` or `LocalStorage` as
transient `IStorage` (and as their concrete type). Instead of a configuration section you can pass any
`IStorageConfiguration`, e.g. a `DefaultStorageConfiguration` instance.

### Configuration (appsettings.json)

The section name is up to you; the keys are the properties of `DefaultStorageConfiguration`:

```json
{
  "Storage": {
    "Type": "Azure",
    "AzureStorageUrl": "https://myaccount.blob.core.windows.net",
    "AzureStorageConnectionString": null,
    "UseManagedIdentityClientId": null,
    "UseDefaultAzureCredential": false,
    "LocalStorageBasePath": null,
    "AutomaticallyCreateDirectories": true,
    "ConfigureDataProtection": false,
    "DataProtectionContainer": "dataprotection",
    "IgnoreCertificateErrors": false
  }
}
```

| Setting                          | Type      | Default            | Description                                                                                                                                       |
|----------------------------------|-----------|--------------------|---------------------------------------------------------------------------------------------------------------------------------------------------|
| `Type`                           | `string`  | `Local`            | `Local` or `Azure`.                                                                                                                               |
| `LocalStorageBasePath`           | `string?` |                    | Root directory for `Local`. Required for `Local`. End it with a directory separator (see Notes).                                                 |
| `AzureStorageUrl`                | `string?` |                    | Blob service URL for Entra ID authentication. Takes precedence over the connection string.                                                       |
| `AzureStorageConnectionString`   | `string?` |                    | Connection string with account key. Used if no URL is set. Also required for `GetDownloadUrl` on Azure.                                          |
| `UseManagedIdentityClientId`     | `string?` |                    | Client ID of a user-assigned managed identity. Empty means system-assigned managed identity.                                                     |
| `UseDefaultAzureCredential`      | `bool?`   | `null` (= `false`) | Use `DefaultAzureCredential` (Visual Studio, Azure CLI, ... sign-in) instead of a managed identity. Handy for local development.                 |
| `AutomaticallyCreateDirectories` | `bool`    | `false`            | Create missing directories (local) or blob containers (Azure) on access.                                                                         |
| `ConfigureDataProtection`        | `bool`    | `false`            | Persist ASP.NET Core Data Protection keys to the storage.                                                                                          |
| `DataProtectionContainer`        | `string?` | `dataprotection`   | Container (Azure) or directory below `LocalStorageBasePath` (local) for the Data Protection keys.                                                 |
| `IgnoreCertificateErrors`        | `bool`    | `false`            | Disable TLS certificate validation for Azure requests (test storage with self-signed certificates only).                                         |

### Azure authentication

| Configured                                         | Credential used                                            |
|----------------------------------------------------|------------------------------------------------------------|
| `AzureStorageUrl` + `UseDefaultAzureCredential: true` | `DefaultAzureCredential`                                 |
| `AzureStorageUrl` + `UseManagedIdentityClientId`   | `ManagedIdentityCredential` (user-assigned)                |
| `AzureStorageUrl` only                             | `ManagedIdentityCredential` (system-assigned)              |
| `AzureStorageConnectionString` only                | Shared key from the connection string                      |

With Entra ID, the identity needs the "Storage Blob Data Contributor" role (or equivalent) on the storage account.

### Data Protection

With `ConfigureDataProtection: true`, registration also calls `AddDataProtection()` and persists the key ring:

- Azure: blob `aspnetcore-keys` in the container `DataProtectionContainer`, using the same authentication as the storage.
- Local: directory `<LocalStorageBasePath>/<DataProtectionContainer>`, created during registration if missing.

## Usage

Inject `IStorage` (namespace `Adliance.AspNetCore.Buddy.Storage`). Files are addressed by path segments: the first one is
the container (Azure) or top-level directory (local), the rest form the file name.

```csharp
using Adliance.AspNetCore.Buddy.Storage;

public class InvoiceService(IStorage storage)
{
    public async Task Demo(byte[] pdf, CancellationToken ct)
    {
        await storage.Save(pdf, true, ["invoices", "2026", "invoice-42.pdf"], ct); // overwrite = true

        byte[]? bytes = await storage.Load(["invoices", "2026", "invoice-42.pdf"], ct); // null if missing
        bool exists = await storage.Exists("invoices", "2026", "invoice-42.pdf");

        await using var target = new MemoryStream();
        await storage.Load(target, "invoices", "2026", "invoice-42.pdf");

        DateTime? updated = await storage.GetUpdatedUtc("invoices", "2026", "invoice-42.pdf");

        // Azure: read-only SAS URL that downloads as "Invoice 42.pdf"; requires AzureStorageConnectionString
        Uri? url = await storage.GetDownloadUrl("Invoice 42.pdf", DateTimeOffset.UtcNow.AddMinutes(15), "invoices", "2026", "invoice-42.pdf");

        foreach (IStorageFile file in await storage.List("invoices", ct)) // recursive
        {
            Console.WriteLine($"{string.Join('/', file.Path)} {file.SizeBytes} bytes, {file.UpdatedUtc:O}");
            await storage.Delete(file, ct); // IStorageFile overloads use file.Path
        }

        IList<string> containers = await storage.ListContainers();
    }
}
```

Every operation has an overload with a `CancellationToken` (taking `string[] path`) and one with `params string[] path`
without a token. `Save`, `Load`, `Exists`, `Delete`, `GetUpdatedUtc`, `GetCreatedUtc` and `GetDownloadUrl` also accept an
`IStorageFile` from `List`.

To work with the Azure SDK directly, use the static helpers `AzureStorage.GetServiceClient(configuration)`,
`AzureStorage.GetContainerClient(configuration, "container")` and `AzureStorage.GetBlobClient(configuration, "container", "file.txt")`.

## API overview

Namespace `Adliance.AspNetCore.Buddy.Storage`:

- `IStorage`: save/load/exists/delete/list/download-URL operations, implemented by the two backends below.
- `IStorageFile`: file metadata (`Path`, `UpdatedUtc`, `CreatedUtc`, `SizeBytes`) returned by `List`.
- `IStorageConfiguration`, `DefaultStorageConfiguration`, `StorageType`: configuration.
- `StorageHealthCheck`: writes, reads and deletes `healthcheck/healthcheck_file.bin`.

Namespace `Adliance.AspNetCore.Buddy.Storage.Azure`:

- `AzureStorage`, `AzureStorageFile`: Azure Blob Storage backend and static client helpers.

Namespace `Adliance.AspNetCore.Buddy.Storage.Local`:

- `LocalStorage`, `LocalStorageFile`: local file system backend.

Namespace `Adliance.AspNetCore.Buddy.Storage.Extensions`:

- `BuddyServiceCollectionExtensions`: `AddStorage`, `AddAzureStorage`, `AddLocalStorage` on `IBuddyServiceCollection`.
- `HealthChecksBuilderExtensions`: `AddStorageCheck()` registers `StorageHealthCheck` as `"Storage"`.

## Notes

- Azure paths need at least two segments (container + blob name); otherwise an exception is thrown.
- `AddAzureStorage(...)` and `AddLocalStorage(...)` do not register `IStorageConfiguration`, which the storage classes need.
  Prefer `AddStorage(...)`, or register `IStorageConfiguration` yourself.
- Unless `AutomaticallyCreateDirectories` is enabled, saving into a missing container/directory fails. With it enabled on
  Azure, every operation checks (synchronously) whether the container exists.
- `Save` with `overwrite: false` throws if the file exists (`Azure.RequestFailedException` on Azure, `IOException` locally).
- `Load(Stream, ...)` writes nothing if the file does not exist; `Load(...)` returning `byte[]?` returns `null`.
- `GetDownloadUrl` on Azure needs `AzureStorageConnectionString` with `AccountName=...;` and `AccountKey=...;` (each followed by
  a `;`) even when `AzureStorageUrl` is used for everything else. Locally it returns a `file://` URL and ignores name and expiry.
- Local `List` returns paths relative to `LocalStorageBasePath`. If the base path does not end with a directory separator,
  each `IStorageFile.Path` starts with an extra empty segment. `LocalStorageFile.ToString()` joins segments with
  `Path.PathSeparator` (`:`/`;`), not `/`.
- `StorageHealthCheck` needs the `healthcheck` container/directory to exist, or `AutomaticallyCreateDirectories`.
- The repository's Azure backend tests need a storage account connection string in the environment variable
  `Adliance_Buddy_Tests__AzureStorageConnectionString`.
