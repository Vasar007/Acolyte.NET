# Acolyte.Conventions

Install this development package in an SDK project to share build settings.
It selects [a profile](#profiles) and applies the settings for the project language.
For a library, you can also [check the API and run clients against a local package](https://github.com/Vasar007/Acolyte.NET/blob/master/Sources/Conventions/PackageValidation.md).

## Install

Add the package to the project file.

```xml
<ItemGroup>
  <PackageReference Include="Acolyte.Conventions" Version="1.0.0" PrivateAssets="all" />
</ItemGroup>
```

For C# diagnostics and the editor fix, add a separate reference to
`Acolyte.CSharp.Analyzers` with the same attributes. Either package works alone.
With central package management, put each version in `Directory.Packages.props`
and omit `Version` from the references.

## Choose the SDK

The .NET CLI selects the SDK before NuGet imports this package. The package
cannot install an SDK or change that choice. It never writes to the project.
The [global.json template](https://github.com/Vasar007/Acolyte.NET/blob/master/global.json)
also ships as `tools/global.json` in the package.

Copy the template into the repository root before restore, or merge its SDK
settings into the existing file. Preserve any other settings, such as MSBuild
SDK versions. Commit the result and install a matching SDK locally and in CI.
Run `dotnet --version` from the repository root to check the selection.

The template allows stable .NET 10 SDKs from 10.0.405. A repository that
already uses a newer SDK major version can keep it. The C# analyzer needs
Roslyn 5.9 or later. The target framework of the application can stay the same.
For details, see [SDK selection](https://learn.microsoft.com/dotnet/core/tools/global-json).

## Profiles

The package keeps your target frameworks, language versions and warning policy.
It requests deterministic builds and enables SDK validation for packable libraries.
Set `AcolyteProfile` in the project or `Directory.Build.props` to override detection.

| Profile | Selection | C# SDK settings |
| --- | --- | --- |
| Library | Default | Application rules plus all Reliability and Documentation rules |
| Application | Exe or WinExe | Recommended plus all Security, Interoperability, Usage, Maintainability and Performance rules |
| Test | IsTestProject takes priority | Application rules with the recommended Performance set and test style |
| Audit | Explicit | All quality rules, with extra design and code metrics diagnostics |

Run `dotnet build -p:AcolyteAudit=true --no-incremental` to request the audit while keeping the project role.
Without the second option, a project that is up to date reports nothing.
Every profile adds SDK warnings, so a strict build can fail after the installation.
Audit adds the most. For an initial report, use a separate invocation with
`-p:TreatWarningsAsErrors=false` and omit `-warnaserror`. Explicit errors still apply.
The package leaves trimming, single-file and Native AOT checks to the delivery configuration.

## Local choices

Set `AcolyteConventionsEnabled=false` in `Directory.Build.props` to disable the package.
Use this early file for optional language fallbacks too. The project can override them.

```xml
<Project>
  <PropertyGroup>
    <AcolyteCSharpLangVersion>12.0</AcolyteCSharpLangVersion>
    <AcolyteFSharpLangVersion>8.0</AcolyteFSharpLangVersion>
    <AcolyteNullable>enable</AcolyteNullable>
  </PropertyGroup>
</Project>
```

### C#

The package enables SDK analysis and build-time style checks. If the project file or
`Directory.Build.props` sets `AnalysisMode` or a compound `AnalysisLevel` such as
`10-recommended`, the SDK controls the category defaults. `Directory.Build.targets` is too late.
Otherwise, set a specific property such as `AnalysisModeReliability` to replace one choice.
If your project enforces IDE0005, enable XML documentation or adjust that rule locally.
In applications, CA1515 suggests internal types. Keep ASP.NET Core controllers public,
because the framework ignores internal controllers and their routes return 404.
The optional nullable fallback applies from C# 8. Review changes in public metadata first.

The style defaults prefer file-scoped namespaces, external using directives, braces,
block methods and built-in type names. Tests prefer framework names such as `Int32`
and can use underscores in names such as `Count_EmptyCart_ReturnsZero`.
The optional C# analyzer package adds suggestions for design and style. Audit raises
these checks to warnings. Test rules apply to tests only.
Test diagnostics stay at suggestion level even in Audit. Set
`AcolyteTestLayoutEnabled=false` to skip the section, name and helper layout
suggestions (ACO3005, ACO3006 and ACO3011) in existing test suites.
Use `AcolyteTestConventionsEnabled=false` to skip test overrides or
`AcolyteAnalyzerProfileEnabled=false` to skip additional analyzer profiles.
Your `.editorconfig` takes precedence over the shared global configuration.
For example, to keep namespaces with braces, use this setting.

```ini
[*.cs]
csharp_style_namespace_declarations = block_scoped
```

StyleCop.Analyzers reads the `using` preference for SA1200. If your directives stay inside
the namespace, set `csharp_using_directive_placement = inside_namespace` in the same way.

### F#

The F# compiler checks unused bindings and XML documentation when the project
leaves `WarnOn` empty. Set your own list to override it.
C# style settings and Roslyn diagnostics stay out of F# projects.
Keep Fantomas and FSharpLint in your local tool manifest if you use them.
Other project languages receive only the common settings.

## Try a local build

Run `dotnet pack Sources/Conventions -c Release -o artifacts/local` from the root of a repository clone.
Add the output folder to your NuGet sources. Use the version in the file name.
Use a fresh cache when you replace a local package with another build of the same version.

## Tests

Run `./Sources/Conventions/Test-Package.ps1 -Configuration Release` with
PowerShell 7.4 or later and .NET SDK 10.0.405 or a later stable .NET 10 SDK. The script builds both development
packages and checks fresh C# and F# projects, a mixed solution and package clients.
