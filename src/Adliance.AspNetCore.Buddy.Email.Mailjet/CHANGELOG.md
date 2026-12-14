# Changelog

All notable changes to **Adliance.AspNetCore.Buddy.Email.Mailjet** are documented in this file, newest first.

Versions are `<major>.<minor>.<patch>.<build>`; the build number is assigned by CI on every release, so one
section covers a range of builds. Versions and dates are taken from nuget.org.

## Unreleased

### Added
- XML documentation for all public types and members is included in the package.
- A README with setup, configuration reference, usage examples and a comparison with the other Buddy email packages is included in the package.
- This CHANGELOG is included in the package.

## 8.2.0.x (8.2.0.1 – 8.2.0.19, 2025-12-12 – 2026-12-02)

Target framework: net8.0

This version line moves the emailer onto `EmailerBase` from `Adliance.AspNetCore.Buddy.Abstractions` 8.2. All `Send` overloads
are now implemented by `EmailerBase`; the emailer only implements the provider-specific `SendInternal`.

### Breaking
- Recipient validation changed: a blank recipient address no longer throws `ArgumentOutOfRangeException`. Instead `Send` throws
  `System.Exception("Not a single recipient specified.")` if the To list is empty; blank addresses are passed on to the provider.
  (8.2.0.1, 2025-12-12)
- `RedirectAllEmailsTo` now also redirects CC and BCC recipients, keeps the recipient display names, and does so by overwriting
  `EmailAddress` on the recipient objects that are passed in. (8.2.0.1, 2025-12-12)
- `SubjectPrefix` + subject + `SubjectPostfix` is no longer trimmed. (8.2.0.1, 2025-12-12)
- The fire-and-forget methods `SendNonBlocking(...)` are renamed to `Send(Action<Exception?> onCompleted, ...)`, and the helper
  class `EmailSenderRecipient` is replaced by `EmailSender` and `EmailRecipient` (Abstractions 8.2.0.17). (8.2.0.13, 2026-08-24)
- Reply-To: the header now uses the sender address together with the reply-to name; the configured `ReplyToAddress` (or
  `IEmailSender.ReplyToEmailAddress`) is no longer sent to Mailjet, so replies go to the sender address. It is only set if a
  reply-to address is given. (8.2.0.1, 2025-12-12)

### Added
- Several recipients plus CC and BCC: `Send(IEmailSender sender, IEmailRecipient[] to, IEmailRecipient[] cc, IEmailRecipient[] bcc, ...)`,
  `Send(IEmailSender sender, IEmailRecipient[] to, ...)` and `Send(IEmailRecipient[] to, ...)`. (8.2.0.1, 2025-12-12)
- `Send(IEmailRecipient[] to, IEmailRecipient[] cc, IEmailRecipient[] bcc, ...)` that uses the sender from the configuration.
  (8.2.0.2, 2025-12-17)
- Fire-and-forget overloads for every `Send` method, taking an `Action<Exception?>` callback (then named `SendNonBlocking`).
  (8.2.0.12, 2026-06-29)
- `Send(SendableEmail email)` and `Send(Action<Exception?> onCompleted, SendableEmail email)`; all other overloads now create a
  `SendableEmail`. (8.2.0.13, 2026-08-24)
- CC and BCC recipients are sent to Mailjet. (8.2.0.1, 2025-12-12)

### Changed
- `Disable` is now checked first, so a disabled emailer accepts any input without validating it. (8.2.0.1, 2025-12-12)
- The sender name is only sent if it is not empty. (8.2.0.1, 2025-12-12)

### Dependencies
- `Mailjet.Api` 3.0.0 → 4.0.0 (8.2.0.6, 2026-03-31) → 4.0.1 (8.2.0.13, 2026-08-24) → 4.1.0 (8.2.0.17, 2026-11-26).
- Microsoft.Extensions.DependencyInjection.Abstractions 11.0.0, which officially supports only net10.0 and later and causes a build
  warning in net8.0 projects. (8.2.0.19, 2026-12-02)
- Regular dependency updates (`Adliance.AspNetCore.Buddy.Abstractions` 8.2.0.7 → 8.2.0.20).

## 8.0.0.x (8.0.0.2 – 8.0.0.23, 2024-03-15 – 2025-06-23)

Target framework: net8.0

### Breaking
- Requires .NET 8. (8.0.0.2, 2024-03-15)

### Added
- `SubjectPrefix` and `SubjectPostfix` in the `Email` section are added to every subject (the result was trimmed). (8.0.0.21, 2025-06-23)

### Dependencies
- `Adliance.AspNetCore.Buddy.Abstractions` is referenced as a separately published package from 2024-07-02 on; regular dependency updates.

## 7.0.0.x (7.0.0.6 – 7.0.0.20, 2022-11-27 – 2023-11-23)

Target framework: net7.0

### Breaking
- Requires .NET 7. (7.0.0.6, 2022-11-27)

### Changed
- `AddMailjet(IConfigurationSection, IConfigurationSection)` throws `System.Exception("Unable to load ... configuration from <path>.")`
  if a section cannot be bound, instead of registering `null`. (7.0.0.6, 2022-11-27)
- The send error message is now `Sending email via MailJet failed: <message>`. (7.0.0.6, 2022-11-27)

## 6.0.x (6.0.1 – 6.0.16, 2022-06-08 – 2022-11-16)

Target frameworks: netstandard2.1 (6.0.1 – 6.0.3), net6.0 (from 6.0.4)

### Breaking
- Requires .NET 6. (6.0.4, 2022-06-20)

### Added
- `Send(senderName, senderAddress, replyTo, recipientName, recipientAddress, subject, htmlBody, textBody, attachments)` to override
  the sender and set a recipient name. (6.0.4, 2022-06-20)
- `Disable` and `RedirectAllEmailsTo` from the `Email` section are honored. (6.0.14, 2022-11-16)

### Dependencies
- `Mailjet.Api` 2.0.x → 3.0.0. (6.0.7, 2022-07-10)
- Regular dependency updates.

## 5.x (5.0.2 – 5.4.13, 2020-11-19 – 2022-05-30)

Target framework: netstandard2.1

### Added
- Parameterless `AddMailjet()` that registers only the emailer. (5.1.1, 2020-12-01)

### Changed
- Sending uses the typed transactional email client of `Mailjet.Api` (Send API v3.1). (5.2.2, 2021-03-03)

## 4.0.x (4.0.5 – 4.0.10, 2020-09-13 – 2020-09-21)

Target framework: netstandard2.1

### Breaking
- The `Email` configuration keys were renamed from `EmailSenderName`, `EmailSenderAddress`, `EmailReplyToAddress` to `SenderName`,
  `SenderAddress`, `ReplyToAddress`. (4.0.7, 2020-09-20)

### Added
- Initial release: `MailjetEmailer`, `IMailjetConfiguration`, `MailjetHealthCheck` with `AddMailjetCheck()`, and `AddMailjet(...)`.
  (4.0.5, 2020-09-13)
- `AddMailjet(IConfigurationSection, IConfigurationSection)` and `DefaultMailjetConfiguration`. (4.0.7, 2020-09-20)
