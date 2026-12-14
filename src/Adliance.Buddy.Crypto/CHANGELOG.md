# Changelog

All notable changes to **Adliance.Buddy.Crypto** are documented in this file, newest first.

Versions are `<major>.<minor>.<patch>.<build>`; the build number is assigned by CI on every release, so one
section covers a range of builds. Versions and dates are taken from nuget.org.

## Unreleased

### Added
- XML documentation for the `Crypto` class, including the algorithms and parameters of the V1 and V2 hashes.
- `README.md` and `CHANGELOG.md` are shipped in the package.

## 10.0.0.x (10.0.0.1 – 10.0.0.3, 2026-08-24 – 2026-11-26)

Target framework: net10.0

### Dependencies
- Regular dependency updates (Microsoft.AspNetCore.Cryptography.KeyDerivation 10.0.x).

## 8.2.0.x (8.2.0.1 – 8.2.0.5, 2025-12-12 – 2026-06-11)

Target framework: net8.0 (8.2.0.1 – 8.2.0.4), net10.0 (8.2.0.5)

### Breaking
- Requires .NET 10 from 8.2.0.5 on. (8.2.0.5, 2026-06-11)

### Dependencies
- Regular dependency updates.

## 8.0.0.x (8.0.0.2 – 8.0.0.21, 2024-03-15 – 2025-06-23)

Target framework: net8.0

### Breaking
- Requires .NET 8. (8.0.0.2, 2024-03-15)

### Dependencies
- Regular dependency updates.

## 7.0.0.x (7.0.0.1 – 7.0.0.6, 2023-10-25 – 2023-11-23)

Target framework: netstandard2.1

### Breaking
- First release as a separate package. The `Crypto` class moved from the `Adliance.AspNetCore.Buddy` package
  (namespace `Adliance.AspNetCore.Buddy`) to this package (namespace `Adliance.Buddy.Crypto`). The V1 hash results are unchanged. (7.0.0.1, 2023-10-25)
- `RandomString` throws `ArgumentException` for a length of zero or less. (7.0.0.1, 2023-10-25)

### Added
- V2 hashing (PBKDF2-HMAC-SHA256, 600,000 iterations): `HashV2`, `HashWithoutSaltV2`, `VerifyHashV2`, `VerifyHashWithoutSaltV2`. (7.0.0.1, 2023-10-25)
- `RandomString(int, string charSet)` with a configurable character set. (7.0.0.1, 2023-10-25)

### Changed
- `RandomString` uses a cryptographically secure random number generator instead of `System.Random`, and can now also produce
  the character `z`, which the old implementation never returned. (7.0.0.1, 2023-10-25)
