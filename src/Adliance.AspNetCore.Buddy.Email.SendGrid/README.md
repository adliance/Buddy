# Adliance.AspNetCore.Buddy.Email.SendGrid

Implements the Buddy `IEmailer` abstraction for [SendGrid](https://sendgrid.com), sending emails through the SendGrid v3 Mail
Send API with the official `SendGrid` client. Includes an optional ASP.NET Core health check.

## Installation

```shell
dotnet add package Adliance.AspNetCore.Buddy.Email.SendGrid
```

Target framework: net8.0. Depends on: `Adliance.AspNetCore.Buddy.Abstractions`, `SendGrid`, framework reference `Microsoft.AspNetCore.App`.

## Setup

### Register the emailer

This package has a single registration method that takes configuration instances. There is no `IConfigurationSection`
overload and no default implementation of `ISendgridConfiguration`, so add a small class and bind it yourself:

```csharp
using Adliance.AspNetCore.Buddy.Abstractions;
using Adliance.AspNetCore.Buddy.Abstractions.Extensions;
using Adliance.AspNetCore.Buddy.Email.SendGrid;
using Adliance.AspNetCore.Buddy.Email.SendGrid.Extensions;

var emailConfig = builder.Configuration.GetSection("Email").Get<DefaultEmailConfiguration>()
    ?? throw new InvalidOperationException("Missing configuration section 'Email'.");
var sendgridConfig = builder.Configuration.GetSection("SendGrid").Get<SendgridConfiguration>()
    ?? throw new InvalidOperationException("Missing configuration section 'SendGrid'.");

builder.Services.AddBuddy().AddSendGrid(emailConfig, sendgridConfig);

public class SendgridConfiguration : ISendgridConfiguration
{
    public string SendgridSecret { get; set; } = "";
    public string SendgridLabel { get; set; } = "";
}
```

`AddSendGrid(IEmailConfiguration emailConfiguration, ISendgridConfiguration sendgridConfiguration)` registers both instances as
singletons and `SendgridEmailer` as transient `IEmailer`.

### Configuration (appsettings.json)

With the binding code above, the configuration looks like this:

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
  "SendGrid": {
    "SendgridSecret": "SG.your-api-key",
    "SendgridLabel": "my-application"
  }
}
```

The sender address must be a verified sender identity in SendGrid.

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

`ISendgridConfiguration` (your own class; the property names are the keys if you bind it like above):

| Property | Type | Default | Description |
|---|---|---|---|
| `SendgridSecret` | string | none | SendGrid API key with "Mail Send" permission. |
| `SendgridLabel` | string | none | Category attached to every message (max. 255 characters), e.g. for filtering statistics per application. |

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

With SendGrid the Reply-To header only gets `ReplyToEmailAddress`; `ReplyToName` is ignored.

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
using Adliance.AspNetCore.Buddy.Email.SendGrid.Extensions;

builder.Services.AddHealthChecks().AddSendgridCheck(); // registered as "SendGrid"
app.MapHealthChecks("/health");
```

The check sends a test message in SendGrid sandbox mode (validated, never delivered) and reports healthy if SendGrid answers HTTP 200.
It only needs the `ISendgridConfiguration` registration from `AddSendGrid(...)`.

## API overview

From this package:

- `Adliance.AspNetCore.Buddy.Email.SendGrid.SendgridEmailer`: the `IEmailer` implementation for SendGrid.
- `ISendgridConfiguration`: API key and category (implement it yourself).
- `SendgridHealthCheck`: `IHealthCheck` that sends a sandbox test message.
- `Extensions.BuddyServiceCollectionExtensions.AddSendGrid(...)`: DI registration (1 overload).
- `Extensions.HealthChecksBuilderExtensions.AddSendgridCheck()`: registers the health check.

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
- The configuration objects are registered as singletons (`IEmailConfiguration`, `ISendgridConfiguration`) and are not reloaded when the
  configuration changes. Inject the interfaces directly; `IOptions<IEmailConfiguration>` (also registered by the
  `IConfigurationSection` overloads) cannot be resolved, because the options type is an interface.
- The package has a framework reference to `Microsoft.AspNetCore.App`, so it can only be used in ASP.NET Core applications (or
  projects that reference that shared framework).

### SendGrid specifics

- All recipients go into one SendGrid personalization, so everybody receives the same message and sees the To/CC recipients.
- SendGrid rejects a request in which the same address appears more than once across To, CC and BCC. With `RedirectAllEmailsTo` set,
  all recipients get the same address, so sending to more than one recipient (including CC/BCC) fails. Use a single recipient on
  systems with redirect enabled.
- `Send` throws `System.Exception("Sending email via SendGrid failed. Status code: ... Body: ...")` if SendGrid does not answer
  HTTP 202 Accepted. Network errors from the SendGrid client are not wrapped.
- The health check uses the fixed address `name@server.com` as sender and recipient (not the configured sender), ignores `Disable`,
  makes one SendGrid API call per check run, and logs the exception and returns `Unhealthy` instead of throwing.
- A new `SendGridClient` is created for every email.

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
