# Adliance.Buddy.CodeStyle

This package is used to distribute a common *.editorconfig* file. During the build an *.editorconfig* file is copied from the nuget package to the project folder.

The package contains no code. It only ships the *.editorconfig* (in `content/rules/`) and an MSBuild props file (in `build/`) with the target that copies it.

## Installation

```
dotnet add package Adliance.Buddy.CodeStyle
```

Target framework: netstandard2.0 (irrelevant in practice; the package works with any SDK-style project). No dependencies.

## Usage 

Add a *Directory.Build.props* file to your solution root with the following content. Replace the version by the desired nuget package version.
Now the Nuget package will be installed to all projects. Alternatively the nuget package can also be directly installed in each project if desired. 

```xml
<Project> 
  <PropertyGroup>
    <EnforceCodeStyleInBuild>true</EnforceCodeStyleInBuild> <!--This is optional. If set to true the code style is also enforced during build.-->
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Adliance.Buddy.CodeStyle" Version="8.2.0.2">
      <PrivateAssets>all</PrivateAssets>
      <IncludeAssets>runtime; build; native; contentfiles;analyzers</IncludeAssets>
    </PackageReference>
 </ItemGroup>
</Project>
```

The copied *.editorconfig* files from the nuget package should be ignored via your *.gitignore* file.

### What the package adds to your build

| MSBuild element | Name | Description |
|---|---|---|
| Item | `EditorConfigFilesToCopy` | Set to the package's `content/rules/.editorconfig`. |
| Target | `CopyEditorConfig` | Runs `BeforeTargets="BeforeBuild"` and copies `@(EditorConfigFilesToCopy)` to `$(MSBuildProjectDirectory)` (`SkipUnchangedFiles="true"`). It can also be invoked on its own: `dotnet msbuild /t:CopyEditorConfig`. |

The package defines no MSBuild properties. The props file lives in `build/` (not `buildTransitive/`), so only projects that reference the package directly get the *.editorconfig*. Referencing it from *Directory.Build.props* gives every project a direct reference.

## Rules

The *.editorconfig* is marked `root = true` and contains:

- **General:** spaces for indentation, UTF-8, trimmed trailing whitespace, a final newline. Indent size is 4 for `*.cs`, `*.ps1` and `*.sh`, and 2 for XML/project/props/targets/yml/json files. `*.sh` files use LF line endings.
- **C# style:** file-scoped namespaces, `var` everywhere, no `this.` qualifier, predefined types (`int` over `Int32`), Allman braces (`csharp_new_line_before_open_brace = all`), `System` usings first, max line length 200. Object/array initializers have one element per line (ReSharper/Rider settings).
- **Braces are required** for `if`/`else`, `for`, `foreach`, `while`, `do`, `using`, `lock` and `fixed`, even for one-line bodies (`csharp_prefer_braces = true:warning`, IDE0011).
- **Diagnostics at warning level** for `*.cs`/`*.vb`, including:
  - many performance and correctness analyzers: CA1305, CA18xx (e.g. CA1822 *make member static*, CA1825, CA1827, CA1829, CA1852 *seal internal types*, CA1854), CA2008 – CA2016, CA2200, CA2208, CA2245, CA2246, CA2249, and the throw helpers CA1510 – CA1513;
  - code-style rules IDE0005 (unnecessary usings), IDE0011 (braces), IDE0020/IDE0038 (pattern matching), IDE0029/IDE0030/IDE0031 (coalesce/null propagation), IDE0035, IDE0036, IDE0043, IDE0044 (readonly fields), IDE0051 (unused private members), IDE0059, IDE0060 (unused parameters), IDE0062, IDE0161 (file-scoped namespaces), IDE0200, IDE2000;
  - SYSLIB1054.
- CA1856 is an **error**. CA2007 (`ConfigureAwait`) and IDE0073 (file header) are off, and IDE0055 (formatting) is only a suggestion.
- **Test and sample code** (files under `test/`, `testassets/`, `samples/`, `Samples/`, `perf/`, `scripts/`, `stress/` or `eng/tools/`) downgrades most of these analyzers to suggestions. IDE0011 (braces) and IDE0161 stay warnings there.

With `TreatWarningsAsErrors`, every warning-level rule breaks the build. IDE rules only run during the build when `EnforceCodeStyleInBuild` is `true`.

## dotnet format
The `dotnet format` command also picks up the .editorconfig files.

It can be used to format and apply fixes automatically wherever possible.

`dotnet format --verify-no-changes` can be used to verify if there are potential issues or not.

https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-format


## EnforceCodeStyleInBuild

When the CodeStyle is enforced during build the warnings/errors are only displayed on clean builds.

Possibility for clean builds:
- use `dotnet clean` before `dotnet build`
- delete `bin` and `obj` directories
- `dotnet build --no-incremental`

Incremental builds do not show any warnings/errors as the build is potentially cached locally.

## CI

The .editorconfig files must be in place in all project directories before formatting/building in a CI environment to ensure it is picked up correctly.

This can be done for each project with these commands:

1. restore all packages with `dotnet restore`
2. execute the target from the nuget package manually to copy the .editorconfig file `dotnet msbuild /t:CopyEditorConfig`


This can be executed like this in an Azure DevOps Pipeline:

```
steps:
  - task: DotNetCoreCLI@2
    displayName: 'Restore'
    inputs:
      command: restore
      projects: '**/*.csproj'
  - task: DotNetCoreCLI@2
    displayName: 'CopyEditorConfig'
    inputs:
      command: custom
      custom: 'msbuild'
      arguments: '/t:CopyEditorConfig'
      projects: '**/*.csproj'
  - task: DotNetCoreCLI@2
    displayName: 'Lint'
    inputs:
      command: custom
      projects: '**/*.csproj'
      custom: format
      arguments: '-v d --verify-no-changes'
```

## Notes

- `CopyEditorConfig` **overwrites** an existing *.editorconfig* in the project directory whenever it differs from the package's file, so local changes in that file are lost on the next build. Put project-specific settings in an *.editorconfig* in a sub-folder, or in a *.globalconfig*.
- Because the copied file has `root = true`, *.editorconfig* files in parent directories (e.g. at the solution root) are ignored for that project.
- When you update the package, the new rules apply on the next build. See the CHANGELOG for rules that became stricter (e.g. required braces since 8.2.0.1).
