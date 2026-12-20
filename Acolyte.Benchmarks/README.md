# Acolyte.NET benchmarks

Run from the repository root with the .NET 10 SDK. This project has no package output.

```shell
dotnet run -c Release --project Acolyte.Benchmarks -- --list flat
dotnet run -c Release --project Acolyte.Benchmarks -- --filter "*EnumBenchmarks*" --job Dry
dotnet run -c Release --project Acolyte.Benchmarks -- --filter "*EnumBenchmarks*" --allStats
```

Use `"*CollectionBenchmarks*"` for arrays and dictionaries. For early failures, use `"*EarlyDuplicateBenchmarks*"`.
The failure time includes exception handling. Use `"*LargeArrayBenchmarks*"` to check growth beyond the reservation limit. To cover iterators and small values, use `"*SequenceBenchmarks*"` and `"*ScalarBenchmarks*"`.
The suite samples each C# guard family. It does not time every overload.
Record the revision, operating system, CPU, SDK and runtime. Run one job at a time. Compare the same inputs and settings across revisions.
The memory column measures allocations during the operation.

## Resource ownership and concurrency

Run the same cases against each revision. Use a separate output directory for each run.
For the 4.1 baseline, set `DOTNET_TieredCompilation=0` in the benchmark process.

```shell
dotnet run -c Release --project Acolyte.Benchmarks -- --filter "*ScopeBenchmarks*" "*ExpiryBenchmarks*" "*TransitionBenchmarks*" --launchCount 1 --warmupCount 5 --iterationCount 10 --iterationTime 120 --outliers DontRemove --allStats --exporters JSON --artifacts BenchmarkDotNet.Artifacts/run-01
```

- Scope cases create a scope, register existing resources and dispose the scope. A release targets the middle item.
  Async callbacks complete inline. These cases measure the cost of the scope without I/O.
- Use `"*ScopeStorageBenchmarks*"` to compare a list and an immutable list in isolation.
  Both cases reuse the same predicate and check the order of the remaining entries. They exclude disposal callbacks.
- Expiry cases read or update an existing key. All entries stay live. Each operation includes the expiry scan.
- Use `"*ConstructionBenchmarks*"` to measure a copy from a dictionary of known size. Setup creates the source.
- Transition cases measure a pair of flag changes, a cached read or a reset followed by a read.
  The flag comparisons use one thread. The tests cover contention.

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
dotnet Acolyte.Benchmarks/bin/Release/net10.0/Acolyte.Benchmarks.dll --first Independent Guard
```

Repeat each case in 12 processes and reverse the method order on each pass.
The probe loads the library with another enum before the measurement.
It checks the value 7. Choose `Plain`, `Independent` or `Overlap` and one of the four methods above.
Each row gives the enum, method, elapsed time in 100 ns units and bytes allocated on the current thread.
The interval includes the first invocation and runtime initialization inside the call.
It excludes process startup. Do not compare this value directly with a warm call.
