# Adliance.Buddy.DateTime

Extension methods for `System.DateTime` that convert between UTC and Central European Time (time zone `Europe/Vienna`,
including daylight saving time) and format dates for display, with German defaults. Built on
[NodaTime](https://nodatime.org/) and independent of ASP.NET Core.

## Installation

```
dotnet add package Adliance.Buddy.DateTime
```

Target framework: `netstandard2.0`, so it works on .NET Framework as well as all modern .NET versions. Depends on `NodaTime`.

## Usage

All methods are extension methods in the namespace `Adliance.Buddy.DateTime`. Each has an overload for `DateTime?`.

```csharp
using System.Globalization;
using Adliance.Buddy.DateTime;

var utc = new DateTime(2026, 7, 1, 10, 0, 0, DateTimeKind.Utc);

DateTime vienna = utc.UtcToCet();        // 2026-07-01 12:00 (CEST), Kind = Unspecified
DateTime back = vienna.CetToUtc();       // 2026-07-01 10:00, Kind = Utc
DateTime? none = ((DateTime?)null).UtcToCet(); // null

utc.FormatDate();                        // "01. Juli 2026"            (default "dd. MMMM yyyy", "de-DE")
utc.FormatDateTime();                    // "01. Juli 2026, 10:00:00"  (default "dd. MMMM yyyy, HH:mm:ss")
utc.FormatUtcAsCetDateTime();            // "01. Juli 2026, 12:00:00"  (converted to Vienna time first)
utc.FormatDate("yyyy-MM-dd", "en-US");   // custom format and culture name
utc.FormatDate("D", CultureInfo.InvariantCulture); // or a CultureInfo instance (format required)
((DateTime?)null).FormatDate();          // ""
default(DateTime).FormatDate();          // ""
```

## API overview

`Adliance.Buddy.DateTime.DateTimeExtensions`:

- `UtcToCet()` / `CetToUtc()`: convert between UTC and `Europe/Vienna` local time.
- `FormatDate(...)` / `FormatDateTime(...)`: format without conversion; optional format string and culture name (or
  `CultureInfo`).
- `FormatUtcAsCetDate(...)` / `FormatUtcAsCetDateTime(...)`: convert from UTC to Vienna time, then format.

## Notes

- "CET" means `Europe/Vienna` from the IANA time zone database bundled with NodaTime: CET (UTC+1) in winter, CEST (UTC+2)
  in summer. The time zone database is part of the NodaTime package, so results do not depend on the operating system.
- `DateTime.Kind` is ignored. `UtcToCet` treats the input as UTC and `CetToUtc` treats it as Vienna local time, whatever the `Kind`.
- `CetToUtc` throws `NodaTime.SkippedTimeException` for times that do not exist (e.g. 02:30 on the last Sunday in March) and
  `NodaTime.AmbiguousTimeException` for times that occur twice (e.g. 02:30 on the last Sunday in October).
- `FormatDate`/`FormatDateTime` return `""` for `null` and `default(DateTime)`. The `FormatUtcAsCet*` methods return `""` only
  for `null`; `default(DateTime)` is converted (to 0001-01-01 01:05:21, the historical local mean time offset) and formatted.
- Culture names are passed to `new CultureInfo(name)`; an unknown name throws `CultureNotFoundException`. The default
  `"de-DE"` needs culture data: with invariant globalization mode enabled (e.g. `DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1` in
  slim Docker images), creating it throws on .NET 6 and later.
