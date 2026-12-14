# Changelog

All notable changes to **Adliance.Buddy.QrCode** are documented in this file, newest first.

Versions are `<major>.<minor>.<patch>.<build>`; the build number is assigned by CI on every release, so one
section covers a range of builds. Versions and dates are taken from nuget.org.

## Unreleased

### Added
- Complete XML documentation for all public types and members.
- `README.md` and `CHANGELOG.md` are shipped in the package.

## 10.0.0.x (10.0.0.1 – 10.0.0.4, 2026-06-01 – 2026-11-26)

Target framework: net10.0

### Breaking
- Requires .NET 10. (10.0.0.1, 2026-06-01)
- Built against SixLabors.ImageSharp 4.x and SixLabors.ImageSharp.Drawing 3.x (previously 3.x / 2.x). `Brush`, `Image` and the
  other ImageSharp types in the public API now come from these major versions. (10.0.0.1, 2026-06-01)

### Dependencies
- Regular dependency updates (SixLabors.ImageSharp 4.1.x, SixLabors.ImageSharp.Drawing 3.1.x).

## 8.2.0.x (8.2.0.1, 2025-12-12)

Target framework: net8.0

### Dependencies
- ZXing.Net 0.16.11.

## 8.0.1.x (8.0.1.1 – 8.0.1.2, 2024-09-18 – 2024-12-16)

Target framework: net8.0

### Fixed
- Rounding and positioning errors: the module size is no longer rounded to whole pixels, so the QR code fills the requested
  dimensions more exactly and finder patterns are positioned correctly. (8.0.1.1, 2024-09-18)

### Changed
- The cut-out for the overlay image is one third of the code width only for codes wider than 40 modules (previously 28);
  smaller codes use one quarter. (8.0.1.1, 2024-09-18)

### Dependencies
- Regular dependency updates.

## 8.0.0.x (8.0.0.1 – 8.0.0.14, 2024-04-22 – 2025-10-31)

Target framework: net8.0

Note: 8.0.0.7 – 8.0.0.14 were published in 2025, after 8.0.1.x, and contain the 8.0.1.x fixes plus dependency updates.

### Added
- Initial release: `QrCodeBuilder<TPixel>` with dimensions, margin, error correction level, background/finder pattern/content
  brushes, transparent background, rounded dots and finder patterns, and a center overlay image with margin. (8.0.0.1, 2024-04-22)
- Squircle shapes: `Squircle()`, `WithSquircleFinderPattern()`, `WithSquircleContentDots()`, `WithSquircleContentDotsSize(float)`
  and the `Squircle` polygon type. (8.0.0.2, 2024-04-26)

### Dependencies
- SixLabors.ImageSharp 3.1.5 because of a security vulnerability. (8.0.0.5, 2024-07-25)
- SixLabors.ImageSharp 3.1.12 / ImageSharp.Drawing 2.1.7 because of a security vulnerability. (8.0.0.14, 2025-10-31)
- Regular dependency updates.
