# Acolyte.NET benchmarks

Run from the repository root with .NET SDK 10.0.405 or a later stable .NET 10 SDK. This project has no package output.
Folders and namespaces follow the test areas. The `Helpers` folder holds shared inputs.
Use a filter such as `"*Benchmarks.Basic.Randomness.*"` for one area.

```shell
dotnet run -c Release --project Sources/Benchmarks -- --list flat
dotnet run -c Release --project Sources/Benchmarks -- --filter "*EnumBenchmarks*" --job Dry
dotnet run -c Release --project Sources/Benchmarks -- --filter "*EnumBenchmarks*" --allStats
```

Use `"*CollectionBenchmarks*"` for arrays and dictionaries. For early failures, use `"*EarlyDuplicateBenchmarks*"`.
The failure time includes exception handling. Use `"*LargeArrayBenchmarks*"` to check growth beyond the reservation limit. To cover iterators and small values, use `"*SequenceBenchmarks*"` and `"*ScalarBenchmarks*"`.
The suite samples each C# guard family. It does not time every overload.
Record the revision, operating system, CPU, SDK and runtime. Run one job at a time. Compare the same inputs and settings across revisions.
The memory column measures allocations during the operation.

## Random ranges, data sizes, text and paths

Use the same SDK and inputs on both revisions. To compare existing calls with 4.1.0, copy these files into its benchmark project:

- `Basic/Randomness/RandomRangeBenchmarks.cs`
- `Common/TextFormattingBenchmarks.cs`
- `Numeric/NumericConverterBenchmarks.cs`

Run one launch on 4.1.0, two launches on the candidate and a final launch on 4.1.0.
Give each command its own output directory. The example runs the candidate.
For additional inputs, use the filters `"*SharedDurationBenchmarks*"`, `"*DataSizeUnitBenchmarks*"`, `"*WhiteSpaceInputBenchmarks*"` and `"*PathHelperBenchmarks*"`.

```powershell
$env:DOTNET_TieredCompilation = '0'
dotnet run -c Release --project Sources/Benchmarks -- --filter "*RandomRangeBenchmarks*" "*TextFormattingBenchmarks*" "*NumericConverterBenchmarks*" --launchCount 2 --warmupCount 4 --iterationCount 8 --iterationTime 150 --outliers DontRemove --allStats --exporters JSON --artifacts BenchmarkDotNet.Artifacts/candidate
```

Each case measures one call on one thread. The random cases include the cost of an uncontended lock where applicable.
Unchanged methods provide a control for timing variation. The unsigned fallback on 4.1.0 includes a caught overflow exception.
The fractional size case exercises exact arithmetic at an apparent midpoint. The display case converts bytes to a binary unit.
Text inputs include clean, mixed and blank strings. Path cases make no file system calls.

## Resource ownership and concurrency

Run the same cases against each revision. Use a separate output directory for each run.
Match rows by method and parameters across the namespace change.
In 4.1.0, `TransitionBenchmarks` also contains the three methods that now belong to `ResetableLazyBenchmarks`.
For the 4.1 baseline, set `DOTNET_TieredCompilation=0` in the benchmark process.

```shell
dotnet run -c Release --project Sources/Benchmarks -- --filter "*ScopeBenchmarks*" "*ExpiryBenchmarks*" "*TransitionBenchmarks*" "*ResetableLazyBenchmarks*" --launchCount 1 --warmupCount 5 --iterationCount 10 --iterationTime 120 --outliers DontRemove --allStats --exporters JSON --artifacts BenchmarkDotNet.Artifacts/run-01
```

- Scope cases create a scope, register existing resources and dispose the scope. A release targets the middle item.
  Async callbacks complete inline. These cases measure the cost of the scope without I/O.
- Use `"*ScopeStorageBenchmarks*"` to compare a list and an immutable list in isolation.
  Both cases reuse the same predicate and check the order of the remaining entries. They exclude disposal callbacks.
- Expiry cases read or update an existing key. All entries stay live. Each operation includes the expiry scan.
- Use `"*ConstructionBenchmarks*"` to measure a copy from a dictionary of known size. Setup creates the source.
- Transition cases measure a pair of flag changes on one thread. The tests cover contention.
- Lazy cases measure a cached read or a reset followed by a read.

## F# lists and arrays

Use `"*CollectionCopyBenchmarks*"` for the F# functions that skip or append items.
Each case makes one call on 16 or 1,024 integers. Setup checks the results before the timer starts.

- `ListSkipHalf` and `ArraySkipHalf` skip the first half. `ListSkipPastEnd` asks for one item more than the list has.
- `ArraySkipNone` copies the whole array.
- `ListAppend` and `ArrayAppend` add one item at the end.

## Everyday helpers

These cases call only public methods that exist since 4.0.0, so one copy of the files compares two revisions.
Setup checks the main results before the timer starts.

| Filter | Cases |
| --- | --- |
| `"*SequenceSearchBenchmarks*"`, `"*ExtremeValueBenchmarks*"` | Search, loops, limits and keys for arrays, lists and queues |
| `"*SingleStringBenchmarks*"` | Text from 0, 1, 16 and 1,024 items |
| `"*EnumValueBenchmarks*"` | Declared values, flags and descriptions |
| `"*FailedTaskBenchmarks*"`, `"*TimeoutBenchmarks*"`, `"*PooledValueTaskBenchmarks*"` | Failed, canceled and successful tasks, and waits with a limit |
| `"*SharedRandomBenchmarks*"` | The shared random generator on one thread and on up to eight threads |
| `"*DictionaryLookupBenchmarks*"`, `"*SetOperationBenchmarks*"` | Concurrent dictionaries and sets |
| `"*ValueWrapperBenchmarks*"`, `"*BitBenchmarks*"` | Results, reasons, casts, tuples, bits and big integers |
| `"*DatePartBenchmarks*"` | Comparison by day and by second |

Keep the default runtime configuration, because it is what an application gets. Use at least one second of warm-up.
A loop over 1,024 items is up to 100 times slower before the runtime compiles its final version.
Do not use `--inProcess`. The cases would then share one profile, and an earlier case changes the time of a later one.

```shell
dotnet run -c Release --project Sources/Benchmarks -- --filter "*SequenceSearchBenchmarks*" --launchCount 1 --warmupCount 12 --iterationCount 10 --iterationTime 100 --outliers DontRemove --allStats
```

## Enum checks

Setup verifies the results and exception details before timing successful calls.
The byte cases cover all 256 inputs. The wider enums sample low values and selected high bits.
Each flags fixture measures a named constant and an unnamed combination.

- `Guard` calls the library.
- `NoCache` reads the attribute on each call and loads the declared flags each time.
- `NamedFirst` tries an exact name before the same uncached scan.
- `CachedValues` keeps the declared flags and scans them for each combination.

For plain enums each method uses `Enum.IsDefined`. The comparison measures the extra work to choose a validation rule.
For flags the two cached methods differ in how they recognize an unnamed combination.

## First call

Start a fresh process for each sample after the Release build.

```shell
dotnet Sources/Benchmarks/bin/Release/net10.0/Acolyte.Benchmarks.dll --first Independent Guard
```

Repeat each case in 12 processes and reverse the method order on each pass.
The probe loads the library with another enum before the measurement.
It checks the value 7. Choose `Plain`, `Independent` or `Overlap` and one of the four methods above.
Each row gives the enum, method, elapsed time in 100 ns units and bytes allocated on the current thread.
The interval includes the first invocation and runtime initialization inside the call.
It excludes process startup. Do not compare this value directly with a warm call.
