# Adliance.AspNetCore.Buddy.Template.Razor

This razor templating library offers several rendering options of templates, using the ASP.NET Core MVC Razor view engine outside of a controller action.

- Render a template to HTML (what Razor usually does)
- Render a template and send it as email (HTML and text version).
- Render a template and send it as SMS.
- Generate a PDF with header and footer (via `Adliance.AspNetCore.Buddy.Pdf`).

## Installation

```
dotnet add package Adliance.AspNetCore.Buddy.Template.Razor
```

Target framework: `net10.0`. Depends on: `Adliance.AspNetCore.Buddy.Abstractions`, `Adliance.AspNetCore.Buddy.Pdf` (NuGet package, currently 10.1.0.7) and the `Microsoft.AspNetCore.App` shared framework.
Sending emails or SMS needs an `IEmailer` (one of the `Adliance.AspNetCore.Buddy.Email.*` packages) or an `ISmser` (e.g. `Adliance.AspNetCore.Buddy.Sms.Twilio`).

## Setup

When adding the Razor templating mechanism, it's necessary to add the MVC services for View support to the ASP.NET project with the `AddControllersWithViews` extension method.

The `IBuddyServiceCollection` of the `Adliance.AspNetCore.Buddy.Abstractions` package offers the `AddBuddy` method, and this package adds the following extensions (namespace `Adliance.AspNetCore.Buddy.Template.Razor.Extensions`). All services are registered as transient.

| Method | Registers | Requires |
|--------|-----------|----------|
| `AddRazorTemplater()` | `ITemplater` | MVC view services |
| `AddRazorEmailRenderer()` | `ITemplater`, `IEmailRenderer` | an `IEmailer` |
| `AddRazorSmsRenderer()` | `ITemplater`, `ISmsRenderer` | an `ISmser` |
| `AddRazorPdfV1Renderer()` | `ITemplater`, `V1.IPdfRenderer` | V1 `IPdfer` (`AddPdf` from `Adliance.AspNetCore.Buddy.Pdf.V1.Extensions`) |
| `AddRazorPdfV2Renderer()` | `ITemplater`, `V2.IPdfRenderer` | V2 `IPdfer` (`AddPdf` from `Adliance.AspNetCore.Buddy.Pdf.V2.Extensions`) |

```c#
using Adliance.AspNetCore.Buddy.Abstractions.Extensions;
using Adliance.AspNetCore.Buddy.Pdf.V2.Extensions;
using Adliance.AspNetCore.Buddy.Template.Razor.Extensions;

builder.Services.AddBuddy()
    .AddRazorTemplater()
    .AddPdf(builder.Configuration.GetSection("Pdf"))
    .AddRazorPdfV2Renderer();

// Don't forget to add MVC services to your project.
builder.Services.AddControllersWithViews();
```

### Configuration (appsettings.json)

This package has no configuration of its own. For PDFs, add a section in the configuration of your project and point to the used PDF service endpoint (see the `Adliance.AspNetCore.Buddy.Pdf` README for all options).

```json
{
  "Pdf": {
    "ServerUrl": "https://url-to-pdf.service"
  }
}
```

### Health check

The `Adliance.AspNetCore.Buddy.Pdf` package also offers an extension to the `IHealthChecksBuilder` to add a health check to the used PDF service (use the `Extensions` namespace of the same PDF version as `AddPdf`).

```c#
builder.Services.AddHealthChecks()
    .AddPdfCheck();
```

## Usage

There are following four possibilities to use the library.

### Render HTML

In the `Views` directory in your project, you have to add a new directory containing the template you want to render.

The structure would look like:

- Views
  - DirectoryName
    - {TemplateName}.cshtml

The usage looks like:

```c#
public class MyService(ITemplater templater)
{
    public async Task<string> Render(MyViewModel viewModel)
        => await templater.Render("DirectoryName", "TemplateName", viewModel);
}
```

Provide the name of the directory and the template. Usually a template has a view model, which is the third parameter. If the view can't be found, an `Exception` is thrown. Views in `Views/Shared` are found as well.

### Render and send an email

To use the full functionality of this option consider using another buddy package, e.g. `Adliance.AspNetCore.Buddy.Email.Mailjet`, to send the rendered templates or implement the email logic (`IEmailer`) by yourself.

In the `Views` directory of your project, you have to add a new `EmailTemplates` directory. Each "email" consists of three templates, one for the subject, two for the content (HTML and text). The text template is optional; if it's missing, the text body is empty.
The structure would look like:

- Views
  - EmailTemplates
    - {TemplateBaseName}.Subject.cshtml
    - {TemplateBaseName}.Html.cshtml
    - {TemplateBaseName}.Text.cshtml

Use the email renderer by providing the recipient as first parameter, the name of the base template as second and the viewModel as last.

```c#
await _emailRenderer.RenderAndSend("recipient@adliance.net", "TemplateBaseName", viewModel);
```

For more control (multiple recipients, CC/BCC, custom sender, custom template directory and names, attachments) use `RenderableEmail`:

```c#
var email = new RenderableEmail(
    [new EmailRecipient { Name = "Jane Doe", EmailAddress = "jane@example.com" }],
    "TemplateBaseName",
    viewModel,
    pdfRendererResult) // any IEmailAttachment, e.g. a rendered PDF
{
    Sender = new EmailSender { Name = "My App", EmailAddress = "noreply@example.com" }
};

await _emailRenderer.RenderAndSend(email);                                   // render and send
SendableEmail rendered = await _emailRenderer.Render(email);                  // only render
await _emailRenderer.RenderAndSend(ex => { /* null = success */ }, email);    // send fire-and-forget
```

### Render and send a SMS

To use the full functionality of this option consider using another buddy package [`Adliance.AspNetCore.Buddy.Sms.Twilio`](https://github.com/adliance/Buddy/blob/master/src/Adliance.AspNetCore.Buddy.Sms.Twilio/README.md) to send the rendered templates or implement the SMS logic (`ISmser`) by yourself.

In the `Views` directory of your project, you have to add a new `SmsTemplates` directory.

- Views
  - SmsTemplates
    - {TemplateBaseName}.cshtml

Use the SMS renderer by providing the recipient as first parameter, the name of the base template as second and the viewModel as last.

```c#
await _smsRenderer.RenderAndSendAsync("+431234567890", "TemplateBaseName", viewModel);
```

Or you use the other `RenderAndSendAsync` overload where you can specify the template directory name yourself.

### Render a PDF

This option uses the `Adliance.AspNetCore.Buddy.Pdf` package to generate PDFs. Inject `Adliance.AspNetCore.Buddy.Template.Razor.V2.IPdfRenderer` (or `V1.IPdfRenderer`, matching the registered PDF version).

To render a PDF template, you need to provide up to four `cshtml` files in a `PdfTemplates` directory in the `Views` directory of your project. Header and footer are optional.

The default template structure is:

- Views
  - PdfTemplates
    - {TemplateBaseName}.cshtml
    - {TemplateBaseName}.Filename.cshtml
    - {TemplateBaseName}.Header.cshtml
    - {TemplateBaseName}.Footer.cshtml

This code sample shows the usage of the PDF renderer in a controller action, which is directly returning the resulting PDF as file content.

```c#
PdfRendererResult result = await _pdfRenderer.Render("TemplateBaseName", viewModel);
return new FileContentResult(result.Bytes, MediaTypeNames.Application.Pdf)
{
    FileDownloadName = result.Filename
};
```

With the V2 renderer, a header or footer is only shown if you also pass its height:

```c#
PdfRendererResult result = await _pdfRenderer.Render("TemplateBaseName", new PdfOptions { HeaderHeight = 60, FooterHeight = 40 }, viewModel);
```

`PdfRendererResult` implements `IEmailAttachment`, so it can be passed directly as attachment to the email renderer.

### PDF library documentation

See more detailed information in the [PDF library](https://github.com/adliance/Buddy/blob/master/src/Adliance.AspNetCore.Buddy.Pdf/README.md).

### Razor Tag Helpers

Add the Buddy Tag Helper to your `_ViewImports.cshtml` file.

```c#
@using System
@using System.Collections.Generic

@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
@addTagHelper *, Adliance.AspNetCore.Buddy.Template.Razor
```

The `<eimg>` tag helper renders an `<img>` with the image embedded as base64 data URI, so images work in emails and PDFs without external requests:

```html
<eimg src="~/images/logo.svg" alt="Logo" />
```

## API overview

`Adliance.AspNetCore.Buddy.Template.Razor`:

- `ITemplater` / `RazorTemplater` – renders a Razor view into a string.
- `IEmailRenderer` / `EmailRenderer` – renders subject, HTML and text templates and sends them via `IEmailer`.
- `RenderableEmail` – recipients, sender, attachments, templates and view model of an email to render.
- `ISmsRenderer` / `SmsRenderer` – renders an SMS template and sends it via `ISmser`.

`Adliance.AspNetCore.Buddy.Template.Razor.V1` / `.V2`:

- `IPdfRenderer` / `PdfRenderer` – renders content, file name, header and footer templates and converts them with the V1 or V2 `IPdfer`. Returns a `PdfRendererResult` (from `Adliance.AspNetCore.Buddy.Pdf`).

`Adliance.AspNetCore.Buddy.Template.Razor.TagHelpers`:

- `EmbeddedImageTagHelper` – the `<eimg>` tag helper.

`Adliance.AspNetCore.Buddy.Template.Razor.Extensions`:

- `BuddyServiceCollectionExtensions` – the `AddRazor*` registration methods.

## Notes

- Templates are found like controller views: `Views/{directory}/{template}.cshtml`, then `Views/Shared/{template}.cshtml`. They are rendered with an empty `HttpContext`, so there's no request, user or URL information available.
- All rendered outputs (subject, HTML, text, file name, header, footer, SMS) are trimmed.
- Missing optional templates are silently ignored: the email text template, the PDF header/footer templates and the SMS template. For SMS this means an **empty** message is sent if the template is missing or fails.
- The PDF renderers write the rendered header/footer HTML into the `PdfOptions` instance you pass in; don't reuse one instance for different templates.
- `<eimg>` only embeds application-relative URLs (`~/...`), reads them from `wwwroot` relative to the current working directory, and uses the MIME type `image/svg+xml` for `.svg` and `image/gif` for all other files. If embedding fails, the `src` is left unchanged.
