# Acolyte.SolutionDefaults

Use this development package to share build and code style defaults across
SDK-style C# projects. It adds no runtime assembly and writes no source files.
Each project chooses whether to use the package.

## Try the package locally

From the repository root, use the .NET 10 SDK to create a local package.
MinVer reads the version from the Git history and tags.

```shell
dotnet pack Acolyte.SolutionDefaults -c Release -o artifacts/defaults
```

In each project, replace `VERSION` with the version in the package file name.
Keep `PrivateAssets="all"` so projects that depend on yours keep their own rules.

```xml
<ItemGroup>
  <PackageReference Include="Acolyte.SolutionDefaults"
                    Version="VERSION" PrivateAssets="all" />
</ItemGroup>
```

Add the full path of `artifacts/defaults` as a local NuGet source, then restore
and build the project. If you rebuild the same version, use a fresh package
cache so NuGet reads the new file.

With central package management, omit `Version` from the reference.
Put `<PackageVersion Include="Acolyte.SolutionDefaults" Version="VERSION" />`
in an item group in `Directory.Packages.props`.

## Choose the defaults

| Setting | Default |
| --- | --- |
| Target framework and C# version | Keep the project and SDK choices. |
| `Deterministic` | Produce deterministic builds. |
| `Nullable` | Keep the current mode. An explicit fallback applies to C# 8 or later. |
| `EnforceCodeStyleInBuild` | Run the SDK code style analyzers during builds. |

Set any of these properties in the project or in `Directory.Build.props`.
Your values take precedence. To share a C# version across projects that leave
`LangVersion` unset, put this optional fallback in `Directory.Build.props`.

```xml
<Project>
  <PropertyGroup>
    <AcolyteLangVersion>12.0</AcolyteLangVersion>
    <AcolyteNullable>enable</AcolyteNullable>
  </PropertyGroup>
</Project>
```

The two fallbacks are independent. Enabling nullable annotations can
change public metadata and how frameworks interpret required properties.
Review existing warnings before enabling either setting. Build-time style
analysis can activate warnings or errors already set in your project.

The package prefers file-scoped namespaces, `using` directives outside the
namespace, braces, method bodies with blocks and built-in types such as `int`.
When `IsTestProject` is `true`, it prefers framework types such as `Int32`.
Set `AcolyteTestDefaultsEnabled` to `false` to keep the usual type preference.

By default, the package sets no severity. Your `.editorconfig` takes precedence
over the package's low-priority global configuration files.
`DiscoverGlobalAnalyzerConfigFiles=false` skips these files. For example, use
this rule to keep namespaces with braces.

```ini
[*.cs]
csharp_style_namespace_declarations = block_scoped
```

To disable all defaults, set `AcolyteSolutionDefaultsEnabled` to `false` in
`Directory.Build.props`. MSBuild reads the optional language fallback before
the project body. To stop using the package, remove the reference and restore.

## Enable suggestions from Acolyte analyzers

If you install the analyzers separately, you can enable a profile in your
project or `Directory.Build.props`. The profile sets the severity of
`ACO1003`, `ACO1004` and `ACO2001` through `ACO2008` to `suggestion`.
It adds no package dependency.

```xml
<PropertyGroup>
  <AcolyteAnalyzerProfileEnabled>true</AcolyteAnalyzerProfileEnabled>
</PropertyGroup>
```

In test projects, the profile also sets `ACO3001` through `ACO3004` to
`suggestion` unless you set `AcolyteTestDefaultsEnabled` to `false`.
Your `.editorconfig` can override each severity.

## Run the package tests

From the repository root, run the script with PowerShell 7.4 or later.
It packs the project and builds temporary consumers from a local feed.

```powershell
./Acolyte.SolutionDefaults/Test-Package.ps1 -Configuration Release
```
