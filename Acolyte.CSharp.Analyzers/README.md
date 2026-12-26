# Acolyte.CSharp.Analyzers

Use this development package to check C# code in the editor and at build
time. It contains two assemblies, one for Roslyn diagnostics and one for
the editor action. It adds no runtime dependency on the Acolyte libraries.
It is independent of the runtime bundle and its release workflow.
Use .NET SDK 10 or later for the full set of checks. See
[package setup](#try-a-local-build), [dependencies](#analyzer-dependencies)
and [Acolyte rules](#rules).

## Try a local build

Open `Acolyte.CSharp.Analyzers.slnx` to work on the rules, editor action and tests.
The main solution continues to build the runtime packages separately.

From the repository root with .NET SDK 10 and PowerShell 7.4 or later:

```powershell
pwsh -NoProfile -File Acolyte.CSharp.Analyzers/Test-Package.ps1 -Configuration Release
dotnet pack Acolyte.CSharp.Analyzers/Acolyte.CSharp.Analyzers.CodeFixes -c Release -o artifacts/analyzers
```

The test command runs the unit tests and builds fresh consumers of a
private package copy. The pack command keeps a local archive. Add its
directory as a local NuGet source in a test project. Use the actual version
in the filename in place of `VERSION`. With central package management,
put the version in `Directory.Packages.props`.

```xml
<PackageReference Include="Acolyte.CSharp.Analyzers" Version="VERSION" PrivateAssets="all" />
```

Start with suggestions. To change one rule in your project, add a section
to `.editorconfig`. The built-in rules and existing warning policy still apply.

```ini
[*.cs]
dotnet_diagnostic.ACO1001.severity = suggestion
dotnet_diagnostic.ACO1003.severity = suggestion
dotnet_diagnostic.ACO2001.severity = warning
dotnet_diagnostic.ACO3003.severity = suggestion
```

## Analyzer dependencies

Keep the default NuGet asset selection, including `build`, and use
`PrivateAssets="all"`. Restore the following packages from nuget.org or
your mirror. NuGet resolves the analyzer assemblies separately.

- `Meziantou.Analyzer` runs automatically. Missing cancellation tokens
  and time providers raise warnings. File names, commas and sealing are
  suggestions. MA0004 is off so CA2007 can follow the project's async policy.
- `Microsoft.CodeAnalysis.BannedApiAnalyzers` reads `BannedSymbols.txt`
  beside the project. For example, add
  `P:System.DateTime.UtcNow;Use a time provider` to flag direct clock reads.
- `Microsoft.CodeAnalysis.PublicApiAnalyzers` starts when the project
  contains `PublicAPI.Shipped.txt` or `PublicAPI.Unshipped.txt`.
  Keep both files together. Record released signatures in the first
  file and review changes in the second. Set `AcolytePublicApiEnabled`
  to `false` to skip this check or `true` for custom `AdditionalFiles`.

Set `AcolyteThirdPartyAnalyzersEnabled` to `false` to run only Acolyte
and your own analyzers. NuGet still restores the dependencies. A direct
reference to a tool keeps that tool active. Project `.editorconfig`
settings take precedence over package severity settings.

## Rules

Only ACO1001 and ACO1002 in this table are on by default. Both report information.
For build output, select warning or error, or inspect a compiler SARIF
log. The default console output can omit information messages.
Enable any other rule by setting its severity. Set `none` to disable a rule.

| ID | What to review |
| --- | --- |
| ACO1001 | Missing trailing comma in a multiline enum, object initializer or collection initializer. |
| ACO1002 | A library grants internal access to a test assembly. Includes SDK-generated attributes. |
| ACO1003 | A simple wrapped call mixes arguments on a line or misplaces its closing parenthesis. |
| ACO1004 | More than three consecutive standalone `//` lines. Keep useful explanations. |
| ACO2001 | An explicit `GetHashCode` override uses XOR or lacks a recognized `System.HashCode` pattern. |
| ACO2002 | A concrete class has no obvious extension point. Sealing an existing public class can break consumers. |
| ACO2003 | A type is nested. Consider a separate file or a file-local type. |
| ACO2004 | An optional method or constructor parameter. Excludes cancellation tokens, caller information and inherited contracts. |
| ACO2005 | A public string property has a URL or URI suffix. Consider a typed link where the contract permits it. |
| ACO2006 | A direct UTC clock read when `TimeProvider` is available. |
| ACO2007 | A public method returns a tuple directly or through `Task` or `ValueTask`. |
| ACO2008 | A console key read without a recognized input redirection guard. |
| ACO3001 | A test class lacks an explicit public constructor, or a protected one on an abstract class. |
| ACO3002 | A test uses the name `sut` for a parameter or local variable. |
| ACO3003 | A test method takes a tuple parameter. Values inside untyped data rows are outside this rule. |
| ACO3004 | An NUnit case source does not name a separate source type. |

ACO1002 checks the assembly that grants access. By default it recognizes
names ending in `.Tests`, `.UnitTests` or `.IntegrationTests`. To replace the
convention with an exact list, put this in the granting project's
`.globalconfig`. Names ignore case and omit the public key.

```ini
is_global = true
acolyte_test_assemblies = Example.Checks, Example.Tests
```

## Limits

Only ACO1001 offers an edit. It inserts one comma and preserves the
surrounding text. The closing brace must follow the last item on a later
line. It skips directives and invalid lists. The editor action uses the
original document snapshot so the workspace can reject stale edits.
There is no bulk fix. Test the action in your editor before wider use.

The test rules look for recognized xUnit, NUnit and MSTest attributes.
The design rules are advice. The hash rule checks for calls and XOR,
without proving data flow. The console rule recognizes simple guards
and early exits. It cannot infer a wrapper's behavior.
Keep old findings separate from new ones when reviewing a change.
Remove the package reference and its optional configuration to roll back.
