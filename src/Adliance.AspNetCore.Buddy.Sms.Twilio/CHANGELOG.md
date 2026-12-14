# Changelog

All notable changes to **Adliance.AspNetCore.Buddy.Sms.Twilio** are documented in this file, newest first.

Versions are `<major>.<minor>.<patch>.<build>`; the build number is assigned by CI on every release, so one
section covers a range of builds. Versions and dates are taken from nuget.org.

**Note:** this package is not actively published anymore. It has no CI pipeline; the latest version on nuget.org is
6.0.16 (2022-11-16). Everything under "Unreleased" exists only in the source repository.

## Unreleased

Target framework: net8.0

### Breaking
- Requires .NET 8 (was net6.0).
- Built against the Twilio SDK 8.x (was 5.76.0) and Adliance.AspNetCore.Buddy.Abstractions 8.2.x (was 6.0.x).
- `AddTwilio(IConfigurationSection)` throws `ArgumentNullException` if the configuration section is missing or empty.

### Added
- XML documentation for all public types and members.
- `README.md` and `CHANGELOG.md` are shipped in the package.

### Dependencies
- Regular dependency updates.

## 6.0.x (6.0.1 – 6.0.16, 2022-06-08 – 2022-11-16)

Target framework: netstandard2.1 (6.0.1 – 6.0.3), net6.0 (from 6.0.4)

### Breaking
- Requires .NET 6 from 6.0.4 on. (6.0.4, 2022-06-20)

### Dependencies
- Regular dependency updates (Adliance.AspNetCore.Buddy.Abstractions 6.0.x, Twilio 5.x).

## 5.4.x (5.4.10 – 5.4.13, 2021-10-28 – 2022-05-30)

Target framework: netstandard2.1

### Added
- Initial release: `TwilioSmser` (implements `ISmser` from Adliance.AspNetCore.Buddy.Abstractions), `ITwilioSmsConfiguration`/`TwilioSmsConfiguration`
  and the `AddTwilio(...)` registration methods. (5.4.10, 2021-10-28)
