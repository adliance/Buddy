# Changelog

All notable changes to **Adliance.AspNetCore.Buddy.Abstractions** are documented in this file, newest first.

Versions are `<major>.<minor>.<patch>.<build>`; the build number is assigned by CI on every release, so one
section covers a range of builds. Versions and dates are taken from nuget.org.

## Unreleased

### Added
- The package now ships a README, this CHANGELOG and complete XML documentation for all public types and members.
  This includes the `IEmailer` overloads, whose XML docs had been dropped in 8.2.0.17.

## 8.2.0.x (8.2.0.1 – 8.2.0.21, 2025-12-12 – 2026-12-02)

Target framework: net8.0

### Breaking
- `IEmailer` has many new members (see Added). Custom `IEmailer` implementations must implement them all, or better
  derive from the new `EmailerBase` and implement only `SendInternal`. (8.2.0.1, 2025-12-12)
- `IEmailRecipient.EmailAddress` is settable, because `RedirectAllEmailsTo` now overwrites recipient addresses in place.
  (8.2.0.1, 2025-12-12)
- The fire-and-forget methods `IEmailer.SendNonBlocking(Action<Exception?> onCompleted, ...)` were renamed to
  `IEmailer.Send(Action<Exception?> onCompleted, ...)` overloads. (8.2.0.17, 2026-08-24)
- `Microsoft.Extensions.DependencyInjection.Abstractions` is now 11.0.0. It does not officially support `net8.0`, so
  `net8.0` consumers get a build warning and are moved to the 11.x DI abstractions. (8.2.0.21, 2026-12-02)

### Added
- Multiple recipients, CC and BCC: new `IEmailSender` (name, address, reply-to address/name) and `IEmailRecipient` (name, address)
  interfaces, plus the overloads `IEmailer.Send(IEmailSender, IEmailRecipient[] to, IEmailRecipient[] cc, IEmailRecipient[] bcc, ...)`,
  `Send(IEmailSender, IEmailRecipient[] to, ...)` and `Send(IEmailRecipient[] to, ...)`. The last one uses the configured sender.
  (8.2.0.1, 2025-12-12)
- `EmailerBase`: abstract base class that implements all `IEmailer` overloads. It handles `Disable`, `RedirectAllEmailsTo`,
  `SubjectPrefix`/`SubjectPostfix` and the default sender centrally and throws if no To recipient is given. Providers only
  implement `protected abstract Task SendInternal(...)`. (8.2.0.1, 2025-12-12)
- `IEmailer.Send(IEmailRecipient[] to, IEmailRecipient[] cc, IEmailRecipient[] bcc, ...)` overload that uses the configured sender.
  (8.2.0.8, 2025-12-17)
- Fire-and-forget overloads that take an `Action<Exception?> onCompleted` callback (introduced as `SendNonBlocking`, see Breaking).
  (8.2.0.16, 2026-06-29)
- `SendableEmail` class that bundles sender, To/CC/BCC, subject, bodies and attachments, with `IEmailer.Send(SendableEmail)`
  and `IEmailer.Send(Action<Exception?>, SendableEmail)`. All other overloads delegate to it. (8.2.0.17, 2026-08-24)
- Concrete `EmailSender` and `EmailRecipient` classes. (8.2.0.17, 2026-08-24)

### Dependencies
- Regular dependency updates (Microsoft.Extensions.DependencyInjection.Abstractions 10.0.1 → 10.0.15 → 11.0.0).

## 8.0.0.x (8.0.0.1 – 8.0.0.21, 2024-03-15 – 2025-06-23)

Target framework: net8.0

### Breaking
- Requires .NET 8 (`net8.0`). Previously `netstandard2.1`. (8.0.0.2, 2024-03-15)
- `IStorage` moved to the `Adliance.AspNetCore.Buddy.Storage` package, namespace `Adliance.AspNetCore.Buddy.Storage`.
  (8.0.0.18, 2025-06-03)
- `IEmailConfiguration` has the new members `SubjectPrefix` and `SubjectPostfix`. Custom implementations must add them.
  (8.0.0.21, 2025-06-23)

### Added
- `IEmailConfiguration.SubjectPrefix` / `SubjectPostfix` (and on `DefaultEmailConfiguration`): text prepended/appended to every subject.
  (8.0.0.21, 2025-06-23)

### Dependencies
- Regular dependency updates (Microsoft.Extensions.DependencyInjection.Abstractions 8.0.x → 9.0.6).

## 7.0.0.x (7.0.0.9 – 7.0.0.20, 2022-11-27 – 2023-11-23)

Target framework: netstandard2.1

### Breaking
- `IStorage.Save(byte[] bytes, params string[] path)` and `Save(Stream stream, params string[] path)` have a new
  `bool overwrite = true` parameter before `path`. (7.0.0.18, 2023-11-20)

## 6.0.x (6.0.1 – 6.0.16, 2022-06-08 – 2022-11-16)

Target framework: netstandard2.1

### Breaking
- `IEmailConfiguration` has the new members `RedirectAllEmailsTo` and `Disable`. (6.0.14, 2022-11-16)

### Added
- `IEmailer.Send(senderName, senderAddress, replyTo, recipientName, recipientAddress, subject, htmlBody, textBody, attachments)`
  overload with an explicit sender. (6.0.4, 2022-06-20)
- `IEmailConfiguration.RedirectAllEmailsTo` (send all emails to one address) and `IEmailConfiguration.Disable` (discard all emails).
  (6.0.14, 2022-11-16)

## 5.4.x (5.4.1 – 5.4.13, 2021-06-05 – 2022-05-30)

Target framework: netstandard2.1

### Added
- `ISmser` interface for sending SMS (`SendAsync(recipient, text)`). (5.4.4, 2021-08-19)
- XML documentation for the abstractions. (5.4.4, 2021-08-19)

## 5.3.x (5.3.1 – 5.3.2, 2021-04-02)

Target framework: netstandard2.1

- Dependency updates only.

## 5.2.x (5.2.1 – 5.2.2, 2021-01-14 – 2021-03-03)

Target framework: netstandard2.1

- Dependency updates only.

## 5.1.x (5.1.1 – 5.1.2, 2020-12-01)

Target framework: netstandard2.1

- Dependency updates only.

## 5.0.x (5.0.2 – 5.0.7, 2020-11-19)

Target framework: netstandard2.1

### Added
- `IStorage` abstraction (`Save`, `Load`, `Exists`, `Delete`, `GetDownloadUrl`) for local and Azure blob storage. (5.0.2, 2020-11-19)

## 4.0.x (4.0.1 – 4.0.10, 2020-09-13 – 2020-09-21)

Target framework: netstandard2.1

### Breaking
- `IEmailConfiguration` properties renamed: `EmailSenderName` → `SenderName`, `EmailSenderAddress` → `SenderAddress`,
  `EmailReplyToAddress` → `ReplyToAddress`. (4.0.7, 2020-09-20)

### Added
- Initial release: `IEmailer.Send(recipientAddress, subject, htmlBody, textBody, attachments)`, `IEmailAttachment`,
  `IEmailConfiguration`, `IBuddyServiceCollection` and `services.AddBuddy()`. (4.0.1, 2020-09-13)
- `DefaultEmailConfiguration`. (4.0.7, 2020-09-20)
