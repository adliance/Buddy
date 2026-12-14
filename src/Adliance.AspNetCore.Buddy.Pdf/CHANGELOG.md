# Changelog

All notable changes to **Adliance.AspNetCore.Buddy.Pdf** are documented in this file, newest first.

Versions are `<major>.<minor>.<patch>.<build>`; the build number is assigned by CI on every release, so one
section covers a range of builds. Versions and dates are taken from nuget.org.

## Unreleased

### Added
- Complete XML documentation for all public types and members, including the differences between V1 and V2.
- `README.md` and `CHANGELOG.md` are shipped in the package.

## 10.1.0.x (10.1.0.3 – 10.1.0.7, 2026-11-25 – 2026-11-26)

Target framework: net10.0

### Breaking
- `V2.IPdferConfiguration` has a new member `UserAgent`. Custom implementations must add it. (10.1.0.3, 2026-11-25)
- `V1.IPdferConfiguration` has new members `UserAgent` and `TimeoutSeconds`. Custom implementations must add them. (10.1.0.3, 2026-11-25)

### Added
- `UserAgent` setting (V1 and V2): sent as `User-Agent` header with every request to the PDF service. (10.1.0.3, 2026-11-25)
- `TimeoutSeconds` setting for V1 (default `60`); V1 previously used a fixed timeout of one minute. (10.1.0.3, 2026-11-25)

### Fixed
- The default `UserAgent` is now `"{entry assembly name} ({informational version})"`; the previous default (the full assembly name) was not a valid header value. (10.1.0.5, 2026-11-26)

### Dependencies
- Regular dependency updates (Adliance.AspNetCore.Buddy.Abstractions 8.2.0.20).

## 10.0.0.x (10.0.0.2 – 10.0.0.9, 2026-07-28 – 2026-10-05)

Target framework: net10.0

### Breaking
- Requires .NET 10. (10.0.0.2, 2026-07-28)
- `V2.IPdfer` has a new member `AddWatermark`. Custom implementations must add it. (10.0.0.8, 2026-10-02)

### Added
- V2 watermarks: `IPdfer.AddWatermark(byte[], IEnumerable<WatermarkOptions>, AddWatermarkOptions?)` stamps watermarks onto an existing PDF; `PdfOptions.Watermarks` adds them while generating. New types `WatermarkOptions`, `TemplateWatermarkOptions` (Handlebars watermarks for `TemplateToPdf`) and `AddWatermarkOptions`. (10.0.0.8, 2026-10-02)

### Changed
- V2: the exception thrown for a failed request now contains the HTTP status code and the response body. (10.0.0.8, 2026-10-02)
- V2: the retry back-off no longer blocks the calling thread (`Task.Delay` instead of `Thread.Sleep`). (10.0.0.8, 2026-10-02)

### Dependencies
- Removed the explicit `Microsoft.Extensions.DependencyInjection.Abstractions` and `System.Text.Json` package references (provided by the ASP.NET Core shared framework). Regular dependency updates.

## 8.2.0.x (8.2.0.1 – 8.2.0.17, 2025-12-08 – 2026-07-28)

Target framework: net8.0

### Breaking
- `V2.IPdfer.TemplateToPdf` now takes a `TemplateOptions` object instead of separate `js`, header and footer template/model/js parameters: `TemplateToPdf(string template, object model, TemplateOptions options)`. (8.2.0.1, 2025-12-08)
- `V2.IPdferConfiguration` has new members `ApiKeyPdf` and `ApiKeyTemplate`. Custom implementations must add them. (8.2.0.1, 2025-12-08)
- `V2.PdferHealthCheck` now calls `GET {ServerUrl}/health` instead of rendering a PDF; its constructor takes `IPdferConfiguration` instead of `IPdfer`. (8.2.0.1, 2025-12-08)
- `V2.IPdfer` has a new member `GetPdfMetadata`. Custom implementations must add it. (8.2.0.10, 2026-05-21)
- `V2.IPdferConfiguration` has a new member `TimeoutSeconds`. Custom implementations must add it. (8.2.0.17, 2026-07-28)

### Added
- V2 API keys: `ApiKeyPdf` and `ApiKeyTemplate` settings, sent as `x-api-key` header. (8.2.0.1, 2025-12-08)
- `V2.TemplateOptions` with `JavaScript`, `HeaderJavaScript`, `FooterJavaScript`, `HeaderModel`, `FooterModel`. (8.2.0.1, 2025-12-08)
- V2 `PdfOptions.Outline` to generate a PDF outline (bookmarks). (8.2.0.10, 2026-05-21)
- V2 `IPdfer.GetPdfMetadata(byte[])` and the `PdfMetadata` type (page count and outline of a PDF). (8.2.0.10, 2026-05-21)
- V2 `TimeoutSeconds` setting (default `60`). (8.2.0.17, 2026-07-28)

### Dependencies
- Regular dependency updates (Adliance.AspNetCore.Buddy.Abstractions 8.2.0.x).

## 8.0.0.x (8.0.0.1 – 8.0.0.25, 2024-03-15 – 2025-11-05)

Target framework: net8.0

### Breaking
- Requires .NET 8. (8.0.0.1, 2024-03-15)
- `AddPdf(IConfigurationSection)` throws `ArgumentNullException` if the configuration section is missing or empty. (8.0.0.1, 2024-03-15)
- `V2.IPdfer` has a new member `TemplateToPdf` (Handlebars templates). Custom implementations must add it. (8.0.0.24, 2025-10-31)

### Added
- V2 `PdfOptions.PrintBackground` and `PdfOptions.Scale`. (8.0.0.6, 2024-09-04)
- Failed requests to the PDF service are retried up to three times with a back-off of 2, 4 and 8 seconds (V1 and V2). (8.0.0.19, 2025-06-02)
- V2 `IPdfer.TemplateToPdf` renders a Handlebars template with a model on the PDF service. (8.0.0.24, 2025-10-31)

### Changed
- V2 HTTP timeout reduced from three minutes to one minute. (8.0.0.19, 2025-06-02)

### Dependencies
- Regular dependency updates.

## 6.0.x (6.0.1 – 6.0.16, 2022-06-08 – 2022-11-16)

Target framework: netstandard2.1 (6.0.1 – 6.0.3), net6.0 (from 6.0.4)

### Breaking
- Requires .NET 6 from 6.0.4 on. (6.0.4, 2022-06-20)

### Dependencies
- Regular dependency updates.

## 5.x (5.0.2 – 5.4.13, 2020-11-19 – 2022-05-30)

Target framework: netstandard2.1

### Breaking
- The existing PDF types moved to the namespace `Adliance.AspNetCore.Buddy.Pdf.V1` (and `...V1.Extensions`). (5.4.1, 2021-06-05)

### Added
- `AddPdf()` overload that only registers `IPdfer`. (5.1.1, 2020-12-01)
- V2 client for the Adliance PDF service V2 in `Adliance.AspNetCore.Buddy.Pdf.V2` (`HtmlToPdf` with header/footer heights in px). (5.4.1, 2021-06-05)
- V1 `PdfSize.A2`, `PdfSize.A6` and `PdfSize.Letter`. (5.4.7, 2021-09-07)
- V2 `PdfOptions.Size`, `PaperWidth`, `PaperHeight` and the V2 `PdfSize` enum. (5.4.13, 2022-05-30)

## 4.0.x (4.0.1 – 4.0.10, 2020-09-13 – 2020-09-21)

Target framework: netstandard2.1

### Breaking
- `IAdliancePdferSettings` renamed to `IPdferConfiguration`. (4.0.7, 2020-09-20)

### Added
- Initial release: `IPdfer.HtmlToPdf` for the Adliance PDF service (wkhtmltopdf), `PdfOptions`, health check. (4.0.1, 2020-09-13)
- `DefaultPdferConfiguration` and `AddPdf(...)` overloads taking an `IPdferConfiguration` or an `IConfigurationSection`. (4.0.7, 2020-09-20)

### Fixed
- `AddPdf(IConfigurationSection)` registered the options under the wrong type. (4.0.10, 2020-09-21)
