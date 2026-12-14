# Adliance.AspNetCore.Buddy.Email.Mailjet

Implements the Buddy `IEmailer` abstraction for [Mailjet](https://www.mailjet.com), sending transactional emails through the
Mailjet Send API v3.1 with the official `Mailjet.Api` client. Includes an optional ASP.NET Core health check.

## Installation

```shell
dotnet add package Adliance.AspNetCore.Buddy.Email.Mailjet
```

Target framework: net8.0. Depends on: `Adliance.AspNetCore.Buddy.Abstractions`, `Mailjet.Api`, framework reference `Microsoft.AspNetCore.App`.

## Setup

### Register the emailer

```csharp
using Adliance.AspNetCore.Buddy.Abstractions.Extensions;
using Adliance.AspNetCore.Buddy.Email.Mailjet.Extensions;

builder.Services.AddBuddy()
    .AddMailjet(
        builder.Configuration.GetSection("Email"),
        builder.Configuration.GetSection("Mailjet"));
```

Overloads of `AddMailjet`:

- `(IConfigurationSection emailConfigurationSection, IConfigurationSection mailjetConfigurationSection)`: binds both sections and
  registers everything. Throws `System.Exception` if a section is missing or empty.
- `(IEmailConfiguration emailConfiguration, IMailjetConfiguration mailjetConfiguration)`: registers the given instances as singletons
  plus the emailer.
- `()`: registers only `MailjetEmailer` as transient `IEmailer`; register `IEmailConfiguration` and `IMailjetConfiguration` yourself.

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
  "Mailjet": {
    "PublicApiKey": "your-api-key",
    "PrivateApiKey": "your-secret-key",
    "Campaign": "my-application"
  }
}
```

The API key pair is shown in the Mailjet account settings ("API Key Management"). The sender address must be a validated sender or
domain in Mailjet.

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

`Mailjet` section (any name; bound to `DefaultMailjetConfiguration`):

| Key | Type | Default | Description |
|---|---|---|---|
| `PublicApiKey` | string | `""` | Mailjet API key. |
| `PrivateApiKey` | string | `""` | Mailjet secret key. |
| `Campaign` | string | `""` | Campaign name (`CustomCampaign`) attached to every email, for grouping in the Mailjet statistics. |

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

With Mailjet the Reply-To header gets `ReplyToName`, but the address of the sender (`EmailAddress`), not `ReplyToEmailAddress`; see Notes.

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

### Health check

```csharp
using Adliance.AspNetCore.Buddy.Email.Mailjet.Extensions;

builder.Services.AddHealthChecks().AddMailjetCheck(); // registered as "Mailjet"
app.MapHealthChecks("/health");
```

The check sends a test email in Mailjet sandbox mode (validated, never delivered) with the configured sender, so it also detects
invalid credentials and unverified senders. It needs the registrations from `AddMailjet(...)`.

## API overview

From this package:

- `Adliance.AspNetCore.Buddy.Email.Mailjet.MailjetEmailer`: the `IEmailer` implementation for Mailjet.
- `IMailjetConfiguration` / `DefaultMailjetConfiguration`: API key pair and campaign.
- `MailjetHealthCheck`: `IHealthCheck` that sends a sandbox test email.
- `Extensions.BuddyServiceCollectionExtensions.AddMailjet(...)`: DI registration (3 overloads).
- `Extensions.HealthChecksBuilderExtensions.AddMailjetCheck()`: registers the health check.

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
- The configuration objects are registered as singletons (`IEmailConfiguration`, `IMailjetConfiguration`) and are not reloaded when the
  configuration changes. Inject the interfaces directly; `IOptions<IEmailConfiguration>` (also registered by the
  `IConfigurationSection` overloads) cannot be resolved, because the options type is an interface.
- The package has a framework reference to `Microsoft.AspNetCore.App`, so it can only be used in ASP.NET Core applications (or
  projects that reference that shared framework).

### Mailjet specifics

- Reply-To: if the sender has a `ReplyToEmailAddress` (for the default sender: `ReplyToAddress` is set), the Reply-To header is set
  to the `ReplyToName` together with the **sender** address. The reply-to address itself is currently not sent to Mailjet, so
  replies go to the sender address. The other Buddy email packages use the reply-to address.
- Sender and recipient names are only sent if they are not empty.
- Errors reported by the Mailjet client are wrapped in `System.Exception("Sending email via MailJet failed: ...")` with the original
  exception as inner exception.
- The health check ignores `Disable` and `RedirectAllEmailsTo` and makes one Mailjet API call per check run; it logs the exception and
  returns `Unhealthy` instead of throwing.
- A new `MailjetClient` is created for every email.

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
