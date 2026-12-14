# Adliance.AspNetCore.Buddy.Pdf

This PDF library creates a PDF from HTML with header and footer if provided. It is a thin HTTP client for the Adliance PDF service; no rendering happens in your process.
The Pdf library provides two versions of PDF generation, in parallel namespaces with identically named types:

- Version 1 (`Adliance.AspNetCore.Buddy.Pdf.V1`) talks to the PDF service V1, which uses [wkhtmltopdf](https://wkhtmltopdf.org/)
- Version 2 (`Adliance.AspNetCore.Buddy.Pdf.V2`) talks to the PDF service V2, which renders HTML with a browser engine and uses [pdf-lib](https://pdf-lib.js.org/). Prefer V2 for new code.

## Installation

```
dotnet add package Adliance.AspNetCore.Buddy.Pdf
```

Target framework: `net10.0`. Depends on: `Adliance.AspNetCore.Buddy.Abstractions` and the `Microsoft.AspNetCore.App` shared framework.
You need a running Adliance PDF service (V1 or V2) reachable over HTTP.

## V1 vs. V2

| | V1 (`...Pdf.V1`) | V2 (`...Pdf.V2`) |
|---|---|---|
| Rendering engine | wkhtmltopdf | browser engine + pdf-lib |
| `IPdfer` methods | `HtmlToPdf` | `HtmlToPdf`, `TemplateToPdf` (Handlebars), `AddWatermark`, `GetPdfMetadata` |
| Page layout | margins and header/footer spacing in mm, DPI, image quality, orientation | header/footer height and paper size in px, scale; margins via CSS |
| Paper sizes | `PdfSize` + `PdfOrientation` | `PdfSize` or `PaperWidth`/`PaperHeight` in px |
| Configuration | `ServerUrl`, `TimeoutSeconds`, `UserAgent` | additionally `ApiKeyPdf`, `ApiKeyTemplate` |
| Endpoint | `POST {ServerUrl}/html-to-pdf` | `POST {ServerUrl}/`, `/template`, `/add-watermark`, `/pdf-metadata` |
| Health check | renders a small PDF | `GET {ServerUrl}/health` |
| Retry back-off | blocking (`Thread.Sleep`) | non-blocking (`Task.Delay`) |

The type names (`IPdfer`, `AdliancePdfer`, `PdfOptions`, `PdfSize`, `IPdferConfiguration`, `DefaultPdferConfiguration`, `PdferHealthCheck`) and the extension methods (`AddPdf`, `AddPdfCheck`) are the same in both versions, so the `using` statements decide which version you get. Don't import both namespaces in the same file.

## Setup

The `IBuddyServiceCollection` of the `Adliance.AspNetCore.Buddy.Abstractions` package offers the `AddBuddy` method, which provides several extensions to add the PDF services.
The `AddPdf` and `AddPdfCheck` extension methods live in the `Extensions` sub-namespace of each version:

- `using Adliance.AspNetCore.Buddy.Pdf.V1.Extensions;`
- `using Adliance.AspNetCore.Buddy.Pdf.V2.Extensions;`

```c#
using Adliance.AspNetCore.Buddy.Abstractions.Extensions;
using Adliance.AspNetCore.Buddy.Pdf.V2.Extensions;

builder.Services.AddBuddy()
    .AddPdf(builder.Configuration.GetSection("Pdf"));
```

`AddPdf` registers the configuration as singleton `IPdferConfiguration` and `AdliancePdfer` as transient `IPdfer`. Overloads:

- `AddPdf(IConfigurationSection)` binds the section to `DefaultPdferConfiguration`; throws `ArgumentNullException` if the section is missing or empty.
- `AddPdf(IPdferConfiguration)` uses your own configuration instance.
- `AddPdf()` only registers `IPdfer`; register an `IPdferConfiguration` yourself.

### Configuration (appsettings.json)

Add a section in the configuration of your project and point to the used PDF service endpoint.

```json
{
  "Pdf": {
    "ServerUrl": "https://url-to-pdf.service",
    "ApiKeyPdf": "optional-key",
    "ApiKeyTemplate": "optional-key",
    "TimeoutSeconds": 60,
    "UserAgent": "MyApp (1.0.0)"
  }
}
```

| Key | Type | Default | Versions | Description |
|-----|------|---------|----------|-------------|
| `ServerUrl` | `string` | `""` | V1, V2 | Base URL of the PDF service. Required; every call throws if empty. V1 appends `/html-to-pdf` unless already present. |
| `ApiKeyPdf` | `string?` | `null` | V2 | Sent as `x-api-key` header for `HtmlToPdf`, `AddWatermark` and `GetPdfMetadata`. |
| `ApiKeyTemplate` | `string?` | `null` | V2 | Sent as `x-api-key` header for `TemplateToPdf`. |
| `TimeoutSeconds` | `int` | `60` | V1, V2 | HTTP timeout per request attempt, in seconds. |
| `UserAgent` | `string?` | `"{entry assembly name} ({informational version})"` | V1, V2 | Sent as `User-Agent` header; set to empty to send none. |

### Health check

The library also offers an extension to the `IHealthChecksBuilder` to add a health check (named `PDFer`) to the used PDF service. Call `AddPdf` first.

```c#
builder.Services.AddHealthChecks()
    .AddPdfCheck();
```

V1 renders a small test PDF; V2 only calls `GET {ServerUrl}/health`.

## Usage

### Generate a PDF

This code sample shows the usage of the PDF generator. Just call the `HtmlToPdf` method with the HTML string and the PDF options.
Usually you inject `IPdfer`; creating it manually works as well:

```c#
using Adliance.AspNetCore.Buddy.Pdf.V2;

IPdfer pdfer = new AdliancePdfer(new DefaultPdferConfiguration { ServerUrl = "https://url-to-pdf.service" });
byte[] bytes = await pdfer.HtmlToPdf("This is <b>my</b> <u>HTML</u> code.", new PdfOptions());
```

The same call with V1 (only `HtmlToPdf` exists there):

```c#
using Adliance.AspNetCore.Buddy.Pdf.V1;

IPdfer pdfer = new AdliancePdfer(new DefaultPdferConfiguration { ServerUrl = "https://url-to-pdf.service" });
byte[] bytes = await pdfer.HtmlToPdf("This is <b>my</b> <u>HTML</u> code.", new PdfOptions { Orientation = PdfOrientation.Landscape });
```

### Generate a PDF from a template (V2)

Generating a PDF from a Handlebars template works similar. Just call the `TemplateToPdf` method and provide the template, the model and `TemplateOptions` for advanced functionality. The template is rendered on the PDF service.

```c#
byte[] bytes = await pdfer.TemplateToPdf("<b>Hello</b> from {{Name}}", new { Name = "Model" }, new TemplateOptions());
```

### Read PDF metadata (V2)

```c#
PdfMetadata metadata = await pdfer.GetPdfMetadata(bytes);
int pages = metadata.TotalPages;
foreach (PdfMetadata.OutlineData entry in metadata.Outline)
{
    Console.WriteLine($"{entry.Title} -> page {entry.Page}");
}
```

Set `PdfOptions.Outline = true` when calling `HtmlToPdf` to get an outline (bookmarks) into the generated PDF.

### Add one or more watermarks to an existing PDF (V2)

Stamps one or more watermarks onto every page of an existing PDF (e.g. one previously produced by `HtmlToPdf`), each rendered independently and applied in list order. Like header/footer, each watermark's HTML is rendered once per page, so it supports the same `.current-page`/`.total-pages` substitution and page-conditional classes (`.only-on-first-page`, `.not-on-first-page`).

```c#
byte[] pdf = await pdfer.HtmlToPdf("This is <b>my</b> HTML.", new PdfOptions());
byte[] watermarked = await pdfer.AddWatermark(pdf,
[
    new WatermarkOptions { Html = "<div style='width:100%;height:100%;background-color:rgba(255,0,0,0.3);'>CONFIDENTIAL</div>" }
]);
```

An optional `AddWatermarkOptions` third argument controls how each watermark itself is rendered — the same `Scale`/`PrintBackground` knobs `PdfOptions` exposes for `HtmlToPdf`. Useful to match a watermark's rendering to a document produced elsewhere with a non-default `Scale`:

```c#
byte[] watermarked = await pdfer.AddWatermark(pdf,
[
    new WatermarkOptions { Html = "<div style='width:100%;height:100%;background-color:rgba(255,0,0,0.3);'>CONFIDENTIAL</div>" }
], new AddWatermarkOptions { Scale = 1.0 });
```

Watermarks can also be added directly while generating a PDF, by setting `PdfOptions.Watermarks` (or `TemplateOptions.Watermarks`, since it inherits from `PdfOptions`):

```c#
byte[] bytes = await pdfer.HtmlToPdf("This is <b>my</b> HTML.", new PdfOptions
{
    Watermarks = [new WatermarkOptions { Html = "<div style='width:100%;height:100%;background-color:rgba(255,0,0,0.3);'>DRAFT</div>" }]
});
```

There is no separate opacity option — transparency is controlled entirely by the watermark's own HTML/CSS, exactly like header/footer/body HTML already work. Two common ways to do it, with different visual effects:

```html
<!-- alpha channel on the background color: only the fill is translucent, any text/foreground
     content drawn on top (if given a solid opaque color) stays fully opaque -->
<div style='width:100%;height:100%;background-color:rgba(255,0,0,0.3);'>CONFIDENTIAL</div>

<!-- the CSS opacity property: applies to the whole element as one composited group, so
     background AND text both become translucent together -->
<div style='width:100%;height:100%;opacity:0.3;background-color:red;'>CONFIDENTIAL</div>
```

Pick whichever matches the effect you want. This was a deliberate choice: applying opacity server-side (by injecting it into the caller's HTML before rendering) proved unreliable in practice — it broke for full `<!DOCTYPE html>` documents, and separately for a background set directly on `<body>` (a very common pattern), since CSS propagates that to the page canvas in a way that bypasses element-level opacity. Rather than depend on watermark HTML never using these realistic patterns, the caller is left in full control instead. That `<body>` caveat applies regardless of which of the two forms above you use, if you put the background there instead of on a nested element.

**Note on tamper-resistance:** a watermark added this way is stamped directly into each page's content stream (the same mechanism used for header/footer), so it is visually persistent and not a toggleable annotation layer — but it is not cryptographic protection. Anyone with PDF-editing tools can still remove or obscure it. Use this for visible marking/branding purposes (e.g. "DRAFT", "CONFIDENTIAL"), not as an access-control or anti-tamper mechanism.

When using `TemplateToPdf`, individual watermarks can also be templated — since `Watermarks` is a list, template/model/js live per-entry rather than as flat `Watermark*` properties. Use `TemplateWatermarkOptions` (a subclass of `WatermarkOptions`) instead of plain `WatermarkOptions` for any entry that needs one:

```c#
byte[] bytes = await pdfer.TemplateToPdf("<h1>Report</h1>", new { }, new TemplateOptions
{
    Watermarks = [new TemplateWatermarkOptions { Html = "<div>{{status}}</div>", Model = new { status = "DRAFT" } }]
});
```

`TemplateWatermarkOptions.Html` holds the Handlebars template (same reuse of `Html` as `HeaderHtml`/`FooterHtml` do), and `Model`/`JavaScript` work exactly like `HeaderModel`/`HeaderJavaScript`. A plain `WatermarkOptions` entry in the same list still works too — it's used as literal HTML, no templating. `TemplateWatermarkOptions` only works via `TemplateToPdf`; using it with `HtmlToPdf` or `AddWatermark` throws `InvalidOperationException`, since those endpoints have no templating support.

### PDF Options

#### Version 2 (`Adliance.AspNetCore.Buddy.Pdf.V2.PdfOptions`)

All sizes are CSS pixels (96 px per inch). Properties left `null` use the PDF service default.

| Name         | Type     | Description                            |
|--------------|----------|----------------------------------------|
| HeaderHtml   | `string?` | The HTML for the PDF header as string. |
| HeaderHeight | `int?`    | The height of the header in pixel (px). If a HeaderHtml is provided, the height must be set. |
| FooterHtml   | `string?` | The HTML for the PDF footer as string. |
| FooterHeight | `int?`    | The height of the footer in pixel (px). If a FooterHtml is provided, the height must be set. |
| Size         | `PdfSize?` | Paper size (`A2`–`A6`, `Letter`). Defaults to `A4`. |
| PaperWidth / PaperHeight | `int?` | Custom paper size in px. Overrules `Size` only if both are set. |
| PrintBackground | `bool?` | Whether background colors/images are printed. |
| Outline      | `bool?`   | Whether the PDF gets an outline (bookmarks). Only used by `HtmlToPdf`, ignored by `TemplateToPdf`. |
| Scale        | `double?` | The scaling (zoom) the browser engine should use. |
| Watermarks   | `IList<WatermarkOptions>?` | The watermarks to stamp onto the PDF, each once per page, applied in list order. Optional — omit or leave empty to skip watermarking. |

#### Version 1 (`Adliance.AspNetCore.Buddy.Pdf.V1.PdfOptions`)

Values are passed to wkhtmltopdf; margins and spacings are in millimetres.

| Name | Type | Default | Description |
|------|------|---------|-------------|
| HeaderHtml / FooterHtml | `string?` | `null` | HTML repeated on every page. |
| HeaderSpacing / FooterSpacing | `int` | `0` | Spacing between header/footer and content (mm). |
| MarginTop / MarginBottom | `int` | `15` | Page margins (mm). |
| MarginLeft / MarginRight | `int` | `10` | Page margins (mm). |
| Size | `PdfSize` | `A4` | `A2`–`A6`, `Letter`. |
| Orientation | `PdfOrientation` | `Portrait` | `Portrait` or `Landscape`. |
| UseCompression | `bool` | `true` | Lossless compression of the PDF. |
| Dpi / ImageDpi | `int` | `600` | Rendering DPI / maximum image DPI. |
| ImageQuality | `int` | `100` | JPEG quality of images. |
| UseSmartShrinking | `bool` | `true` | wkhtmltopdf smart shrinking. |
| EnableJavaScript | `bool` | `true` | Execute JavaScript before rendering. |
| LoadImages | `bool` | `true` | Load images. |
| PrintBackground | `bool` | `true` | Print background colors/images. |
| PrintMediaType | `bool` | `false` | Use the CSS `print` media type. |
| EnablePlugins | `bool` | `false` | Enable browser plugins. |

### Watermark Options (V2)

| Name    | Type     | Description                            |
|---------|----------|----------------------------------------|
| Html    | `string` | The HTML for the watermark as string. Required. Transparency is controlled directly in this HTML/CSS (e.g. `opacity: 0.3`, `rgba()`/`hsla()` colors) — there is no separate opacity option. |
| X       | `int?`   | The horizontal position (px) of the watermark, from the page's top-left corner. Defaults to 0. |
| Y       | `int?`   | The vertical position (px) of the watermark, from the page's top-left corner. Defaults to 0. |
| Width   | `int?`   | The width (px) of the box the watermark HTML is rendered into. Defaults to the full page width. |
| Height  | `int?`   | The height (px) of the box the watermark HTML is rendered into. Defaults to the full page height. |

### Template Options (V2)

The `TemplateOptions` class extends `PdfOptions` and provides some configuration for the resulting PDF.

| Name         | Type     | Description                            |
|--------------|----------|----------------------------------------|
| JavaScript   | `string?` | The optional JavaScript code to modify the provided model. |
| HeaderHtml   | `string?` | The Handlebars template for the PDF header as string. |
| HeaderModel  | `object?` | The model for the `HeaderHtml`. |
| HeaderJavaScript | `string?` | The optional Javascript used to modify the `HeaderModel`. |
| HeaderHeight | `int?`    | The height of the header in pixel (px). If a `HeaderHtml` is provided, the height must be set. |
| FooterHtml   | `string?` | The Handlebars template for the PDF footer as string. |
| FooterModel  | `object?` | The model for the `FooterHtml`. |
| FooterJavaScript | `string?` | The optional Javascript used to modify the `FooterModel`. |
| FooterHeight | `int?`    | The height of the footer in pixel (px). If a `FooterHtml` is provided, the height must be set. |

### Template Watermark Options (V2)

`TemplateWatermarkOptions` extends `WatermarkOptions` (see above for `Html`/`X`/`Y`/`Width`/`Height`) with:

| Name         | Type     | Description                            |
|--------------|----------|----------------------------------------|
| Model        | `object?` | The model passed to the watermark's Handlebars template. |
| JavaScript   | `string?` | Optional JavaScript to transform `Model` before rendering. If omitted, the model is used as-is. |

### Add Watermark Options (V2)

Optional third argument to `AddWatermark`, controlling how each watermark itself is rendered.

| Name         | Type     | Description                            |
|--------------|----------|----------------------------------------|
| Scale        | `double?` | The scaling (zoom) the browser engine should use when rendering each watermark. |
| PrintBackground | `bool?` | Whether or not background images/colors should be printed for each watermark. |
| Outline      | `bool?`   | Has no visible effect — a watermark's outline never survives being embedded onto the target page — accepted only for consistency with `PdfOptions.Outline`. |

## API overview

Shared (`Adliance.AspNetCore.Buddy.Pdf`):

- `PdfMetadata` – page count and outline of a PDF, returned by V2 `GetPdfMetadata`.
- `PdfRendererResult` – HTML, file name and PDF bytes; implements `IEmailAttachment`. Used by `Adliance.AspNetCore.Buddy.Template.Razor`.

Per version (`Adliance.AspNetCore.Buddy.Pdf.V1` / `Adliance.AspNetCore.Buddy.Pdf.V2`):

- `IPdfer` / `AdliancePdfer` – the PDF client.
- `PdfOptions`, `PdfSize` (V1 also `PdfOrientation`) – rendering options.
- `IPdferConfiguration` / `DefaultPdferConfiguration` – connection settings.
- `PdferHealthCheck` – ASP.NET Core health check.
- `Extensions.BuddyServiceCollectionExtensions.AddPdf(...)`, `Extensions.HealthChecksBuilderExtensions.AddPdfCheck()` – DI registration.

V2 only: `TemplateOptions`, `WatermarkOptions`, `TemplateWatermarkOptions`, `AddWatermarkOptions`.

## Notes

### Page numbers

To have page numbers, e.g in the footer of the PDF, there are two CSS classes. If placed on a span element, the content of the element is substituted with the appropriate value.

- `current-page`: Specifies the current page number.
- `total-pages`: The total number of pages, which will be generated.

A HTML snippet could look like this:

```html
<span class="current-page"></span> / <span class="total-pages"></span>
```

### Errors and retries

- Every request is retried up to three times (back-off of 2, 4 and 8 seconds) before the last exception is thrown, so a failing call can take a while. V1 blocks the calling thread during the back-off.
- An empty `ServerUrl` throws `System.Exception("No Server URL configured.")`. V2 throws `System.Exception` containing the status code and response body if the service keeps failing; V1 throws `HttpRequestException`.
- A new `HttpClient` is created for every call; there is no `IHttpClientFactory` integration.
- `AddPdf(IConfigurationSection)` reads the section once; changing the configuration at runtime has no effect on `IPdferConfiguration`.
