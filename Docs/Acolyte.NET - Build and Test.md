# Build and test Acolyte.NET

Install the .NET 10 SDK. Clone the repository with its full history and tags
so that MinVer can determine the package version.

- [Run both test suites](#run-both-test-suites)
- [Try the packages](#try-the-packages)
- [Contribute a change](#contribute-a-change)

## Run both test suites

Run these commands from the repository root. The [build properties][properties]
define the target framework for the libraries and tests.
The restore also downloads the last release, because the pack step compares the public API with it.
To work offline, add `-p:EnablePackageValidation=false` to the restore, build and test commands
and `--no-restore` to both format commands.

```shell
dotnet restore Acolyte.NET/Acolyte.NET.sln -p:NuGetAuditMode=all
dotnet build Acolyte.NET/Acolyte.NET.sln -c Release --no-restore
dotnet test Acolyte.NET/Tests/Acolyte.CSharp.Tests/Acolyte.CSharp.Tests.csproj -c Release --no-build
dotnet test Acolyte.NET/Tests/Acolyte.FSharp.Tests/Acolyte.FSharp.Tests.fsproj -c Release --no-build
dotnet format whitespace Acolyte.NET/Acolyte.NET.sln --verify-no-changes
dotnet format style Acolyte.NET/Acolyte.NET.sln --severity warn --verify-no-changes
```

Run the [C# tests][cs] and [F# tests][fs] separately because a solution run
can skip F# tests. Make sure both runs report passing tests. Repeat the build
and both test commands with `Debug` in place of `Release`.

## Try the packages

Follow the [console example](../Acolyte.Examples/README.md) to pack the
libraries and run a client against them.

## Contribute a change

Start a branch from `master` and open a pull request to
`master`. The [release guide](../RELEASING.md#follow-a-build) explains
how to download packages from a build, publish a version and recover
from a partial upload.

[properties]: ../Acolyte.NET/Directory.Build.props
[cs]: ../Acolyte.NET/Tests/Acolyte.CSharp.Tests
[fs]: ../Acolyte.NET/Tests/Acolyte.FSharp.Tests
