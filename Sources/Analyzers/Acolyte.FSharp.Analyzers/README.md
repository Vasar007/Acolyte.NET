# Acolyte.FSharp.Analyzers

Install this development package in an F# SDK project. The build checks
the project with the F# compiler service from the .NET SDK.
See the [rule catalog](https://github.com/Vasar007/Acolyte.NET/blob/master/Docs/Rules/README.md#f-rules)
for examples, severity and configuration.

## Install

Use .NET SDK 10.0.405 or later. The tests of this package cover the .NET 10 SDK. Add the package to the
project file. With central package management, put the version in
`Directory.Packages.props` and omit it from the reference.

```xml
<ItemGroup>
  <PackageReference Include="Acolyte.FSharp.Analyzers"
                    Version="1.0.0" PrivateAssets="all" />
</ItemGroup>
```

The package works alone or with `Acolyte.Conventions`. It includes the shared
rule library. Keep the default NuGet build assets. The analyzer needs
`dotnet fsi` on the build machine. It installs no global tools.

## Change severity

Use a project property for each rule. Valid levels are `warning`, `error`
and `none`. For example, to require a clock and skip comment checks, use these settings.

```xml
<PropertyGroup>
  <AcolyteSeverityACO2006>error</AcolyteSeverityACO2006>
  <AcolyteSeverityACO1004>none</AcolyteSeverityACO1004>
</PropertyGroup>
```

The default is `warning`. With `TreatWarningsAsErrors=true` the default is
`error`. `NoWarn` switches a rule off, and `WarningsNotAsErrors` keeps it at
`warning`. A property for one rule comes first. MSBuild still hides a warning
for each ID in `NoWarn`, so remove the ID there to see it. All of these settings
apply to the whole project, because F# has no directive for one line. Set `AcolyteFSharpAnalyzersEnabled=false` to skip this package.
The package also respects `RunAnalyzers` and `RunAnalyzersDuringBuild`.

## Scope

The check runs after compilation. It reads the compiler arguments, checks
the typed project and reports diagnostics in the build output.
It skips the files that build tools generate in the intermediate folder.
A successful incremental build can skip the check. A full build pays
for another type check. The package provides no live editor fixes.
C# and F# use the same rule IDs for shared decisions. The C# analyzer
compiles the same policy source into its assembly so Roslyn needs no extra DLL.

## Try a local build

From the root of a repository clone, pack the project. Add the output folder
to your NuGet sources and use the version from the file name.

```shell
dotnet pack Sources/Analyzers/Acolyte.FSharp.Analyzers -c Release -o artifacts/local
```

To test a fresh package in sample projects, run this command with PowerShell 7.4 or later.

```powershell
./Sources/Analyzers/Acolyte.FSharp.Analyzers/Test-Package.ps1 `
    -Configuration Release
```
