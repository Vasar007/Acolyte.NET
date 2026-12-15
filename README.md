# Acolyte.NET

![Acolyte.NET](Media/AcolyteIcon.png)

[NuGet](https://www.nuget.org/packages/Acolyte.NET) · [Builds](https://github.com/Vasar007/Acolyte.NET/actions/workflows/build.yml) · [Releases](https://github.com/Vasar007/Acolyte.NET/releases) · [FOSSA](https://app.fossa.io/projects/git%2Bgithub.com%2FVasar007%2FAcolyte.NET?ref=badge_shield)

Acolyte.NET provides C# and F# helpers for sequences, argument checks and asynchronous work.
For example, `MinMax` finds both ends of a range in one pass.

- [Try the package](#try-the-package)
- [Run the console example](Acolyte.Examples/README.md)
- [Build and test the source](#build-and-test-the-source)

## Try the package

Version 3 requires .NET 10. For .NET Standard, keep the 2.x packages.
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

Install the .NET 10 SDK. Start each branch from `master` and open a pull request to `master`.
The [build properties](Acolyte.NET/Directory.Build.props) define the library and test targets.
From the repository root, build once and run each suite separately.

```shell
dotnet build Acolyte.NET/Acolyte.NET.sln -c Release
dotnet test Acolyte.NET/Tests/Acolyte.CSharp.Tests/Acolyte.CSharp.Tests.csproj -c Release --no-build
dotnet test Acolyte.NET/Tests/Acolyte.FSharp.Tests/Acolyte.FSharp.Tests.fsproj -c Release --no-build
```

The [C# tests](Acolyte.NET/Tests/Acolyte.CSharp.Tests) and [F# tests](Acolyte.NET/Tests/Acolyte.FSharp.Tests)
show how the libraries handle boundary values and failures.
See [CI and NuGet releases](RELEASING.md#follow-a-build) to find build
artifacts, publish a version or recover a partial upload.

## Upgrade to version 3

Rebuild consumers against the new packages. Use `System.HashCode` and the helpers in `Acolyte.Basic.Disposal`.
Use `ThrowIfUndefined` for enum values and `AppDomainUnhandledExceptionManager.RegisterHandler` for startup handlers.
The library supplies `UnhandledExceptionHandlerWrapper`.

Both sides of a `TwoWayDictionary` must support non-null keys.
Handle a possible null result from `XmlHelper.DeserializeFromStringXml`.
The exception types no longer support legacy formatter serialization.

## License

[Apache License 2.0](LICENSE)
