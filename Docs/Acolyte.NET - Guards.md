# C# argument guards

These examples use the version 4 API. If your package lacks a method,
[build the packages from source](Acolyte.NET%20-%20Build%20and%20Test.md#try-the-packages). Add
`using Acolyte.Assertions;` to call the [extension methods][extensions].
They use standard .NET guards where available.

- [Report an argument name](#report-an-argument-name)
- [Use the return value](#use-the-return-value)
- [Set bounds and messages](#set-bounds-and-messages)

## Report an argument name

If you omit the name, C# supplies the expression you pass to the guard.
For example, if the first entry in `names` is null, `names[0].ThrowIfNull()`
throws an `ArgumentNullException` with `ParamName` set to `names[0]`.

To report the name of the array, use `names[0].ThrowIfNull(nameof(names))`.
To leave the name unset, use `names[0].ThrowIfNull(paramName: null)`.
When the name follows a flag or range bounds, use `expression: null`,
as in `count.ThrowIfValueIsOutOfRange(1, 10, expression: null)`.

## Use the return value

Most guards return the input on success, so you can use the result in
an expression such as `int size = count.ThrowIfNegative();`.
If `input` is an `int?`, use `int count = input.ThrowIfNull();` to get its value.

In an async method, `task.ThrowIfNullDiscard();` returns `void`, so there
is no task to await at that call. Await the original task where you need
its result.

## Set bounds and messages

The `ThrowIfLessThan` and `ThrowIfLessThanOrEqual` guards require version 4.2 or later.
Use `value.ThrowIfLessThan(minimum)` to allow the minimum.
Use `value.ThrowIfLessThanOrEqual(minimum)` to require a larger value.
Both extensions call the matching .NET guards, which use `IComparable<T>.CompareTo`.
For floating-point numbers, NaN sorts before every number, including negative infinity.
Both guards reject NaN against a numeric minimum. If the minimum is NaN, any number passes.
If both inputs are NaN, only `ThrowIfLessThan` accepts the value.
To reject NaN in either input, call `ThrowIfNaN` on each one first. To reject infinities too, use `ThrowIfNotFinite`.

The floating-point guards use .NET equality to check for NaN and the two infinities.
For a custom floating-point type, `Equals` must treat all NaN values as equal to `T.NaN`.

For example, `size.ThrowIfLessThan(0m)` accepts a decimal zero with either sign.
`ThrowIfNegative` checks the sign.

Both bounds of `key.ThrowIfValueIsOutOfRange("a", "z")` are inclusive.
If you pass three positional strings, the first is the parameter name and
the next two are the bounds.

For an empty GUID, supply a message with
`id.ThrowIfEmptyWithCustomError("Missing ID.")` or an exception factory
with `id.ThrowIfEmpty(() => new InvalidOperationException())`.
See [type guards and enum validation][upgrade] for version 4 changes.

[extensions]: ../Acolyte.NET/Libraries/Acolyte.CSharp/Assertions/Extensions
[upgrade]: Acolyte.NET%20-%20Upgrading.md#upgrade-to-version-4
