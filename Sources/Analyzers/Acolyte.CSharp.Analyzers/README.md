# Acolyte.CSharp.Analyzers

Use this development package to check C# code in the editor and at build
time. It contains two assemblies, one for Roslyn diagnostics and one for
the editor action. It adds no runtime dependency on the Acolyte libraries.
Use .NET SDK 10.0.405 or a later SDK with Roslyn 5.9 or newer. The editor
also needs compatible Roslyn assemblies to load the code fix.
The analyzer package uses the host compiler. Installing it does not upgrade
the compiler or change the application's target framework. See
[installation](#install), [dependencies](#analyzer-dependencies)
and [Acolyte rules](#rules).

## Install

Add the package to the project file.

```xml
<PackageReference Include="Acolyte.CSharp.Analyzers"
                  Version="1.0.0" PrivateAssets="all" />
```

With central package management, put the version in `Directory.Packages.props`
and omit it from the reference. The package enables ACO1001 and ACO1002 as
suggestions. The editor shows them. A command line build does not print them.
To change a rule, add a section to `.editorconfig`.

```ini
[*.cs]
dotnet_diagnostic.ACO1001.severity = warning
dotnet_diagnostic.ACO1003.severity = suggestion
dotnet_diagnostic.ACO2001.severity = warning
dotnet_diagnostic.ACO3003.severity = suggestion
```

To enable the other rules together, add
[Acolyte.Conventions](https://github.com/Vasar007/Acolyte.NET/blob/master/Sources/Conventions/README.md).

## Try a local build

Open `Sources/Analyzers/Acolyte.Analyzers.slnx` to work on the rules,
editor action and tests.
The main solution continues to build the runtime packages separately.

From the repository root with .NET SDK 10.0.405 and PowerShell 7.4 or later:

```powershell
./Sources/Analyzers/Acolyte.CSharp.Analyzers/Test-Package.ps1 `
    -Configuration Release
dotnet pack Sources/Analyzers/Acolyte.CSharp.Analyzers.CodeFixes `
    -c Release -o artifacts/analyzers
```

The test command runs the unit tests and builds fresh consumers of a
private package copy. The pack command keeps a local archive. Add its
directory as a local NuGet source in a test project. Use the version
from the file name.

## Analyzer dependencies

Keep the default NuGet asset selection, including `build`, and use
`PrivateAssets="all"`. Restore the following packages from nuget.org or
your mirror. NuGet resolves the analyzer assemblies separately. Each of them
stays silent until the project asks for it.

- `Meziantou.Analyzer` starts with `AcolyteMeziantouEnabled` set to `true`
  in the project. Most of its rules then raise warnings with the defaults of
  that tool, so a strict build can fail. This package lowers its errors to
  warnings. File names, commas and sealing are suggestions. MA0004 is off so
  CA2007 can follow the project's async policy.
- `Microsoft.CodeAnalysis.BannedApiAnalyzers` reads `BannedSymbols.txt`
  beside the project. For example, add
  `P:System.DateTime.UtcNow;Use a time provider` to flag direct clock reads.
- `Microsoft.CodeAnalysis.PublicApiAnalyzers` starts when the project
  contains `PublicAPI.Shipped.txt` or `PublicAPI.Unshipped.txt`.
  Keep both files together. Record released signatures in the first
  file and review changes in the second. Set `AcolytePublicApiEnabled`
  to `false` to skip this check or `true` for custom `AdditionalFiles`.

Set `AcolyteThirdPartyAnalyzersEnabled` to `false` to skip all three.
NuGet still restores the dependencies. A direct reference to a tool keeps
that tool active with its own defaults. It needs at least the version that
this package lists as a dependency. For an older version, NuGet stops the
restore with NU1605, even if the tools are off. With central transitive
pinning, the error is NU1109. Update that reference or the central version.

Project `.editorconfig` settings take precedence over package severity settings.

## Rules

See the [rule catalog](https://github.com/Vasar007/Acolyte.NET/blob/master/Docs/Rules/README.md#c-rules)
for defaults, examples, configuration and available editor fixes.
