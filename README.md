# Acolyte.NET

[![NuGet version]][gallery] [![Build on master]][ci] [![CodeQL on master]][scan]

![Acolyte.NET](https://raw.githubusercontent.com/Vasar007/Acolyte.NET/master/Media/AcolyteIcon.png)

Acolyte.NET provides C# and F# helpers for sequences, argument validation
and asynchronous work on .NET 10.

## Try the package

Choose [Acolyte.CSharp][cs] or [Acolyte.FSharp][fs] for one language.
Install [Acolyte.NET][gallery] for both.

In a C# console project, run `dotnet add package Acolyte.CSharp`.
Replace the contents of `Program.cs` with this example.

```csharp
using System;
using Acolyte.Linq;

var values = new[] { 8, 3, 5 };
var (min, max) = values.MinMax();
Console.WriteLine(max - min);
```

Run `dotnet run`. The output is `5`. [MinMax][minmax] finds both bounds
of a nonempty sequence of integers in one call.

## Guides

- [Build and try the optional C# analyzers and editor fix locally](https://github.com/Vasar007/Acolyte.NET/blob/master/Sources/Analyzers/Acolyte.CSharp.Analyzers/README.md)
- [Check F# projects at build time](https://github.com/Vasar007/Acolyte.NET/blob/master/Sources/Analyzers/Acolyte.FSharp.Analyzers/README.md)
- [Browse analyzer rules, examples and fixes](https://github.com/Vasar007/Acolyte.NET/blob/master/Docs/Rules/README.md)
- [Run the console example][example]
- [Use C# argument guards][guards]
- [Random durations][random]
- [Data sizes][sizes]
- [Dispose resources][disposal]
- [White space][white-space]
- [Parent directory names][parent]
- [Map and bind F# tasks][tasks]
- [Empty F# sequences][empty]
- [Nullable values and F# options][options]
- [Trimmed and Native AOT applications][trimming]
- [Upgrade to a new version][upgrade]
- [Build and test the source][build]
- [Share C# and F# build settings and check local NuGet packages](https://github.com/Vasar007/Acolyte.NET/blob/master/Sources/Conventions/README.md)
- [Explore the performance studies on the wiki][wiki]
- [Read the release notes][releases]

## License

[![Apache License 2.0][license-badge]][license] [![FOSSA Status][fossa]][report]

[license-badge]: https://img.shields.io/github/license/Vasar007/Acolyte.NET
[license]: https://github.com/Vasar007/Acolyte.NET/blob/master/LICENSE
[fossa]: https://app.fossa.io/api/projects/git%2Bgithub.com%2FVasar007%2FAcolyte.NET.svg?type=shield
[report]: https://app.fossa.io/projects/git%2Bgithub.com%2FVasar007%2FAcolyte.NET?ref=badge_shield

[nuget version]: https://img.shields.io/nuget/v/Acolyte.NET.svg
[build on master]: https://github.com/Vasar007/Acolyte.NET/actions/workflows/build.yml/badge.svg?branch=master
[codeql on master]: https://github.com/Vasar007/Acolyte.NET/actions/workflows/codeql-analysis.yml/badge.svg?branch=master
[gallery]: https://www.nuget.org/packages/Acolyte.NET
[ci]: https://github.com/Vasar007/Acolyte.NET/actions/workflows/build.yml?query=branch%3Amaster
[scan]: https://github.com/Vasar007/Acolyte.NET/actions/workflows/codeql-analysis.yml?query=branch%3Amaster
[cs]: https://www.nuget.org/packages/Acolyte.CSharp
[fs]: https://www.nuget.org/packages/Acolyte.FSharp
[minmax]: https://github.com/Vasar007/Acolyte.NET/blob/master/Sources/Libraries/Acolyte.CSharp/Linq/MinMax.cs
[example]: https://github.com/Vasar007/Acolyte.NET/blob/master/Sources/Examples/README.md
[guards]: https://github.com/Vasar007/Acolyte.NET/blob/master/Docs/Acolyte.NET%20-%20Guards.md
[random]: https://github.com/Vasar007/Acolyte.NET/blob/master/Docs/Acolyte.NET%20-%20Random%20durations.md
[sizes]: https://github.com/Vasar007/Acolyte.NET/blob/master/Docs/Acolyte.NET%20-%20Data%20sizes.md
[disposal]: https://github.com/Vasar007/Acolyte.NET/blob/master/Docs/Acolyte.NET%20-%20Disposal.md
[trimming]: https://github.com/Vasar007/Acolyte.NET/blob/master/Docs/Acolyte.NET%20-%20Trimming.md
[white-space]: https://github.com/Vasar007/Acolyte.NET/blob/master/Docs/Acolyte.NET%20-%20White%20space.md
[parent]: https://github.com/Vasar007/Acolyte.NET/blob/master/Docs/Acolyte.NET%20-%20Parent%20directory%20names.md
[tasks]: https://github.com/Vasar007/Acolyte.NET/blob/master/Docs/Acolyte.NET%20-%20Task%20results.md
[empty]: https://github.com/Vasar007/Acolyte.NET/blob/master/Docs/Acolyte.NET%20-%20Empty%20sequences.md
[options]: https://github.com/Vasar007/Acolyte.NET/blob/master/Docs/Acolyte.NET%20-%20Nullable%20values%20and%20options.md
[upgrade]: https://github.com/Vasar007/Acolyte.NET/blob/master/Docs/Acolyte.NET%20-%20Upgrading.md
[build]: https://github.com/Vasar007/Acolyte.NET/blob/master/Docs/Acolyte.NET%20-%20Build%20and%20Test.md
[wiki]: https://github.com/Vasar007/Acolyte.NET/wiki/Performance-Optimization-and-Bug-Hunting
[releases]: https://github.com/Vasar007/Acolyte.NET/releases
