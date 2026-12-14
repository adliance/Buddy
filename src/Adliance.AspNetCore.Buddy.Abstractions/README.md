# Adliance.AspNetCore.Buddy.Abstractions

Shared contracts for the Adliance Buddy libraries: the `IEmailer` and `ISmser` interfaces, the email model types
(`SendableEmail`, `IEmailSender`, `IEmailRecipient`, `IEmailAttachment`), the provider-independent `IEmailConfiguration`,
the `EmailerBase` class that all email providers derive from, and the `AddBuddy()` entry point that the other Buddy
packages hang their DI registrations on. You normally reference this package transitively through a provider package
(e.g. `Adliance.AspNetCore.Buddy.Email.Smtp`); reference it directly when your code should only depend on the interfaces
or when you write your own provider.

## Installation

```
dotnet add package Adliance.AspNetCore.Buddy.Abstractions
```

Target framework: `net8.0`. Depends on: `Microsoft.Extensions.DependencyInjection.Abstractions` (11.0.0 since 8.2.0.21).

## Setup

This package registers nothing by itself. `AddBuddy()` (namespace `Adliance.AspNetCore.Buddy.Abstractions.Extensions`)
returns an `IBuddyServiceCollection` on which the provider packages' extension methods are chained:

```csharp
using Adliance.AspNetCore.Buddy.Abstractions.Extensions;
using Adliance.AspNetCore.Buddy.Email.Smtp.Extensions;   // from Adliance.AspNetCore.Buddy.Email.Smtp
using Adliance.AspNetCore.Buddy.Sms.Twilio.Extensions;   // from Adliance.AspNetCore.Buddy.Sms.Twilio

builder.Services.AddBuddy()
    .AddSmtp(builder.Configuration.GetSection("Email"), builder.Configuration.GetSection("Smtp"))
    .AddTwilio(builder.Configuration.GetSection("Twilio"));
```

Packages that extend `IBuddyServiceCollection`: `Email.Smtp` (`AddSmtp`), `Email.SendGrid` (`AddSendGrid`),
`Email.Mailjet` (`AddMailjet`), `Email.AzureCommunicationServices` (`AddAzureCommunicationEmail`), `Sms.Twilio` (`AddTwilio`),
`Storage` (`AddStorage`, `AddAzureStorage`, `AddLocalStorage`), `Template.Razor` (`AddRazorTemplater`, `AddRazorEmailRenderer`, ...),
`Pdf` (`AddPdf`).

### Email configuration (appsettings.json)

The email provider packages bind the email section to `DefaultEmailConfiguration`, so the keys are the property names of
`IEmailConfiguration`. The section name is your choice; it is the one you pass to `AddSmtp(...)`, `AddMailjet(...)`, etc.

```json
{
  "Email": {
    "SenderName": "My App",
    "SenderAddress": "noreply@example.com",
    "ReplyToAddress": "support@example.com",
    "RedirectAllEmailsTo": "",
    "SubjectPrefix": "",
    "SubjectPostfix": "",
    "Disable": false
  }
}
```

| Key | Type | Default | Meaning |
|---|---|---|---|
| `SenderName` | string | `""` | Display name of the default sender (also used as reply-to name). |
| `SenderAddress` | string | `""` | "From" address used when no explicit sender is passed. |
| `ReplyToAddress` | string | `""` | "Reply-To" address used when no explicit sender is passed. |
| `RedirectAllEmailsTo` | string | `""` | If set, every To/CC/BCC address is replaced by this address (test/staging). |
| `SubjectPrefix` | string? | `""` | Prepended verbatim to every subject. |
| `SubjectPostfix` | string? | `""` | Appended verbatim to every subject. |
| `Disable` | bool | `false` | If `true`, emails are silently discarded. |

## Usage

### Sending email

Inject `IEmailer` (registered by one of the email provider packages):

```csharp
using Adliance.AspNetCore.Buddy.Abstractions;

public class InvoiceMailer(IEmailer emailer)
{
    public async Task SendInvoice(byte[] pdf)
    {
        // sender from IEmailConfiguration, one recipient, no CC/BCC
        await emailer.Send(
            [new EmailRecipient { Name = "Jane Doe", EmailAddress = "jane@example.com" }],
            "Your invoice",
            "<p>Please find your invoice attached.</p>",
            "Please find your invoice attached.",
            new PdfAttachment("invoice.pdf", pdf));

        // explicit sender, To + CC + BCC, via SendableEmail
        var email = new SendableEmail(
            new EmailSender { Name = "Billing", EmailAddress = "billing@example.com", ReplyToEmailAddress = "support@example.com" },
            [new EmailRecipient { EmailAddress = "jane@example.com" }],
            [new EmailRecipient { EmailAddress = "accounting@example.com" }],
            [],
            "Your invoice",
            "<p>...</p>",
            null,
            []);
        await emailer.Send(email);

        // fire-and-forget: returns immediately, the callback receives null on success or the exception
        emailer.Send(ex => { if (ex != null) Console.WriteLine(ex); }, "jane@example.com", "Hi", "<p>Hi</p>", "Hi");
    }
}

// IEmailAttachment has no implementation in this package; a record is enough.
public record PdfAttachment(string Filename, byte[] Bytes) : IEmailAttachment;
```

### Sending SMS

```csharp
public class Notifier(ISmser smser)
{
    public Task Notify() => smser.SendAsync("+436641234567", "Your order has shipped.");
}
```

### Writing your own email provider

Derive from `EmailerBase` and implement only `SendInternal`. The base class implements every `IEmailer` overload and
applies `IEmailConfiguration` before `SendInternal` is called.

```csharp
public class ConsoleEmailer(IEmailConfiguration config) : EmailerBase(config)
{
    protected override Task SendInternal(IEmailSender sender, IEmailRecipient[] to, IEmailRecipient[] cc, IEmailRecipient[] bcc,
        string subject, string htmlBody, string? textBody, params IEmailAttachment[] attachments)
    {
        Console.WriteLine($"{sender.EmailAddress} -> {string.Join(", ", to.Select(x => x.EmailAddress))}: {subject}");
        return Task.CompletedTask;
    }
}

builder.Services.AddSingleton<IEmailConfiguration>(new DefaultEmailConfiguration { SenderAddress = "noreply@example.com" });
builder.Services.AddTransient<IEmailer, ConsoleEmailer>();
```

## API overview

Namespace `Adliance.AspNetCore.Buddy.Abstractions`:

- **Email**
  - `IEmailer`: send email; async `Send(...)` overloads returning `Task` and fire-and-forget `Send(Action<Exception?> onCompleted, ...)` overloads.
  - `EmailerBase`: abstract base class implementing `IEmailer`; providers implement `SendInternal`.
  - `SendableEmail`: immutable email (sender, To/CC/BCC, subject, HTML/text body, attachments).
  - `IEmailSender` / `EmailSender`: "From" name/address and optional reply-to.
  - `IEmailRecipient` / `EmailRecipient`: recipient name and address.
  - `IEmailAttachment`: file name and bytes of an attachment (no implementation shipped).
  - `IEmailConfiguration` / `DefaultEmailConfiguration`: default sender, redirect, subject prefix/postfix, disable switch.
- **SMS**
  - `ISmser`: `SendAsync(recipient, text)`.
- **Dependency injection**
  - `IBuddyServiceCollection` / `BuddyServiceCollection`: wrapper around `IServiceCollection` that the Buddy packages extend.
  - `Extensions.ServiceCollectionExtensions.AddBuddy()`: entry point returning an `IBuddyServiceCollection`.

## Notes

- **Redirect mutates your objects.** With `RedirectAllEmailsTo` set, `EmailerBase` overwrites `EmailAddress` on the
  `IEmailRecipient` instances you passed in. Don't reuse those instances afterwards if you rely on the original address.
- **No recipient throws.** Sending with an empty To list throws a plain `System.Exception` ("Not a single recipient specified.").
  CC/BCC alone are not enough. When `Disable` is `true`, nothing is validated and the call succeeds.
- **Subject prefix/postfix** are concatenated without a separator; include the space yourself (e.g. `"[TEST] "`).
- **Fire-and-forget overloads** never throw to the caller. The work runs on the thread pool, so the callback runs on a
  thread-pool thread, possibly after the HTTP request has ended. Don't use request-scoped services in it.
- `IStorage` used to live in this package. Since 8.0.0.18 it is in `Adliance.AspNetCore.Buddy.Storage`
  (namespace `Adliance.AspNetCore.Buddy.Storage`).
- Since 8.2.0.21 the package depends on `Microsoft.Extensions.DependencyInjection.Abstractions` 11.0.0. On `net8.0` this
  causes an "unsupported target framework" build warning in consuming projects, which you can suppress with
  `<SuppressTfmSupportBuildWarnings>true</SuppressTfmSupportBuildWarnings>`.
