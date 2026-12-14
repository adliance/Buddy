# Changelog

All notable changes to **Adliance.AspNetCore.Buddy.GuiKit.BuildTasks** are documented in this file, newest first.

Versions are `<major>.<minor>.<patch>.<build>`; the build number is assigned by CI on every release, so one
section covers a range of builds. Versions and dates are taken from nuget.org.

## Unreleased

### Added
- XML documentation for the task classes, shipped next to the task assembly in `build/`, plus this changelog.

## 10.0.0.x (10.0.0.1 – 10.0.0.14, 2026-06-16 – 2026-12-02)

Target framework: net10.0 (10.0.0.14: build-only package, task assembly targets netstandard2.0)

### Added
- `CssBundle` and `JsBundle` input files are registered as `Watch` items, so `dotnet watch` rebuilds when they change. (10.0.0.1, 2026-06-16)
- The package ships a README. (10.0.0.1, 2026-06-16)

### Changed
- CSS is no longer minified with NUglify, which could not handle modern CSS. A simple built-in minifier now removes tabs and line breaks, collapses spaces, and strips spaces after `:` and around `{`/`}`. NUglify warnings for CSS and the fallback to unminified CSS no longer exist. (10.0.0.1, 2026-06-16)
- CSS comments (`/* ... */`) are now stripped from CSS bundles. (10.0.0.6, 2026-07-18)
- The task assembly now targets netstandard2.0 instead of net10.0, so the tasks also run in .NET Framework-based MSBuild (Visual Studio). The package contains no `lib/` assembly and declares no dependencies, and NUglify is bundled in `build/`. (10.0.0.14, 2026-12-02)

### Dependencies
- Microsoft.Build.Framework / Microsoft.Build.Utilities.Core pinned to 18.9.6, because newer versions require .NET 11. (10.0.0.10)
- Regular dependency updates (NUglify 1.21 – 1.24).

## 0.0.0.x (0.0.0.2 – 0.0.0.8, 2026-05-28 – 2026-06-11)

Target framework: net10.0

### Added
- Initial release: the MSBuild items `CssBundle` and `JsBundle` with `OutputFile` metadata, and the tasks `BundleAndMinifyCss` and `BundleAndMinifyJs`. They concatenate the files per `OutputFile` in declaration order and minify them with NUglify, falling back to unminified content with a warning on minification errors. Minified JavaScript always ends with a semicolon. (0.0.0.2, 2026-05-28)

### Changed
- The bundling targets run after `Build` (`AfterTargets="Build"`) instead of before it, which fixes "cannot build because other build not completed" errors. (0.0.0.5, 2026-05-29)
