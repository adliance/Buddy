# Changelog

All notable changes to **Adliance.AspNetCore.Buddy.Npgsql** are documented in this file, newest first.

Versions are `<major>.<minor>.<patch>.<build>`; the build number is assigned by CI on every release, so one
section covers a range of builds. Versions and dates are taken from nuget.org.

## 11.0.0.x (11.0.0.2, 2026-11-30)

Target framework: net11.0

### Breaking
- Requires .NET 11 and Entity Framework Core 11 (Npgsql.EntityFrameworkCore.PostgreSQL 11.0.0). Stay on 10.0.0.x for .NET 10. (11.0.0.2, 2026-11-30)

### Dependencies
- Microsoft.EntityFrameworkCore, Microsoft.EntityFrameworkCore.Relational, Microsoft.Extensions.Configuration.Binder and
  Microsoft.Extensions.Diagnostics.HealthChecks 11.0.0. (11.0.0.2, 2026-11-30)

## 10.0.0.x (10.0.0.1 – 10.0.0.5, 2026-10-25 – 2026-11-26)

Target framework: net10.0

### Breaking
- The health check registration `AddDatabaseCheck<T>(...)` from 10.0.0.1 was renamed to `AddPostgresCheck<T>(...)`. (10.0.0.2, 2026-10-25)

### Added
- Initial release: `AddDatabase<T>(...)` to register a PostgreSQL `DbContext`, `PostgresDatabaseOptions`
  (`ConnectionString`, `EnableMigrations`, `CommandTimeoutSeconds`, `MigrationCommandTimeoutSeconds`), passwordless Microsoft
  Entra ID authentication via `PostgresEntraAuthentication`, `PostgresMigration.Run(...)` and a health check for
  connectivity and pending migrations. (10.0.0.1, 2026-10-25)
- `UsePostgresStorage(...)` on Hangfire's `IGlobalConfiguration` to store Hangfire jobs in PostgreSQL via Hangfire.PostgreSql,
  including Entra authentication. (10.0.0.3, 2026-10-25)

### Dependencies
- Regular dependency updates (Microsoft.EntityFrameworkCore 10.0.15, Npgsql.EntityFrameworkCore.PostgreSQL 10.0.4). (10.0.0.4, 2026-11-26)
