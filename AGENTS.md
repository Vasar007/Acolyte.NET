# AGENTS.md

Run all commands from the repository root.

## Projects

Acolyte.NET provides C# and F# helpers. The `Acolyte.NET` package depends on both `Acolyte.CSharp` and `Acolyte.FSharp`.
The packages use the icons in `Media/`.

- `Acolyte.NET/Acolyte.NET.sln` contains the libraries under `Libraries/` and the tests under `Tests/`.
- `Acolyte.Examples/Acolyte.Examples.sln` contains the console app. It consumes NuGet packages.
- `Acolyte.NET/Tests/Acolyte.PackageTests` checks the built packages. The solution does not contain these programs.
- The C# tests use xUnit and Moq. The F# tests use xUnit and Unquote. Both use the shared test helpers in `Acolyte.Tests.Common`.

## Build and test

Run these commands from the repository root with a full Git history and all tags.

```shell
dotnet restore Acolyte.NET/Acolyte.NET.sln -p:NuGetAuditMode=all
dotnet build Acolyte.NET/Acolyte.NET.sln -c Release --no-restore
dotnet test Acolyte.NET/Tests/Acolyte.CSharp.Tests/Acolyte.CSharp.Tests.csproj -c Release --no-build
dotnet test Acolyte.NET/Tests/Acolyte.FSharp.Tests/Acolyte.FSharp.Tests.fsproj -c Release --no-build
dotnet format whitespace Acolyte.NET/Acolyte.NET.sln --verify-no-changes
dotnet format style Acolyte.NET/Acolyte.NET.sln --severity warn --verify-no-changes
dotnet pack Acolyte.NET/Acolyte.NET.sln -c Release --no-build -o artifacts
```

- Keep AnyCPU. Run both Debug and Release. Run the F# project explicitly because solution test discovery can skip it.
- Read `Acolyte.NET/Directory.Build.props` for the target frameworks, language versions and compiler rules.
- Change package versions in `Acolyte.NET/Directory.Packages.props`. Keep the library feed in `Acolyte.NET/NuGet.Config` on nuget.org.
- Keep nullable analysis and warnings as errors. Fix the source of each warning. The C# style rules live in `Acolyte.NET/.editorconfig`.
- MinVer reads tags with the prefix `v`. Keep the same version for all packages. The example uses `AcolyteNETPackageVersion` in `Acolyte.Examples/Directory.Build.props`.

## Branches and continuous integration

Start a short branch from `master` for each issue. Open a PR to `master` with the template in `.github/pull_request_template.md`.
GitHub Actions runs the build and CodeQL. Dependabot targets the default branch. A normal push or PR must never publish a package.

## Library conventions

Keep extension methods and static helpers consistent with the public API.
Follow the existing C# conventions for XML comments, exceptions and primitive wrappers.
Use the test framework of the project that you change. Avoid application layers and web service conventions in this library.

## Local files

Change the targets in the shared properties file. Keep local agent configuration out of Git.
