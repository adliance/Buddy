# Adliance.AspNetCore.Buddy.Email.Smtp

Implements the Buddy `IEmailer` abstraction for any SMTP server, built on [MailKit](https://github.com/jstedfast/MailKit)
and MimeKit.

## Installation

```shell
dotnet add package Adliance.AspNetCore.Buddy.Email.Smtp
```

Target framework: net8.0. Depends on: `Adliance.AspNetCore.Buddy.Abstractions`, `MailKit`, framework reference `Microsoft.AspNetCore.App`.

## Setup

### Register the emailer

```csharp
using Adliance.AspNetCore.Buddy.Abstractions.Extensions;
using Adliance.AspNetCore.Buddy.Email.Smtp.Extensions;

builder.Services.AddBuddy()
    .AddSmtp(
        builder.Configuration.GetSection("Email"),
        builder.Configuration.GetSection("Smtp"));
```

Overloads of `AddSmtp`:

- `(IConfigurationSection emailConfigurationSection, IConfigurationSection smtpConfigurationSection)`: binds both sections and
  registers everything. Throws `ArgumentNullException` if a section is missing or empty.
- `(IEmailConfiguration emailConfiguration, ISmtpConfiguration smtpConfiguration)`: registers the given instances as singletons plus
  the emailer.
- `()`: registers only `SmtpEmailer` as transient `IEmailer`; register `IEmailConfiguration` and `ISmtpConfiguration` yourself.

### Configuration (appsettings.json)

Add both sections to the configuration of your project:

```json
{
  "Email": {
    "SenderName": "Example",
    "SenderAddress": "noreply@example.com",
    "ReplyToAddress": "office@example.com",
    "RedirectAllEmailsTo": "",
    "SubjectPrefix": "",
    "SubjectPostfix": "",
    "Disable": false
  },
  "Smtp": {
    "Host": "smtp.example.com",
    "Port": 587,
    "UserName": "smtp-user",
    "Password": "smtp-password"
  }
}
```
```

`Email` section (shared by all Buddy email packages, bound to `DefaultEmailConfiguration`):

| Key | Type | Default | Description |
|---|---|---|---|
| `SenderName` | string | `""` | Display name of the default sender (also its Reply-To name). |
| `SenderAddress` | string | `""` | Address of the default sender, used whenever no explicit sender is passed. |
| `ReplyToAddress` | string | `""` | Default Reply-To address. If empty, no Reply-To header is set. |
| `RedirectAllEmailsTo` | string | `""` | If set, the address of every To, CC and BCC recipient is replaced with this address (names are kept). Meant for test and staging systems. |
| `SubjectPrefix` | string | `""` | Text prepended verbatim (not trimmed) to every subject. |
| `SubjectPostfix` | string | `""` | Text appended verbatim (not trimmed) to every subject. |
| `Disable` | bool | `false` | If `true`, every `Send` call returns immediately and nothing is sent (no validation, no network call). |

`Smtp` section (any name; bound to `DefaultSmtpConfiguration`):

| Key | Type | Default | Description |
|---|---|---|---|
| `Host` | string | `""` | Host name or IP address of the SMTP server. |
| `Port` | int | `25` | TCP port. Port 465 uses implicit TLS; any other port uses STARTTLS if the server offers it, otherwise an unencrypted connection. |
| `UserName` | string? | `null` | User name for SMTP authentication. |
| `Password` | string? | `null` | Password for SMTP authentication. Authentication only happens if both `UserName` and `Password` are set. |

## Usage

Inject `IEmailer` (namespace `Adliance.AspNetCore.Buddy.Abstractions`). All `Send` overloads come from `EmailerBase` in the
Abstractions package, so they work the same for every Buddy email provider.

### Send a simple email

The sender, Reply-To and subject prefix/postfix come from the `Email` section:

```csharp
await emailer.Send("jane@example.com", "Hello", "<p>Hello <b>Jane</b>!</p>", "Hello Jane!");
```

### Several recipients, CC/BCC and attachments

```csharp
using Adliance.AspNetCore.Buddy.Abstractions;

public record FileAttachment(string Filename, byte[] Bytes) : IEmailAttachment;

public class InvoiceMailer(IEmailer emailer)
{
    public async Task SendInvoice(string customerName, string customerAddress, byte[] pdf)
    {
        var email = new SendableEmail(
            sender: null, // null = SenderName/SenderAddress/ReplyToAddress from the "Email" section
            to: [new EmailRecipient { Name = customerName, EmailAddress = customerAddress }],
            cc: [],
            bcc: [new EmailRecipient { EmailAddress = "archive@example.com" }],
            subject: "Your invoice",
            htmlBody: "<p>Please find your invoice attached.</p>",
            textBody: "Please find your invoice attached.",
            attachments: [new FileAttachment("invoice.pdf", pdf)]);

        await emailer.Send(email);
    }
}
```

The MIME type of an attachment is derived from its file extension (fallback `application/octet-stream`).

### Custom sender

```csharp
var sender = new EmailSender
{
    Name = "Example Support",
    EmailAddress = "support@example.com",
    ReplyToEmailAddress = "helpdesk@example.com",
    ReplyToName = "Example Helpdesk"
};

await emailer.Send(
    sender,
    [new EmailRecipient { Name = "Jane Doe", EmailAddress = "jane@example.com" }],
    "Your ticket #42",
    "<p>We are on it.</p>",
    null);
```

### Fire-and-forget

Every `Send` overload also exists with a leading `Action<Exception?> onCompleted` parameter. These return immediately, send on a
thread-pool thread and call the callback with `null` on success or with the exception on failure:

```csharp
emailer.Send(
    exception =>
    {
        if (exception != null)
        {
            logger.LogError(exception, "Sending the welcome email failed.");
        }
    },
    "jane@example.com",
    "Welcome",
    "<p>Welcome!</p>",
    "Welcome!");
```

The callback may run after the current request has ended, so don't use scoped services (e.g. a `DbContext`) in it.

## API overview

From this package:

- `Adliance.AspNetCore.Buddy.Email.Smtp.SmtpEmailer`: the `IEmailer` implementation for SMTP.
- `ISmtpConfiguration` / `DefaultSmtpConfiguration`: host, port and credentials.
- `Extensions.BuddyServiceCollectionExtensions.AddSmtp(...)`: DI registration (3 overloads).

From the `Adliance.AspNetCore.Buddy.Abstractions` dependency:

- `IEmailer`: the provider-independent sending contract (`Send(SendableEmail)` plus convenience and fire-and-forget overloads).
- `EmailerBase`: base class of all Buddy emailers; applies `Disable`, `RedirectAllEmailsTo` and subject prefix/postfix.
- `SendableEmail`: a complete email (sender, To/CC/BCC, subject, HTML/text body, attachments).
- `EmailSender` / `IEmailSender`, `EmailRecipient` / `IEmailRecipient`, `IEmailAttachment`: the parts of an email.
- `DefaultEmailConfiguration` / `IEmailConfiguration`: the `Email` section.
- `Extensions.ServiceCollectionExtensions.AddBuddy()`: entry point for all Buddy registrations.

## Notes

- `Send` throws `System.Exception("Not a single recipient specified.")` if there is no To recipient. With `Disable = true` nothing
  is checked.
- `RedirectAllEmailsTo` overwrites `EmailAddress` on the recipient objects you pass in. Don't reuse those objects after sending if
  you need the original addresses.
- The emailer is registered as transient `IEmailer` and holds no state, so it is safe to use concurrently. Only one `IEmailer` can be
  active: if several Buddy email packages are registered, the last registration wins.
- The configuration objects are registered as singletons (`IEmailConfiguration`, `ISmtpConfiguration`) and are not reloaded when the
  configuration changes. Inject the interfaces directly; `IOptions<IEmailConfiguration>` (also registered by the
  `IConfigurationSection` overloads) cannot be resolved, because the options type is an interface.
- The package has a framework reference to `Microsoft.AspNetCore.App`, so it can only be used in ASP.NET Core applications (or
  projects that reference that shared framework).

### SMTP specifics

- TLS is chosen automatically by MailKit (`SecureSocketOptions.Auto`): implicit TLS on port 465, STARTTLS when offered on other
  ports, otherwise no encryption. There is no setting to enforce TLS or to accept invalid certificates.
- Authentication only happens if both `UserName` and `Password` are set (not empty or whitespace). If only one of them is set, the
  emailer connects without authentication.
- Every email opens its own SMTP connection (connect, authenticate, send, disconnect); there is no connection pooling. MailKit's
  default timeout applies.
- Sender, Reply-To and recipients without a name get their address as display name.
- Errors are wrapped in `System.Exception("Sending email via SMTP failed. ...")` with the MailKit exception as inner exception.
- There is no health check in this package.

### Comparison with the other Buddy email packages

`Disable`, `RedirectAllEmailsTo` and `SubjectPrefix`/`SubjectPostfix` are handled by `EmailerBase` and work the same everywhere. The
providers differ in these points:

| | AzureCommunicationServices | Mailjet | SendGrid | Smtp |
|---|---|---|---|---|
| Transport | ACS Email REST API | Mailjet Send API v3.1 | SendGrid v3 Mail Send API | SMTP via MailKit |
| Target framework | net10.0 | net8.0 | net8.0 | net8.0 |
| Registration from `IConfigurationSection` | yes | yes | no, pass instances | yes |
| Health check | no | `AddMailjetCheck()` | `AddSendgridCheck()` | no |
| Sender display name | ignored, ACS uses the name configured in Azure | sent if not empty | sent as is | sent; empty name falls back to the address |
| Recipient without name | address used as display name | address only | address only | address used as display name |
| Reply-To | reply-to address and name (name falls back to the address) | sender address with the reply-to name (see Mailjet notes) | reply-to address, no name | reply-to address and name (name falls back to the address) |
| Attachments | yes | yes | yes | yes |
| Per-message extras | `UserEngagementTrackingDisabled` | `Campaign` | `SendgridLabel` as category | none |
| `Send` completes when | ACS reports the operation as completed (polling) | Mailjet accepted the request | SendGrid answered HTTP 202 | the SMTP server accepted the message |
| Failure | `Exception`, inner exception from the Azure SDK | `Exception`, inner exception from the Mailjet client | `Exception` with status code and response body | `Exception`, inner exception from MailKit |
| Redirect with several recipients | each recipient entry is sent to the redirect address | each recipient entry is sent to the redirect address | request is rejected (duplicate addresses), use a single recipient | each recipient entry is sent to the redirect address |
