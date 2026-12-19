# Acolyte.NET

[![NuGet version]][gallery] [![Build on master]][ci] [![CodeQL on master]][scan]

![Acolyte.NET](https://raw.githubusercontent.com/Vasar007/Acolyte.NET/master/Media/AcolyteIcon.png)

Acolyte.NET provides C# and F# helpers for sequences, argument checks and asynchronous work.
For example, `MinMax` finds both ends of a range in one pass.

- [Try the package](#try-the-package)
- [Run the console example](https://github.com/Vasar007/Acolyte.NET/blob/master/Acolyte.Examples/README.md)
- [Build and test the source](#build-and-test-the-source)
- [Read the release notes](https://github.com/Vasar007/Acolyte.NET/releases)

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

Run `dotnet run`. The output is `5`. The [integer overload][minmax]
requires at least one element.

For F# helpers, use [Acolyte.FSharp](https://www.nuget.org/packages/Acolyte.FSharp).
The `Acolyte.NET` package brings in both libraries.

## Build and test the source

Install the .NET 10 SDK. Start each branch from `master` and open a pull request to `master`.
The [build properties][properties] define the library and test targets.
From the repository root, build once and run each suite separately.

```shell
dotnet build Acolyte.NET/Acolyte.NET.sln -c Release
dotnet test Acolyte.NET/Tests/Acolyte.CSharp.Tests/Acolyte.CSharp.Tests.csproj -c Release --no-build
dotnet test Acolyte.NET/Tests/Acolyte.FSharp.Tests/Acolyte.FSharp.Tests.fsproj -c Release --no-build
```

The [C# tests][csharp-tests] and [F# tests][fsharp-tests]
show how the libraries handle boundary values and failures.
See [CI and NuGet releases][release] to find build
artifacts, publish a version or recover a partial upload.

## Argument names in C# guards

In the source build, you can call `name.ThrowIfNull()` or
`count.ThrowIfValueIsOutOfRange(1, 10)`. C# supplies the expression
for the exception's `ParamName`. For example, `names[0].ThrowIfNull()`
reports `names[0]`. To report a shorter name, pass it explicitly,
as in `names[0].ThrowIfNull(nameof(names))`.

To leave the name unset, use `names[0].ThrowIfNull(paramName: null)`.
If the name follows a flag or the range bounds, use `expression: null`,
as in `count.ThrowIfValueIsOutOfRange(1, 10, expression: null)`.

The extensions use standard .NET guards and return the input for use in
expressions such as `count.ThrowIfNegative()`. In an async method, use
`task.ThrowIfNullDiscard();` to validate a task without returning another
task to await. Then await the original task where you need its result.

If `input` is an `int?`, use `int count = input.ThrowIfNull();` to get its value.
For an empty GUID, supply a message with `id.ThrowIfEmptyWithCustomError("Missing ID.")`
or a factory with `id.ThrowIfEmpty(() => new InvalidOperationException())`.

For string ranges, pass just the bounds, as in
`key.ThrowIfValueIsOutOfRange("a", "z")`. With three positional strings,
the first string is the name and the next two are the bounds.

## Upgrade to version 4

### Type guards

All seven type guards take a custom message as their first string argument.
Replace `type.ThrowIfDisposableWithCustomError("Cannot own resources.")` with
`type.ThrowIfDisposable("Cannot own resources.")`. To keep a parameter label,
change `type.ThrowIfDisposable("resource")` to `type.ThrowIfDisposable(paramName: "resource")`.
The same applies to `type.ThrowIfIsAssignableTo(target, paramName: "candidate")`.
Omit the message to use the default. Rebuild callers after the upgrade.

### Enum validation

Use `value.ThrowIfUndefined()` for any enum. Replace calls to
`ThrowIfInvalidFlags()` and remove the `assertOnFlags` argument from old calls.
Ordinary enums require a declared value. For a `[Flags]` enum, the guard also
accepts a bitwise OR of complete declared values. Zero must have a name.

For example, if the only declared flags are `3` and `6`, their union `7` is
valid. The value `1` is only part of a declared flag, so the guard rejects it.

Existing calls without a mode now reject unknown bits and unnamed zero.
If you used `assertOnFlags: true`, valid combinations now pass even without
a name of their own. Use `Enum.IsDefined(value)` to require an exact name.

## Upgrade to version 3

Rebuild consumers against the new packages. Use `System.HashCode` and the helpers in `Acolyte.Basic.Disposal`.
Use `ThrowIfUndefined` for enum values and `AppDomainUnhandledExceptionManager.RegisterHandler` for startup handlers.
The library supplies `UnhandledExceptionHandlerWrapper`.

Both sides of a `TwoWayDictionary` must support non-null keys.
Handle a possible null result from `XmlHelper.DeserializeFromStringXml`.
The exception types no longer support legacy formatter serialization.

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
[minmax]: https://github.com/Vasar007/Acolyte.NET/blob/master/Acolyte.NET/Libraries/Acolyte.CSharp/Linq/MinMax.cs
[properties]: https://github.com/Vasar007/Acolyte.NET/blob/master/Acolyte.NET/Directory.Build.props
[csharp-tests]: https://github.com/Vasar007/Acolyte.NET/tree/master/Acolyte.NET/Tests/Acolyte.CSharp.Tests
[fsharp-tests]: https://github.com/Vasar007/Acolyte.NET/tree/master/Acolyte.NET/Tests/Acolyte.FSharp.Tests
[release]: https://github.com/Vasar007/Acolyte.NET/blob/master/RELEASING.md#follow-a-build
