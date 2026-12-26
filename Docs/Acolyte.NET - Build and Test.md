# Build and test Acolyte.NET

Install .NET SDK 10.0.405 or a later stable .NET 10 SDK.
Run `dotnet --version` in the repository root to check [global.json](../global.json).
Clone the repository with its full history and tags
so that MinVer can determine the package version.

- [Run both test suites](#run-both-test-suites)
- [Try the packages](#try-the-packages)
- [Contribute a change](#contribute-a-change)

## Choose a solution

| Open | Purpose |
| --- | --- |
| [Acolyte.NET](../Sources/Acolyte.NET.slnx) | Libraries and unit tests |
| [Acolyte.Analyzers](../Sources/Analyzers/Acolyte.Analyzers.slnx) | Analyzers, fixes, conventions and analyzer tests |
| [Acolyte.Examples](../Sources/Examples/Acolyte.Examples.slnx) | Console application that uses NuGet packages |

Run [benchmarks](../Sources/Benchmarks/README.md) and [package tests](../Sources/Tests/Acolyte.PackageTests/README.md)
separately. The package tests need the output of the library build.

## Run both test suites

Run these commands from the repository root. The [build properties][properties]
define the target framework for the libraries and tests.
The restore also downloads the last release, because the pack step compares the public API with it.
To work offline, add `-p:EnablePackageValidation=false` to the restore, build and test commands
and `--no-restore` to both format commands.

```shell
dotnet restore Sources/Acolyte.NET.slnx -p:NuGetAuditMode=all
dotnet build Sources/Acolyte.NET.slnx -c Release --no-restore
dotnet test Sources/Tests/Acolyte.CSharp.Tests/Acolyte.CSharp.Tests.csproj -c Release --no-build
dotnet test Sources/Tests/Acolyte.FSharp.Tests/Acolyte.FSharp.Tests.fsproj -c Release --no-build
dotnet format whitespace Sources/Acolyte.NET.slnx --verify-no-changes
dotnet format style Sources/Acolyte.NET.slnx --severity warn --verify-no-changes
```

Run the [C# tests][cs] and [F# tests][fs] separately because a solution run
can skip F# tests. Make sure both runs report passing tests. Repeat the build
and both test commands with `Debug` in place of `Release`.

## Check Roslyn compatibility

The C# analyzer, code fix and test generator use one Roslyn version from
[Directory.Packages.props](../Sources/Directory.Packages.props). Keep it compatible
with the compiler in the minimum SDK. Check that the local NuGet emits ACO1001.
A skipped analyzer can produce [CS9057](https://learn.microsoft.com/dotnet/csharp/language-reference/compiler-messages/source-generator-errors).

Use the test project override to try newer editor APIs without changing the
Roslyn references of the shipped assemblies.

```shell
dotnet test Sources/Tests/Acolyte.CSharp.Analyzers.Tests -c Release -p:AcolyteTestWorkspaceVersion=5.13.0
```

## Try the packages

Follow the [console example](../Sources/Examples/README.md) to pack the
libraries and run a client against them.

## Contribute a change

Start a branch from `master` and open a pull request to
`master`. The [release guide](../RELEASING.md#follow-a-build) explains
how to download packages from a build, publish a version and recover
from a partial upload.

[properties]: ../Sources/Directory.Build.props
[cs]: ../Sources/Tests/Acolyte.CSharp.Tests
[fs]: ../Sources/Tests/Acolyte.FSharp.Tests
