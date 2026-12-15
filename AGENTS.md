# AGENTS.md

This file provides guidance to coding agents when working with code in this repository.

## Project Overview

**Acolyte.NET** — a helper library of classes, static helpers, and extension methods for everyday .NET work. Published as three NuGet packages: `Acolyte.CSharp`, `Acolyte.FSharp`, and the umbrella `Acolyte.NET` (which depends on the other two).

## Repo Layout Quirk

This repo holds **two solutions**, both nested one level below the repo root:

- `Acolyte.NET/Acolyte.NET.sln` — the package solution; the only one CI builds and ships.
- `Acolyte.Examples/Acolyte.Examples.sln` — consumer examples (currently `Acolyte.Examples.ConsoleApp`). CI does **not** build this; it depends on the published NuGet package version pinned in `Acolyte.Examples/Directory.Build.props` (`AcolyteNETPackageVersion`), not on project references.

`dotnet` commands accept the folder name (e.g. `dotnet restore Acolyte.NET`) — that resolves to the `.sln` inside.

| Path                                          | What lives there                                                   |
|-----------------------------------------------|--------------------------------------------------------------------|
| `Acolyte.NET/Libraries/Acolyte.CSharp/`       | C# extension methods and helpers (the bulk of the library)         |
| `Acolyte.NET/Libraries/Acolyte.FSharp/`       | F# functional helpers (`.fsproj`)                                  |
| `Acolyte.NET/Libraries/Acolyte.NET/`          | Umbrella meta-package that bundles the C# + F# libs                |
| `Acolyte.NET/Tests/Acolyte.CSharp.Tests/`     | xUnit + Moq tests for the C# lib                                   |
| `Acolyte.NET/Tests/Acolyte.FSharp.Tests/`     | xUnit + Unquote tests for the F# lib (`.fsproj`)                   |
| `Acolyte.NET/Tests/Acolyte.Tests.Common/`     | Shared test helpers (referenced by both test projects)             |
| `Acolyte.Examples/`                           | Standalone example solution; not built by CI                       |
| `Media/`                                      | Package icon assets (included in the .nupkg)                       |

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

## Skills That Apply Here

This is a C# + F# library repo, so a subset of the personal-marketplace `dotnet-backend-dev` skills applies — primarily `generate-xml-docs`, `create-exception`, `create-primitive-wrapper`, and `create-tests` (xUnit / Moq / Unquote — not NUnit / FluentAssertions, despite the skill description). The repo does **not** use NSwag, EF Core, Mapperly, ASP.NET Core, NSwag, Clean-Architecture-with-DDD layering, configuration options, session logging, or external service clients — do not apply those skills or force their patterns into this codebase. Public API surface should keep its existing extension-method / static-helper shape.

## Local files

Change the targets in the shared properties file. Keep local agent configuration out of Git.
