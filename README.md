# Acolyte.NET

![Acolyte.NET](Media/AcolyteIcon.png)

[NuGet](https://www.nuget.org/packages/Acolyte.NET) · [Builds](https://github.com/Vasar007/Acolyte.NET/actions/workflows/build.yml) · [Releases](https://github.com/Vasar007/Acolyte.NET/releases) · [FOSSA](https://app.fossa.io/projects/git%2Bgithub.com%2FVasar007%2FAcolyte.NET?ref=badge_shield)

Acolyte.NET provides C# and F# helpers for sequences, argument checks and asynchronous work.
For example, `MinMax` finds both ends of a range in one pass.

- [Try the package](#try-the-package)
- [Run the console example](Acolyte.Examples/README.md)
- [Build and test the source](#build-and-test-the-source)

## Try the package

In a C# console project, install [Acolyte.CSharp](https://www.nuget.org/packages/Acolyte.CSharp).

```shell
dotnet add package Acolyte.CSharp
```

Replace the contents of `Program.cs` with this example.

```csharp
using System;
using Acolyte.Linq;

var values = new[] { 8, 3, 5 };
var (min, max) = values.MinMax();
Console.WriteLine(max - min);
```

Run `dotnet run`. The output is `5`. The [integer overload](Acolyte.NET/Libraries/Acolyte.CSharp/Linq/MinMax.cs)
requires at least one element.

For F# helpers, use [Acolyte.FSharp](https://www.nuget.org/packages/Acolyte.FSharp).
The `Acolyte.NET` package brings in both libraries.

## Build and test the source

The [example package version](Acolyte.Examples/Directory.Build.props) can differ from the [current source](Acolyte.NET/Libraries).
Start each branch from `master` and open a pull request to `master`. Run the library tests before you submit a change.

To run both test targets on Windows, use a current .NET SDK, the .NET 8 runtime and .NET Framework 4.7.2 or later.
The [build properties](Acolyte.NET/Directory.Build.props) define the library and test targets.
From the repository root, build once and run each suite separately.

```shell
dotnet build Acolyte.NET/Acolyte.NET.sln -c Release
dotnet test Acolyte.NET/Tests/Acolyte.CSharp.Tests/Acolyte.CSharp.Tests.csproj -c Release --no-build
dotnet test Acolyte.NET/Tests/Acolyte.FSharp.Tests/Acolyte.FSharp.Tests.fsproj -c Release --no-build
```

Check the output for each language and target. To run only the .NET 8 tests, add `-f net8.0` to each test command.
The [C# tests](Acolyte.NET/Tests/Acolyte.CSharp.Tests) and [F# tests](Acolyte.NET/Tests/Acolyte.FSharp.Tests)
show how the libraries handle boundary values and failures.

## License

[Apache License 2.0](LICENSE)
