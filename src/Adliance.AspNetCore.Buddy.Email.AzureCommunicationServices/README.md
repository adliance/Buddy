# Adliance.AspNetCore.Buddy.Email.AzureCommunicationServices

The Azure Communication Buddy makes sending E-Mail easy. It implements the Buddy `IEmailer` abstraction on top of the
Email service of Azure Communication Services (ACS), using the `Azure.Communication.Email` SDK. Find more detailed information about
setting up the Azure resources on the
[Azure website](https://learn.microsoft.com/en-us/azure/communication-services/concepts/email/prepare-email-communication-resource).

## Installation

```shell
dotnet add package Adliance.AspNetCore.Buddy.Email.AzureCommunicationServices
```

Target framework: net10.0. Depends on: `Adliance.AspNetCore.Buddy.Abstractions`, `Azure.Communication.Email`, framework reference `Microsoft.AspNetCore.App`.

## Setup

### Register the emailer

The `IBuddyServiceCollection` returned by `AddBuddy()` (package `Adliance.AspNetCore.Buddy.Abstractions`) offers the
`AddAzureCommunicationEmail` extensions to add the E-Mail services:

```csharp
using Adliance.AspNetCore.Buddy.Abstractions.Extensions;
using Adliance.AspNetCore.Buddy.Email.AzureCommunicationServices.Extensions;

builder.Services.AddBuddy()
    .AddAzureCommunicationEmail(
        builder.Configuration.GetSection("Email"),
        builder.Configuration.GetSection("AzureCommunicationEmail"));
```

Overloads of `AddAzureCommunicationEmail`:

- `(IConfigurationSection emailConfigurationSection, IConfigurationSection azureCommunicationConfigurationSection)`: binds both
  sections and registers everything. Throws `System.Exception` if a section is missing or empty.
- `(IEmailConfiguration emailConfiguration, IAzureCommunicationConfiguration azureCommunicationConfiguration)`: registers the given
  instances as singletons plus the emailer.
- `()`: registers only `AzureCommunicationEmailer` as transient `IEmailer`; register `IEmailConfiguration` and
  `IAzureCommunicationConfiguration` yourself.

### Configuration (appsettings.json)

Add a section in the configuration of your project and add the following configuration:

```json
{
  "Email": {
    "SenderName": "unused (always taken from config in Azure)",
    "SenderAddress": "DoNotReply@example.com",
    "ReplyToAddress": "reply@example.com",
    "RedirectAllEmailsTo": "",
    "SubjectPrefix": "",
    "SubjectPostfix": "",
    "Disable": false
  },
  "AzureCommunicationEmail": {
    "Endpoint": "https://<your-communication-service-name>.<region>.communication.azure.com/",
    "AccessKey": "your-access-key",
    "UserEngagementTrackingDisabled": true
  }
}
```

Look up your endpoint and access key in your Azure portal (Communication Services resource, "Keys").

`Email` section (shared by all Buddy email packages, bound to `DefaultEmailConfiguration`):

| Key | Type | Default | Description |
|---|---|---|---|
| `SenderName` | string | `""` | Display name of the default sender (also its Reply-To name). Ignored by this package, see Notes. |
| `SenderAddress` | string | `""` | Address of the default sender, used whenever no explicit sender is passed. |
| `ReplyToAddress` | string | `""` | Default Reply-To address. If empty, no Reply-To header is set. |
| `RedirectAllEmailsTo` | string | `""` | If set, the address of every To, CC and BCC recipient is replaced with this address (names are kept). Meant for test and staging systems. |
| `SubjectPrefix` | string | `""` | Text prepended verbatim (not trimmed) to every subject. |
| `SubjectPostfix` | string | `""` | Text appended verbatim (not trimmed) to every subject. |
| `Disable` | bool | `false` | If `true`, every `Send` call returns immediately and nothing is sent (no validation, no network call). |

`AzureCommunicationEmail` section (any name; bound to `DefaultAzureCommunicationConfiguration`):

| Key | Type | Default | Description |
|---|---|---|---|
| `Endpoint` | string | `""` | Endpoint URL of the Communication Services resource. Must be an absolute URI. |
| `AccessKey` | string | `""` | Access key of the Communication Services resource. |
| `UserEngagementTrackingDisabled` | bool | `true` | Disables open/click tracking for the sent emails. Tracking must also be enabled on the email domain in Azure for `false` to have an effect. |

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

With ACS only `EmailAddress`, `ReplyToEmailAddress` and `ReplyToName` of the sender are used; `Name` is ignored.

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

### Without dependency injection

```csharp
IEmailer emailer = new AzureCommunicationEmailer(azureCommunicationConfig, emailConfig);
await emailer.Send("jane@example.com",
    "Descriptive subject line",
    "This is the <b>HTML</b> body.",
    "This is the plain-text body.");
```

## API overview

From this package:

- `Adliance.AspNetCore.Buddy.Email.AzureCommunicationServices.AzureCommunicationEmailer`: the `IEmailer` implementation for ACS.
- `IAzureCommunicationConfiguration` / `DefaultAzureCommunicationConfiguration`: ACS endpoint, access key and tracking setting.
- `Extensions.BuddyServiceCollectionExtensions.AddAzureCommunicationEmail(...)`: DI registration (3 overloads).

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
- The configuration objects are registered as singletons (`IEmailConfiguration`, `IAzureCommunicationConfiguration`) and are not reloaded when the
  configuration changes. Inject the interfaces directly; `IOptions<IEmailConfiguration>` (also registered by the
  `IConfigurationSection` overloads) cannot be resolved, because the options type is an interface.
- The package has a framework reference to `Microsoft.AspNetCore.App`, so it can only be used in ASP.NET Core applications (or
  projects that reference that shared framework).

### Azure Communication Services specifics

- The sender address must be a "MailFrom" address of an email domain that is connected to the Communication Services resource.
  The sender display name always comes from that configuration in Azure; `SenderName` and `EmailSender.Name` are ignored.
- `Send` waits until ACS reports the send operation as completed, which polls the service and can take a few seconds. Use the
  fire-and-forget overloads if the caller must not wait.
- Errors are wrapped in `System.Exception("Sending email via Azure Communication Services failed: ...")` with the Azure SDK exception
  as inner exception. An invalid `Endpoint` or an empty `AccessKey` throw (`UriFormatException`/`ArgumentException`, not wrapped) on
  the first send, not at registration.
- `UserEngagementTrackingDisabled` defaults to `true` when the key is missing in the configuration.
- A new `EmailClient` is created for every email.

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
