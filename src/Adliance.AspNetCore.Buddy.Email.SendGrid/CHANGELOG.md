# Changelog

All notable changes to **Adliance.AspNetCore.Buddy.Email.SendGrid** are documented in this file, newest first.

Versions are `<major>.<minor>.<patch>.<build>`; the build number is assigned by CI on every release, so one
section covers a range of builds. Versions and dates are taken from nuget.org.

## Unreleased

### Added
- XML documentation for all public types and members is included in the package.
- A README with setup, configuration reference, usage examples and a comparison with the other Buddy email packages is included in the package.
- This CHANGELOG is included in the package.

## 8.2.0.x (8.2.0.1 – 8.2.0.18, 2025-12-12 – 2026-12-02)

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
  class `EmailSenderRecipient` is replaced by `EmailSender` and `EmailRecipient` (Abstractions 8.2.0.17). (8.2.0.12, 2026-08-24)

### Added
- Several recipients plus CC and BCC: `Send(IEmailSender sender, IEmailRecipient[] to, IEmailRecipient[] cc, IEmailRecipient[] bcc, ...)`,
  `Send(IEmailSender sender, IEmailRecipient[] to, ...)` and `Send(IEmailRecipient[] to, ...)`. (8.2.0.1, 2025-12-12)
- `Send(IEmailRecipient[] to, IEmailRecipient[] cc, IEmailRecipient[] bcc, ...)` that uses the sender from the configuration.
  (8.2.0.2, 2025-12-17)
- Fire-and-forget overloads for every `Send` method, taking an `Action<Exception?>` callback (then named `SendNonBlocking`).
  (8.2.0.11, 2026-06-29)
- `Send(SendableEmail email)` and `Send(Action<Exception?> onCompleted, SendableEmail email)`; all other overloads now create a
  `SendableEmail`. (8.2.0.12, 2026-08-24)
- Additional To recipients plus CC and BCC are added to the SendGrid message. (8.2.0.1, 2025-12-12)

### Changed
- `Disable` is now checked first, so a disabled emailer accepts any input without validating it. (8.2.0.1, 2025-12-12)

### Dependencies
- Microsoft.Extensions.DependencyInjection.Abstractions 11.0.0, which officially supports only net10.0 and later and causes a build
  warning in net8.0 projects. (8.2.0.18, 2026-12-02)
- Regular dependency updates (`Adliance.AspNetCore.Buddy.Abstractions` 8.2.0.7 → 8.2.0.20; `SendGrid` stays at 9.29.3).

## 8.0.0.x (8.0.0.1 – 8.0.0.17, 2024-07-02 – 2025-06-23)

Target framework: net8.0

### Breaking
- Requires .NET 8. (8.0.0.1, 2024-07-02)

### Added
- `SubjectPrefix` and `SubjectPostfix` in the `Email` section are added to every subject (the result was trimmed). (8.0.0.17, 2025-06-23)

### Dependencies
- `Adliance.AspNetCore.Buddy.Abstractions` is referenced as a separately published package from 2024-07-02 on; regular dependency updates.

## 6.0.x (6.0.1 – 6.0.16, 2022-06-08 – 2022-11-16)

Target frameworks: netstandard2.1 (6.0.1 – 6.0.3), net6.0 (from 6.0.4)

### Breaking
- Requires .NET 6. (6.0.4, 2022-06-20)

### Added
- `Send(senderName, senderAddress, replyTo, recipientName, recipientAddress, subject, htmlBody, textBody, attachments)` to override
  the sender and set a recipient name. (6.0.4, 2022-06-20)
- `Disable` and `RedirectAllEmailsTo` from the `Email` section are honored. (6.0.14, 2022-11-16)

### Changed
- The plain-text body may be `null`. (6.0.4, 2022-06-20)

### Dependencies
- Regular dependency updates.

## 5.x (5.0.2 – 5.4.13, 2020-11-19 – 2022-05-30)

Target framework: netstandard2.1

### Breaking
- Uses the renamed `Email` configuration keys `SenderName`, `SenderAddress`, `ReplyToAddress` (previously `EmailSenderName`,
  `EmailSenderAddress`, `EmailReplyToAddress`). (5.0.2, 2020-11-19)

## 4.0.x (4.0.1 – 4.0.10, 2020-09-13 – 2020-09-21)

Target framework: netstandard2.1

### Added
- Initial release: `SendgridEmailer`, `ISendgridConfiguration` (`SendgridSecret`, `SendgridLabel`), `SendgridHealthCheck` with
  `AddSendgridCheck()`, and `AddSendGrid(IEmailConfiguration, ISendgridConfiguration)`. (4.0.1, 2020-09-13)
