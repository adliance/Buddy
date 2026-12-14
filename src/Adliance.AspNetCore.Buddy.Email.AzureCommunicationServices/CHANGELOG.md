# Changelog

All notable changes to **Adliance.AspNetCore.Buddy.Email.AzureCommunicationServices** are documented in this file, newest first.

Versions are `<major>.<minor>.<patch>.<build>`; the build number is assigned by CI on every release, so one
section covers a range of builds. Versions and dates are taken from nuget.org.

## Unreleased

### Added
- XML documentation for all public types and members is included in the package.
- The README is reworked: fixed `using` namespaces for the registration, all configuration keys with defaults, usage examples and a comparison with the other Buddy email packages.
- This CHANGELOG is included in the package.

## 10.0.0.x (10.0.0.2, 2026-12-02)

Target framework: net10.0

### Breaking
- Requires .NET 10. (10.0.0.2, 2026-12-02)

### Dependencies
- Microsoft.Extensions.DependencyInjection.Abstractions 11.0.0.

## 8.2.0.x (8.2.0.1 – 8.2.0.18, 2025-12-12 – 2026-11-26)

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

### Added
- Several recipients plus CC and BCC: `Send(IEmailSender sender, IEmailRecipient[] to, IEmailRecipient[] cc, IEmailRecipient[] bcc, ...)`,
  `Send(IEmailSender sender, IEmailRecipient[] to, ...)` and `Send(IEmailRecipient[] to, ...)`. (8.2.0.1, 2025-12-12)
- `Send(IEmailRecipient[] to, IEmailRecipient[] cc, IEmailRecipient[] bcc, ...)` that uses the sender from the configuration.
  (8.2.0.2, 2025-12-17)
- Fire-and-forget overloads for every `Send` method, taking an `Action<Exception?>` callback (then named `SendNonBlocking`).
  (8.2.0.12, 2026-06-29)
- `Send(SendableEmail email)` and `Send(Action<Exception?> onCompleted, SendableEmail email)`; all other overloads now create a
  `SendableEmail`. (8.2.0.13, 2026-08-24)
- CC and BCC recipients are sent to ACS; recipients without a name get their address as display name. (8.2.0.1, 2025-12-12)

### Changed
- `Disable` is now checked first, so a disabled emailer accepts any input without validating it. (8.2.0.1, 2025-12-12)
- The sender address is taken from the sender passed to `Send` (or the configured `SenderAddress`) instead of always from the
  configuration. (8.2.0.1, 2025-12-12)
- Reply-To is only set if a reply-to address is given and now carries the reply-to name; before, it was always set from
  `ReplyToAddress`, even when that was empty. (8.2.0.1, 2025-12-12)

### Dependencies
- `Azure.Communication.Email` 1.0.1 → 1.1.0. (8.2.0.1, 2025-12-12)
- Regular dependency updates (`Adliance.AspNetCore.Buddy.Abstractions` 8.2.0.7 → 8.2.0.20, Microsoft.Extensions.DependencyInjection.Abstractions 10.0.x).

## 8.0.0.x (8.0.0.5 – 8.0.0.29, 2024-03-15 – 2025-06-23)

Target framework: net8.0

### Added
- Initial release: `AzureCommunicationEmailer` (`IEmailer` for Azure Communication Services Email), `IAzureCommunicationConfiguration` /
  `DefaultAzureCommunicationConfiguration` (`Endpoint`, `AccessKey`, `UserEngagementTrackingDisabled`, default `true`) and
  `AddAzureCommunicationEmail(...)` with three overloads. (8.0.0.5, 2024-03-15)
- README included in the package. (8.0.0.6, 2024-04-11)
- `SubjectPrefix` and `SubjectPostfix` in the `Email` section are added to every subject (the result was trimmed). (8.0.0.27, 2025-06-23)

### Dependencies
- `Adliance.AspNetCore.Buddy.Abstractions` is referenced as a separately published package from 2024-07-02 on; regular dependency updates.
