# Changelog

All notable changes to **Adliance.Buddy.CodeStyle** are documented in this file, newest first.

Versions are `<major>.<minor>.<patch>.<build>`; the build number is assigned by CI on every release, so one
section covers a range of builds. Versions and dates are taken from nuget.org.

Rules that become stricter are listed under **Breaking**. With `TreatWarningsAsErrors` (and `EnforceCodeStyleInBuild` for
IDE rules), they can break the build of consuming projects right after a package update.

## Unreleased

### Added
- The package ships this changelog. The README now also describes the MSBuild target and summarizes the rules.

## 8.2.0.x (8.2.0.1 – 8.2.0.2, 2026-10-05 – 2026-12-02)

Target framework: netstandard2.0 (8.2.0.1: net8.0)

### Breaking
- **Curly braces are now required** for `if`/`else`, `for`, `foreach`, `while`, `do`, `using`, `lock` and `fixed`, even around single-line bodies. `csharp_prefer_braces` changed from `false` to `true:warning`. IDE0011 was already set to `warning`, so it now reports every brace-less statement, also in test projects. The matching ReSharper/Rider settings (`resharper_braces_for_* = required`) were added as well. Run `dotnet format` to add the braces automatically. (8.2.0.1, 2026-10-05)

### Changed
- The package project targets netstandard2.0 instead of net8.0. This has no effect on the rules or the copy target. (8.2.0.2, 2026-12-02)

## 8.0.0.x (8.0.0.1 – 8.0.0.10, 2024-03-15 – 2025-05-18)

Target framework: net8.0 (up to 8.0.0.6: net7.0)

### Breaking
- The temporary exemptions for Razor code-behind files (`*.razor.cs`) were removed, so IDE0044, IDE0051, IDE0060, CA1822 and CA1823 report warnings there again. The SDK 9 `dotnet format` handles these files correctly. (8.0.0.9, 2025-04-04)

### Changed
- IDE0044, IDE0051, IDE0060, CA1822 and CA1823 were temporarily disabled for `*.razor.cs` files, because `dotnet format` reported them incorrectly after the .NET SDK 8.0.203 update. (8.0.0.6, 2024-06-24)
- The package project targets net8.0. (8.0.0.7, 2024-07-02)
- The README documents `dotnet format`, `EnforceCodeStyleInBuild` and the CI setup (`dotnet msbuild /t:CopyEditorConfig`). (8.0.0.8, 2024-07-25)

### Added
- Package metadata: MIT license expression and repository URL. (8.0.0.1, 2024-04-11)

## 7.0.0.x (7.0.0.2 – 7.0.0.11, 2023-06-26 – 2023-11-22)

Target framework: net7.0

### Added
- Initial release. The package ships the common `.editorconfig` and the `CopyEditorConfig` target, which copies it into each referencing project's directory before every build. The rules include file-scoped namespaces, `var` everywhere, braces optional (`csharp_prefer_braces = false`), and a large set of CA and IDE diagnostics at warning level, relaxed to suggestions for test and sample folders. (7.0.0.2, 2023-06-26)

### Changed
- The maximum line length for C# is 200 characters. (7.0.0.3, 2023-08-21)
- Object, collection and array initializers are wrapped with one element per line (ReSharper/Rider settings `resharper_*_initializer_*`). (7.0.0.3, 2023-08-21)
- Builds 7.0.0.5 – 7.0.0.11 contain no changes to the rules.
