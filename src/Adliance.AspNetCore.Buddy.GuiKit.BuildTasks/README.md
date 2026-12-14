# Adliance.AspNetCore.Buddy.GuiKit.BuildTasks
The GuiKit.BuildTasks package provides MSBuild tasks for bundling and minifying CSS and JavaScript files at build time. JavaScript is minified with [NUglify](https://github.com/trullock/NUglify). CSS uses a small built-in minifier that only strips comments and whitespace.

## Features
- Bundle and minify multiple CSS files into a single output file
- Bundle and minify multiple JavaScript files into a single output file
- Integrates with `dotnet watch` to trigger rebuilds on source file changes

## Installation

```
dotnet add package Adliance.AspNetCore.Buddy.GuiKit.BuildTasks
```

This is a build-only package. It adds no assembly to your app, only MSBuild targets and the task assembly under `build/`. The task assembly targets netstandard2.0, so it runs in both `dotnet build` and Visual Studio's MSBuild. NUglify is bundled; there are no package dependencies. Because it only affects the build, you can reference it as a private asset:

```xml
<PackageReference Include="Adliance.AspNetCore.Buddy.GuiKit.BuildTasks" Version="10.0.0.14" PrivateAssets="all" />
```

The targets live in `build/` (not `buildTransitive/`), so they only apply to the project that references the package directly.

## Usage
Reference the package and declare `CssBundle` and/or `JsBundle` items in your `.csproj`:

```xml
<ItemGroup>
  <CssBundle OutputFile="wwwroot/css/bundle.css" Include="css/reset.css" />
  <CssBundle OutputFile="wwwroot/css/bundle.css" Include="css/main.css" />
</ItemGroup>

<ItemGroup>
  <JsBundle OutputFile="wwwroot/js/bundle.js" Include="js/vendor.js" />
  <JsBundle OutputFile="wwwroot/js/bundle.js" Include="js/app.js" />
</ItemGroup>
```

Files in each group are concatenated in declaration order and written to the `OutputFile` path. Multiple bundles with different `OutputFile` values can coexist in the same project.

The tasks run automatically after the `Build` target.

### MSBuild items

| Item | Metadata | Required | Description |
|---|---|---|---|
| `CssBundle` | | | A CSS input file. `Include` is relative to the project directory and supports wildcards. The order of wildcard matches is not guaranteed, so list files explicitly if the order matters. |
| | `OutputFile` | yes | Path of the bundle the file goes into. Relative paths are relative to the project directory. The directory is created if needed. |
| `JsBundle` | | | A JavaScript input file. Same rules as `CssBundle`. |
| | `OutputFile` | yes | Path of the bundle the file goes into, as for `CssBundle`. |

If an item has no `OutputFile`, the build fails with `A CssBundle item is missing required OutputFile metadata.` (or `JsBundle`).

All `CssBundle` and `JsBundle` items are also added as `Watch` items, so `dotnet watch` rebuilds (and re-bundles) when an input file changes.

### MSBuild targets

| Target | Runs | Condition | Does |
|---|---|---|---|
| `BundleAndMinifyJs` | `AfterTargets="Build"` | at least one `JsBundle` item | Runs the `BundleAndMinifyJs` task with `Files="@(JsBundle)"`. |
| `BundleAndMinifyCss` | `AfterTargets="Build"` | at least one `CssBundle` item | Runs the `BundleAndMinifyCss` task with `Files="@(CssBundle)"`. |

The package defines no MSBuild properties. To turn bundling off, for example for a specific configuration, add a `Condition` to your item groups:

```xml
<ItemGroup Condition="'$(Configuration)' == 'Release'">
  <JsBundle OutputFile="wwwroot/js/bundle.js" Include="js/*.js" />
</ItemGroup>
```

### MSBuild tasks

You can also call the tasks from your own targets. Both live in the namespace `Adliance.AspNetCore.Buddy.GuiKit.BuildTasks` and are registered via `UsingTask` by the package's targets file. Each takes a single required parameter `Files` (`ITaskItem[]`, every item with `OutputFile` metadata):

```xml
<Target Name="MyBundles" BeforeTargets="Publish">
  <Adliance.AspNetCore.Buddy.GuiKit.BuildTasks.BundleAndMinifyCss Files="@(MyCssFiles)" />
  <Adliance.AspNetCore.Buddy.GuiKit.BuildTasks.BundleAndMinifyJs Files="@(MyJsFiles)" />
</Target>
```

## API overview
- `Adliance.AspNetCore.Buddy.GuiKit.BuildTasks.BundleAndMinifyCss`: the MSBuild task behind `CssBundle`.
- `Adliance.AspNetCore.Buddy.GuiKit.BuildTasks.BundleAndMinifyJs`: the MSBuild task behind `JsBundle`.

## Notes
- **CSS minification is text-based, not a CSS parser.** It removes `/* ... */` comments, tabs and line breaks, collapses runs of spaces, and removes spaces after `:` and around `{`/`}`. Line breaks are removed *without* inserting a space, so a selector or value that is split only by a line break (e.g. `.a\n.b { }`) is joined (`.a.b{}`). Put a space before line breaks in such places. Comment-like text inside strings (e.g. in `url()` or `content`) is also removed.
- **JavaScript** is minified per file with NUglify, with a terminating semicolon. If NUglify reports errors for a file, the build logs one warning per error (`JS error in <file> (<line>:<column>) - using unminified content: ...`) and includes that file unminified.
- Bundles are rewritten on every build, even if no input changed. A missing input file fails the build.
- Bundles are written *after* `Build`. Items that MSBuild evaluated before (e.g. `wwwroot` content for static web assets) don't include a bundle that didn't exist yet. After a clean checkout, build once more or commit the generated bundles.
- Output files are written as UTF-8 without BOM.
