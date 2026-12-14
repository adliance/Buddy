# Changelog

All notable changes to **Adliance.AspNetCore.Buddy.Template.Razor** are documented in this file, newest first.

Versions are `<major>.<minor>.<patch>.<build>`; the build number is assigned by CI on every release, so one
section covers a range of builds. Versions and dates are taken from nuget.org.

## Unreleased

### Added
- Complete XML documentation for all public types and members.
- `README.md` and `CHANGELOG.md` are shipped in the package.

## 10.0.0.x (10.0.0.1 – 10.0.0.13, 2026-08-24 – 2026-12-02)

Target framework: net10.0

### Breaking
- Requires .NET 10. (10.0.0.1, 2026-08-24)
- `IEmailRenderer` has new members `Render(RenderableEmail)`, `RenderAndSend(RenderableEmail)` and
  `RenderAndSend(Action<Exception?>, RenderableEmail)`. Custom implementations must add them. (10.0.0.1, 2026-08-24)

### Added
- `RenderableEmail`, describing recipients, attachments, templates and view model of an email to render. (10.0.0.1, 2026-08-24)
- `IEmailRenderer.Render(RenderableEmail)` renders an email into a `SendableEmail` without sending it. (10.0.0.1, 2026-08-24)
- `IEmailRenderer.RenderAndSend(Action<Exception?>, RenderableEmail)` sends fire-and-forget and reports the result via callback. (10.0.0.1, 2026-08-24)
- `RenderableEmail.Sender` to override the sender from the email configuration. (10.0.0.8, 2026-11-19)

### Dependencies
- Depends on `Adliance.AspNetCore.Buddy.Pdf` 10.x (currently 10.1.0.7) via NuGet package reference. Regular dependency updates.

## 8.2.0.x (8.2.0.1 – 8.2.0.14, 2025-12-08 – 2026-07-30)

Target framework: net8.0

### Breaking
- `IEmailRenderer` has new `RenderAndSend` overloads taking `IEmailRecipient[]` (To, and To/CC/BCC). Custom implementations must add them. (8.2.0.6, 2025-12-22)

### Added
- `RenderAndSend` overloads for multiple To/CC/BCC recipients (`IEmailRecipient[]`), both with a template base name and with explicit template names. (8.2.0.6, 2025-12-22)

### Dependencies
- Regular dependency updates (Adliance.AspNetCore.Buddy.Abstractions 8.2.0.x, Adliance.AspNetCore.Buddy.Pdf 8.2.0.x).

## 8.0.0.x (8.0.0.1 – 8.0.0.19, 2024-03-15 – 2025-06-23)

Target framework: net8.0

### Breaking
- Requires .NET 8. (8.0.0.1, 2024-03-15)

### Dependencies
- Regular dependency updates.

## 6.0.x (6.0.1 – 6.0.16, 2022-06-08 – 2022-11-16)

Target framework: netcoreapp3.1 (6.0.1 – 6.0.2), net6.0 (from 6.0.3)

### Breaking
- Requires .NET 6 from 6.0.3 on. (6.0.3, 2022-06-08)

### Dependencies
- Regular dependency updates.

## 5.x (5.0.2 – 5.4.13, 2020-11-19 – 2022-05-30)

Target framework: netcoreapp3.1

### Breaking
- `IPdfRenderer`/`PdfRenderer` moved to the namespace `Adliance.AspNetCore.Buddy.Template.Razor.V1`; `AddRazorPdfRenderer()` was replaced by `AddRazorPdfV1Renderer()`. (5.4.2, 2021-06-09)

### Added
- `Adliance.AspNetCore.Buddy.Template.Razor.V2.IPdfRenderer`/`PdfRenderer` and `AddRazorPdfV2Renderer()` for the PDF service V2. (5.4.2, 2021-06-09)
- `ISmsRenderer`/`SmsRenderer` to render SMS texts from `Views/SmsTemplates` and send them via `ISmser`. (5.4.4, 2021-08-19)
- `EmbeddedImageTagHelper` (`<eimg src="~/...">`) that embeds images as base64 data URIs. (5.4.4, 2021-08-19)
- `AddRazorSmsRenderer()`. (5.4.7, 2021-09-07)

## 4.0.x (4.0.1 – 4.0.10, 2020-09-13 – 2020-09-21)

Target framework: netcoreapp3.1

### Breaking
- `AddRazorTemplate()` was replaced by `AddRazorTemplater()`, `AddRazorPdfRenderer()` and `AddRazorEmailRenderer()`, so PDF and email rendering can be registered separately. (4.0.6, 2020-09-15)

### Added
- Initial release: `ITemplater`/`RazorTemplater`, `IEmailRenderer`/`EmailRenderer` and `IPdfRenderer`/`PdfRenderer`. (4.0.1, 2020-09-13)
