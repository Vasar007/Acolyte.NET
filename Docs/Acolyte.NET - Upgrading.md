# Upgrade Acolyte.NET

Use the [release notes][releases] to find a published version.
After you update the packages, rebuild all projects that use them.

- [C# results in 4.4](#c-results-in-44)
- [C# results in 4.3](#c-results-in-43)
- [Obsolete C# members in 4.3](#obsolete-c-members-in-43)
- [C# names in 4.3](#c-names-in-43)
- [F# functions in 4.3](#f-functions-in-43)
- [Random bounds in 4.2](#random-bounds-in-42)
- [Resource scopes in 4.1](#resource-scopes-in-41)
- [Upgrade to version 4](#upgrade-to-version-4)
- [Upgrade to version 3](#upgrade-to-version-3)

## C# results in 4.4

A factory of `ResetableLazy<T>` can no longer reset or replace the value of its own wrapper.

| Call inside the factory | Before | Since 4.4 |
| --- | --- | --- |
| `Reset()` | The wrapper lost the returned value and never disposed it | `InvalidOperationException` |
| `Value = other` | The wrapper kept `other` and never disposed the returned value | `InvalidOperationException`, before the validator runs |
| `IsValueCreated = false` | No effect | `InvalidOperationException` |

If the factory does not catch the exception, the read of `Value` throws it.
In the modes `None` and `ExecutionAndPublication`, each later read throws it again until a reset or an assignment.
Move the call out of the factory, and make it after the read. A reset or an assignment on another thread still waits for the factory.

In the mode `PublicationOnly`, a factory can read its own `Value` first. Before 4.4, a later reset in that factory could dispose the returned value too early.

## C# results in 4.3

The public API keeps all its members. These calls give another result, because the earlier one was wrong or unclear.

| Call | Before | Since 4.3 |
| --- | --- | --- |
| `XDocumentParser` with `float`, `double` or `decimal` | The culture of the computer. `1.5` was 15 with German settings | The format of the XML standard. `1,5` throws `FormatException` |
| `XDocumentParser` with another type | The culture of the computer | The invariant culture |
| `MathHelper.NumberOfDigits` | 0 for 0 and 1, 1 for 10, 2 for 100 | 1, 2 and 3 |
| `MathHelper.Percent` for `long` | Approximate for large values | Exact |
| `MathHelper.Percent` for very large `float` and `double` | Infinity | The percentage |
| `MathHelper.ToDecimalSafe` at the limits | `OverflowException` | The limit |
| `MathHelper.IsPowerOf2` for `int.MinValue` and `long.MinValue` | `true` | `false` |
| `IsEqual` for two equal infinities | `false` | `true` for a positive tolerance |
| `DateTimeExtensions.Max` | A date without its kind | The larger date with its kind |
| `value.To<int>()` for null | `NullReferenceException` | `InvalidCastException` |
| `IsAddedNotGotten` for an existing null, or if two calls create the same object | `true` for each call | `true` only for the call that stored the value |
| `TryGetKey`, `TryGetValue`, `GetOrAdd`, `GetOrAddKey` and `GetOrAddValue` with a null function, `ConcurrentHashSet.AddRange` with a null sequence | No exception or `NullReferenceException` | `ArgumentNullException` |
| `IndexOf`, `DistinctBy`, `IsAddedNotGotten`, `GetOrAdd`, the parallel loops, the constructors of `FormatString` and `ExpendableFormatString` and the methods of `TimeBasedConcurrentDictionary` with several null arguments | The exception named a later argument | The exception names the first one |
| `GetOrAddKey` of a concurrent two-way dictionary with a null value | The exception named `key` | The exception names `value` |
| `MathHelper.IsNumeric` with null, and `HasAnyFlag` with a null array | The exception named `source` | The exception names `str` and `flagsToCheck` |
| `Add` of a two-way dictionary with a null key or value | Sometimes a message about an existing pair | `ArgumentNullException` with the name of the argument |
| Checked casts of `Int128`, `Half` and types with checked operators | A wrong number | `OverflowException` |
| `CastTo` for an impossible cast | `TypeInitializationException` | `InvalidOperationException` |
| `PositiveReverse` | The highest byte of some numbers was missing | All bytes. A width that is too small throws `ArgumentException` |
| `RangeFactory.StartsWith` with a zero count at the smallest value | `ArgumentOutOfRangeException` | An empty range |
| `ToSingleString` for items with empty text | The text for an empty collection | The empty text |
| Flag helpers for a small signed enum with the sign bit | The sign bit was no flag | The sign bit is a flag |
| `TrimMilliseconds`, `GetDateTimeWithoutMilliseconds`, `RoundUp` and `RoundDown` in the hour that occurs twice in autumn | One hour too late in UTC | The same pass of the hour |
| `InverseComparer` for a comparer that returns `int.MinValue`, and `Max` or `MaxBy` with such a comparer | Not reversed, so the smallest item | Reversed, so the largest item |
| `GetDescription` and `GetEnumValueAttributes` for an enum member with the name of an inherited method, such as `Equals` or `CompareTo` | The name and no attributes | The description and the attributes |
| `EnumeratePublicInstanceProperties` for a type with an indexer, such as `List<T>` | `TargetParameterCountException` | The values of the other properties |
| `CancelIfFaulted` for a failed pooled value task, such as a channel read | The original exception, and no cancellation | `TaskFaultedException`, and the token source is canceled |
| A removal from a two-way dictionary with a comparer that fails once | One half of the pair stayed | Both halves stay |
| `TwoWayDictionary.Add` with a value comparer that fails once with something else than `ArgumentException` | The key stayed without its value | The key is gone too |
| `ToSingleString`, the `MinMax` overloads with a selector for `int`, `long`, `float`, `double`, `decimal` or their nullable forms, and the parallel loops without an index for a class that inherits `List<T>` and has its own enumerator | The order of the stored items | The order of the enumerator, as in `foreach` |
| `EnumHelper.GetValues` and `GetUniqueFlagValues` | A new list for each call | One shared read-only list |

If you add one to `NumberOfDigits`, remove the correction.
If you need the stored order of such a list, pass `list.ToArray()`.
For a localized XML value, read the text and parse it: `double.Parse(XDocumentParser.GetElementValue(element), culture)`.

The parallel loops now wait for the callbacks that already run.

- If the source fails, the returned task fails after the last running callback. A call with a synchronous source no longer throws this exception itself.
- The failure of the source comes first, then the failures of the callbacks, then a cancellation.
  A `Safe` loop never throws the failure of a callback.
- After a cancellation, the loops stop reading the source. With an already canceled token, a loop over an empty source is now canceled too.
  The `Safe` loops still read the source, because they return one result for each item.
- For an asynchronous source, a null argument now throws from the call and not from the returned task.

These fixes need no change of your code:

- Two threads can join two `ConcurrentHashSet` objects in both directions without a deadlock.
  Do not join sets in a callback of `RemoveWhere`, because the callback already holds the lock of its set.
- An abandoned object of a class derived from `FinalizingAsyncDisposable` releases its unmanaged resources once.
- `DisposeAndClearSafe` disposes the value of each entry that it removed. It leaves a value alone if another thread took it.
- `UnregisterHandler` also removes a registered handler that is only equal to the argument.
- Asynchronous disposal of one resource no longer returns to the thread of the caller.

If nobody threw the exception of a failed task, the result of `WrapResultOrExceptionAsync` holds it without a stack trace.

## Obsolete C# members in 4.3

Version 5.0 removes the members in this table. Until then, a call gives the warning CS0618.
If your project treats warnings as errors, replace the calls together with the update.

| Obsolete | Replacement |
| --- | --- |
| `DistinctBy`, `MinBy` and `MaxBy`, `Min` and `Max` with a comparer | The methods of `System.Linq` with the same names |
| `FirstOrDefault`, `LastOrDefault` and `SingleOrDefault` with a default value | The methods of `System.Linq` with the same names |
| `ZipTwo`, and `ZipThree` without a selector | `Zip` of `System.Linq` |
| `MathHelper.IsPowerOf2` | `IsPow2` of the number type, such as `int.IsPow2` |
| `NumberParityFunction.IsEven` | `IsEvenInteger` of the number type, such as `int.IsEvenInteger` |
| `EnumParser.ParseUnsafe` | `Enum.Parse` |
| `GetOrAdd(key, argument, factory)` for `ConcurrentDictionary` | `GetOrAdd(key, factory, argument)` of .NET |
| `StaticRandom` | `Random.Shared` |
| `NextInt64`, and `NextSingle` without bounds, of `RandomExtensionMethods` | The methods of `Random` with the same names |
| `DisposeSafe` for `IAsyncDisposable`, also in `Lazy<T>`, `ResetableLazy<T>` and a sequence | `DisposeSafeAsync` |

A file with `using System.Linq` and `using Acolyte.Linq` cannot call the methods with the same names as extensions (CS0121).
Until version 5.0, use the class name there, such as `Enumerable.MaxBy(items, item => item.Price)`.

These results differ after the change:

- `MinBy` and `MaxBy` of .NET skip null keys. The library passes them to the comparer. The default comparer treats null as the smallest key.
- For a list or an array, `LastOrDefault` of .NET calls the predicate from the end and stops at the first match. The library calls it for each item from the start.
- `LastOrDefault` of .NET can also skip the projections of earlier items. For example, `lines.Select(int.Parse).LastOrDefault(-1)` parses only the last line of an array.
  If each item needs a check, call `ToList()` first.
- For the same seed, `NextInt64` of .NET gives other numbers. With equal bounds, it returns the bound instead of an exception.
- For some seeds, `NextSingle` of .NET also gives other numbers. To keep the old sequence, use `random.NextSingle(0f, 1f)`.

The ranges for `decimal`, `float`, `double` and `TimeSpan` are extensions of `Random`. Use them as `Random.Shared.NextDecimal(1, 5)`.

## C# names in 4.3

For a type with both disposal interfaces, use the new [`DisposeSafeAsync`][disposal].
`DataSize` gets comparison operators and implements `IComparable<DataSize>`. New members can stop a build in two cases:

- Your own extension method `DisposeSafeAsync` for `IAsyncDisposable` conflicts with the new one (CS0121). Call yours by its class name.
- In a `switch`, a branch for `IComparable<DataSize>` now covers a later branch for `DataSize` (CS8510). Move the branch for `DataSize` up.

A compiled program keeps its own `DisposeSafeAsync`. A compiled `switch` can select the branch for `IComparable<DataSize>` after the update.

## F# functions in 4.3

The library has new functions with these names:

- `SeqEx`: `tryMin`, `tryMax`, `tryMinBy`, `tryMaxBy`, `tryAverage`, `tryAverageBy` and `tryReduce`
- `Option` and `Result`: `mapTask` and `bindTask`

If your code already has a function with one of these names, look at its calls before you rebuild.
A call can select the new function without a warning in these cases:

- An F# file opens an Acolyte module directly, such as `Acolyte.Functional.Collections.SeqEx`.
- An F# file opens an Acolyte namespace, and your own module or its alias has the same name as an Acolyte module.
  An example is `Company.SeqEx`.
- A C# file imports an Acolyte module with `using static`. The call can also become ambiguous.

In F#, the last `open` wins. To keep your own function, use its full name.
You can also give your module a unique alias, such as `module CompanySeq = Company.SeqEx`.

```fsharp
open Company
open Acolyte.Functional.Collections

// Company.SeqEx.tryMax ignores NaN in this example.
let known = Company.SeqEx.tryMax [ nan; 3.0 ] // Some 3.0
let raw = SeqEx.tryMax [ nan; 3.0 ] // Some nan, like Seq.max
```

`SeqEx.skipSafe` now stops as soon as a short source ends. In 4.2 it asked the source for one more item.
`ListEx.skipSafe` now returns the rest of the same list instead of a copy. The items and their order stay the same.

## Random bounds in 4.2

Pass finite bounds to the Acolyte overloads of `NextSingle` and `NextDouble`.
The maximum must exceed the minimum. With one bound, the minimum is zero.
The same rules apply to `StaticRandom` and `ThreadSafeRandom`.

In 4.1, a NaN bound consumed a sample and returned NaN. A range from negative to positive infinity also returned NaN.
With one infinite bound, the result depended on the interval.
For example, `NextDouble(0, double.PositiveInfinity)` returned either NaN or `double.MaxValue`.
The call `NextDouble(double.NegativeInfinity, 1)` returned negative infinity.

In 4.2, any NaN or infinite bound throws `ArgumentOutOfRangeException` before the generator draws a sample.
The exception names the first invalid bound, starting with `minValue`.
If your code uses NaN to mark a missing bound, handle it before the call.
For the full finite range, use `double.MinValue` and `double.MaxValue` or their `float` equivalents.
The upper bound stays exclusive.

The bounded `NextDecimal` overloads now check the generator first, like `NextSingle` and `NextDouble`.
If the generator is null and the bounds are invalid, the call throws `ArgumentNullException` for `random`.

## Resource scopes in 4.1

Import `Acolyte.Collections` to use `scope.Capture(resource)` for both `IDisposable` and `IAsyncDisposable`.
The extension for `IAsyncDisposable` registers the resource immediately and returns it with its original type.
Only cleanup can require `await`.
Use `TryRelease` to take ownership without disposal, or `TryDispose` and `TryDisposeAsync` for immediate cleanup.

Use `await using` for mixed resources. It prefers `DisposeAsync` for a resource with both interfaces.
Synchronous disposal calls `Dispose` on such a resource. For example, an `AsyncDisposableAction` needs
asynchronous disposal to run its callback. If any resource supports only asynchronous disposal,
`Dispose` throws before cleanup. The scope stays open for `DisposeAsync`.

The scope reports failures through trace warnings by default. Set `ThrowOnError = true` to receive
the original exception or an `AggregateException` after all cleanup attempts.
Register resources before disposal begins. A late registration of a non-null resource now throws
`ObjectDisposedException` instead of leaving it outside cleanup.

`scope.DisposeSafe()` still means synchronous disposal. For asynchronous cleanup with tracing,
use `await scope.DisposeSafeAsync()` since 4.3. If an explicit call such as
`lazy.DisposeSafe<DisposableScope>()` becomes ambiguous, use `lazy.DisposeSafe()` for synchronous cleanup.
If nullable analysis then reports `CS8620`, declare the variable as `Lazy<DisposableScope?>`.

## Upgrade to version 4

The version 4 API targets .NET 10. C# can supply the [argument name][names] for
you, so calls such as `name.ThrowIfNull()` no longer need `nameof(name)`.

### Empty GUIDs

For an empty GUID, `id.ThrowIfEmpty()` now throws `ArgumentOutOfRangeException`.
Update tests that expect the exact type `ArgumentException`. A catch clause for
`ArgumentException` still handles the new exception.

### Enum validation

Use `value.ThrowIfUndefined()` for any enum. Remove the `assertOnFlags`
argument. Ordinary enums require a declared value. For a `[Flags]` enum,
the guard also accepts a bitwise OR of complete declared values.

For example, if the only declared flags are `3` and `6`, their union `7`
is valid. The guard rejects `1` because it is only part of a declared flag.

For flags, calls that omit `assertOnFlags` or pass `false` now reject unknown bits
and zero without a name. If you passed `true`, valid combinations now pass
even without a name of their own. Use `Enum.IsDefined(value)` to require
an exact name.

If you used `ThrowIfInvalidFlags()` in an earlier source build, replace it
with `ThrowIfUndefined()`.

### Dictionaries

On a concrete `Dictionary<TKey, TValue>`, `ThrowIfContainsNullValue()` now
checks the values. In version 3 the guard sometimes accepted a null value. It
read the key and value as a pair.

### Type guards

The first string in a [type guard][types] sets the error message.
Omit it to use the default. Use `paramName:` to set the parameter name,
as in `type.ThrowIfIsAssignableTo(target, paramName: "candidate")`.

If you used an earlier source build, update these calls.

- For a custom message, replace
  `type.ThrowIfDisposableWithCustomError("Cannot own resources.")` with
  `type.ThrowIfDisposable("Cannot own resources.")`.
- To keep the parameter name, replace `type.ThrowIfDisposable("resource")`
  with `type.ThrowIfDisposable(paramName: "resource")`.

## Upgrade to version 3

Version 3 requires .NET 10. For .NET Standard, keep the 2.x packages.

- Use `System.HashCode` and the helpers in `Acolyte.Basic.Disposal`.
- Use `ThrowIfUndefined` for enum values.
- Register startup handlers with `AppDomainUnhandledExceptionManager.RegisterHandler`.
  The library supplies `UnhandledExceptionHandlerWrapper`.
- Use types that support non-null keys on both sides of `TwoWayDictionary`.
- Handle a possible null result from `XmlHelper.DeserializeFromStringXml`.
- Remove any reliance on legacy formatter serialization for exceptions.

[releases]: https://github.com/Vasar007/Acolyte.NET/releases
[disposal]: Acolyte.NET%20-%20Disposal.md
[names]: Acolyte.NET%20-%20Guards.md#report-an-argument-name
[types]: ../Sources/Libraries/Acolyte.CSharp/Assertions/Extensions/TypeThrowExtensions.cs
